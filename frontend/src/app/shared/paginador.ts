import { Component, computed, input } from '@angular/core';
import { Listado } from '../core/listado';

@Component({
  selector: 'app-paginador',
  template: `
    <span class="rango">
      @if (listado().total()) {
        Mostrando {{ desde() }}–{{ hasta() }} de {{ listado().total() }}
      } @else {
        Sin registros
      }
    </span>
    <label>
      Filas por página
      <select (change)="listado().cambiarTamano(+$any($event.target).value)">
        @for (tamano of tamanos; track tamano) {
          <option [value]="tamano" [selected]="tamano === listado().tamanoPagina()">{{ tamano }}</option>
        }
      </select>
    </label>
    <nav aria-label="Paginación">
      <button type="button" class="boton pequeno" [disabled]="listado().pagina() <= 1"
              (click)="listado().irA(listado().pagina() - 1)">Anterior</button>
      @for (pagina of paginas(); track pagina) {
        <button type="button" class="boton pequeno" [class.primario]="pagina === listado().pagina()"
                [attr.aria-current]="pagina === listado().pagina() ? 'page' : null"
                [attr.aria-label]="'Página ' + pagina" (click)="listado().irA(pagina)">{{ pagina }}</button>
      }
      <button type="button" class="boton pequeno" [disabled]="listado().pagina() >= listado().totalPaginas()"
              (click)="listado().irA(listado().pagina() + 1)">Siguiente</button>
    </nav>
  `,
  styles: `
    :host { display: flex; flex-wrap: wrap; align-items: center; gap: .75rem 1.5rem; padding: .8rem 1rem; font-size: .9rem; }
    .rango { margin-right: auto; color: var(--texto-suave); }
    select { margin-left: .4rem; padding: .25rem; border: 1px solid #a9aec4; border-radius: 6px; font: inherit; }
    nav { display: flex; flex-wrap: wrap; gap: .3rem; }
  `,
})
export class Paginador {
  readonly listado = input.required<Listado<unknown>>();
  protected readonly tamanos = [5, 10, 20, 50];

  protected readonly desde = computed(() => (this.listado().pagina() - 1) * this.listado().tamanoPagina() + 1);
  protected readonly hasta = computed(() =>
    Math.min(this.listado().pagina() * this.listado().tamanoPagina(), this.listado().total()));

  /** Hasta cinco páginas alrededor de la actual. */
  protected readonly paginas = computed(() => {
    const total = this.listado().totalPaginas();
    const inicio = Math.max(1, Math.min(this.listado().pagina() - 2, total - 4));
    return Array.from({ length: Math.min(5, total) }, (_, i) => inicio + i);
  });
}
