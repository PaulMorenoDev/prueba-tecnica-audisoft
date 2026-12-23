import { Component, computed, input } from '@angular/core';
import { Listado } from '../core/listado';

/** Encabezado de tabla que ordena al hacer clic: <th appOrden="nombre" [listado]="listado">Nombre</th> */
@Component({
  selector: 'th[appOrden]',
  host: { '[attr.aria-sort]': 'orden()' },
  template: `
    <button type="button" (click)="listado().ordenar(appOrden())">
      <ng-content />
      <span aria-hidden="true">{{ orden() === 'ascending' ? '▲' : orden() === 'descending' ? '▼' : '↕' }}</span>
    </button>
  `,
  styles: `
    button { padding: 0; border: 0; background: none; color: inherit; font: inherit; cursor: pointer; }
    span { display: inline-block; width: 1em; color: var(--texto-suave); font-size: .75em; }
  `,
})
export class ColumnaOrden {
  readonly appOrden = input.required<string>();
  readonly listado = input.required<Listado<unknown>>();

  protected readonly orden = computed(() => {
    if (this.listado().ordenarPor() !== this.appOrden()) return null;
    return this.listado().descendente() ? 'descending' : 'ascending';
  });
}
