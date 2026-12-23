import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ActivatedRoute, provideRouter } from '@angular/router';
import { AlertasService } from '../core/alertas.service';
import { Personas } from './personas';

describe('Personas', () => {
  let fixture: ComponentFixture<Personas>;
  let http: HttpTestingController;
  let elemento: HTMLElement;

  const ana = { id: 1, nombre: 'Ana Peña', cantidadNotas: 2, promedio: 4.5 };
  const pagina = (elementos: unknown[], numero = 1, total = elementos.length, totalPaginas = 1) =>
    ({ elementos, pagina: numero, tamanoPagina: 10, total, totalPaginas });

  const responderListado = async (cuerpo: object) => {
    const solicitud = http.expectOne(s => s.method === 'GET' && s.url === '/api/estudiantes');
    solicitud.flush(cuerpo);
    await fixture.whenStable();
    return solicitud.request.params;
  };

  const pulsar = async (texto: string, contenedor: ParentNode = elemento) => {
    const boton = [...contenedor.querySelectorAll('button')].find(b => b.textContent!.trim() === texto)!;
    boton.click();
    await fixture.whenStable();
  };

  beforeEach(async () => {
    // jsdom no implementa showModal.
    HTMLDialogElement.prototype.showModal = function () { this.open = true; };

    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(), provideHttpClientTesting(), provideRouter([]),
        { provide: ActivatedRoute, useValue: { snapshot: { data: { tipo: 'estudiantes' } } } },
      ],
    });
    fixture = TestBed.createComponent(Personas);
    http = TestBed.inject(HttpTestingController);
    elemento = fixture.nativeElement;
    await fixture.whenStable();
  });

  afterEach(() => http.verify());

  const escribirNombre = (valor: string) => {
    const campo = elemento.querySelector<HTMLInputElement>('dialog input')!;
    campo.value = valor;
    campo.dispatchEvent(new Event('input'));
  };

  it('muestra los registros y cambia de página', async () => {
    await responderListado(pagina([ana], 1, 12, 2));
    expect(elemento.querySelector('tbody')!.textContent).toContain('Ana Peña');
    expect(elemento.textContent).toContain('Mostrando 1–10 de 12');
    expect(elemento.querySelector<HTMLSelectElement>('app-paginador select')!.value).toBe('10');

    await pulsar('Siguiente');
    const params = await responderListado(pagina([ana], 2, 12, 2));
    expect(params.get('pagina')).toBe('2');
  });

  it('crea un registro, muestra la alerta y recarga la tabla', async () => {
    await responderListado(pagina([]));
    await pulsar('Nuevo estudiante');
    escribirNombre('  Ana Peña ');
    await pulsar('Guardar');

    const solicitud = http.expectOne({ method: 'POST', url: '/api/estudiantes' });
    expect(solicitud.request.body).toEqual({ nombre: 'Ana Peña' });
    solicitud.flush(ana);
    await fixture.whenStable();

    await responderListado(pagina([ana]));
    expect(TestBed.inject(AlertasService).alertas()[0].mensaje).toBe('Estudiante creado exitosamente.');
    expect(elemento.querySelector('dialog')).toBeNull();
  });

  it('no envía un nombre demasiado corto', async () => {
    await responderListado(pagina([]));
    await pulsar('Nuevo estudiante');
    escribirNombre(' ab ');
    await pulsar('Guardar');
    expect(elemento.querySelector('.error-campo')).not.toBeNull();
  });

  it('muestra el motivo cuando la API impide eliminar', async () => {
    await responderListado(pagina([ana]));
    await pulsar('Eliminar');
    await pulsar('Eliminar', elemento.querySelector('dialog')!);
    http.expectOne({ method: 'DELETE', url: '/api/estudiantes/1' })
      .flush({ detail: 'Tiene 2 notas registradas.' }, { status: 409, statusText: 'Conflict' });
    await fixture.whenStable();
    expect(elemento.querySelector('dialog [role=alert]')!.textContent).toContain('Tiene 2 notas registradas.');
  });

  it('vuelve a la última página existente si la actual quedó vacía', async () => {
    await responderListado(pagina([ana], 1, 11, 2));
    await pulsar('Siguiente');
    await responderListado(pagina([], 2, 10, 1));
    const params = await responderListado(pagina([ana], 1, 10, 1));
    expect(params.get('pagina')).toBe('1');
  });
});
