import { DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { catchError, debounceTime, EMPTY, Observable, Subject, switchMap } from 'rxjs';
import { mensajeError } from './mensaje-error';
import { Consulta, ResultadoPaginado } from './modelos';

/**
 * Estado de una tabla paginada en el servidor: página, tamaño, búsqueda, orden y filtros.
 * Debe crearse dentro de un componente (usa inject).
 */
export class Listado<T> {
  readonly elementos = signal<T[]>([]);
  readonly total = signal(0);
  readonly totalPaginas = signal(0);
  readonly pagina = signal(1);
  readonly tamanoPagina = signal(10);
  readonly buscar = signal('');
  readonly ordenarPor = signal('id');
  readonly descendente = signal(false);
  readonly filtros = signal<Consulta>({});
  readonly cargando = signal(false);
  readonly error = signal('');

  private readonly solicitudes = new Subject<void>();
  private readonly textos = new Subject<string>();

  constructor(consultar: (consulta: Consulta) => Observable<ResultadoPaginado<T>>) {
    const destroyRef = inject(DestroyRef);

    // switchMap descarta la respuesta anterior si el usuario cambia algo antes de recibirla.
    this.solicitudes.pipe(
      switchMap(() => consultar(this.consulta()).pipe(
        catchError(error => {
          this.error.set(mensajeError(error));
          this.cargando.set(false);
          return EMPTY;
        }),
      )),
      takeUntilDestroyed(destroyRef),
    ).subscribe(resultado => this.recibir(resultado));

    this.textos.pipe(debounceTime(300), takeUntilDestroyed(destroyRef)).subscribe(texto => {
      this.buscar.set(texto.trim());
      this.irA(1);
    });
  }

  cargar(): void {
    this.cargando.set(true);
    this.error.set('');
    this.solicitudes.next();
  }

  irA(pagina: number): void {
    this.pagina.set(pagina);
    this.cargar();
  }

  cambiarTamano(tamano: number): void {
    this.tamanoPagina.set(tamano);
    this.irA(1);
  }

  escribirBusqueda(texto: string): void {
    this.textos.next(texto);
  }

  ordenar(campo: string): void {
    this.descendente.set(this.ordenarPor() === campo && !this.descendente());
    this.ordenarPor.set(campo);
    this.irA(1);
  }

  filtrar(filtros: Consulta): void {
    this.filtros.update(actuales => ({ ...actuales, ...filtros }));
    this.irA(1);
  }

  private consulta(): Consulta {
    return {
      ...this.filtros(),
      pagina: this.pagina(),
      tamanoPagina: this.tamanoPagina(),
      buscar: this.buscar(),
      ordenarPor: this.ordenarPor(),
      descendente: this.descendente(),
    };
  }

  private recibir(resultado: ResultadoPaginado<T>): void {
    // Al eliminar el último registro de la última página, vuelve a la anterior.
    if (resultado.totalPaginas > 0 && this.pagina() > resultado.totalPaginas) {
      this.irA(resultado.totalPaginas);
      return;
    }
    this.elementos.set(resultado.elementos);
    this.total.set(resultado.total);
    this.totalPaginas.set(resultado.totalPaginas);
    this.cargando.set(false);
  }
}
