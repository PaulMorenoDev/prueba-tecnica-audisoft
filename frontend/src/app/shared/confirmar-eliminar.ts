import { Component, input, output } from '@angular/core';
import { Modal } from './modal';

@Component({
  imports: [Modal],
  selector: 'app-confirmar-eliminar',
  template: `
    <app-modal [titulo]="titulo()" (cerrar)="cancelar.emit()">
      <div class="formulario">
        <div>¿Seguro que deseas eliminar <strong>{{ nombre() }}</strong>? Esta acción no se puede deshacer.</div>
        @if (error()) { <div class="aviso-error" role="alert">{{ error() }}</div> }
        <div class="botones">
          <button type="button" class="boton" [disabled]="procesando()" (click)="cancelar.emit()">Cancelar</button>
          <button type="button" class="boton peligro" [disabled]="procesando()" (click)="confirmar.emit()">
            {{ procesando() ? 'Eliminando…' : 'Eliminar' }}
          </button>
        </div>
      </div>
    </app-modal>
  `,
})
export class ConfirmarEliminar {
  readonly titulo = input.required<string>();
  readonly nombre = input.required<string>();
  readonly error = input('');
  readonly procesando = input(false);
  readonly confirmar = output<void>();
  readonly cancelar = output<void>();
}
