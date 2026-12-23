import { Component, inject } from '@angular/core';
import { AlertasService } from '../core/alertas.service';

@Component({
  selector: 'app-alertas',
  template: `
    <div class="pila" aria-live="polite">
      @for (alerta of servicio.alertas(); track alerta.id) {
        <div class="alerta" [class.error]="alerta.tipo === 'error'">
          <span class="icono" aria-hidden="true">{{ alerta.tipo === 'exito' ? '✓' : '!' }}</span>
          <span>{{ alerta.mensaje }}</span>
          <button type="button" aria-label="Cerrar alerta" (click)="servicio.cerrar(alerta.id)">
            ×
          </button>
        </div>
      }
    </div>
  `,
  styles: `
    .pila {
      position: fixed;
      bottom: 1rem;
      right: 1rem;
      z-index: 10;
      display: grid;
      gap: 0.6rem;
      width: min(380px, calc(100vw - 2rem));
    }
    .alerta {
      display: grid;
      grid-template-columns: auto 1fr auto;
      align-items: center;
      gap: 0.75rem;
      padding: 0.8rem 1rem;
      border-radius: 10px;
      background: var(--exito);
      color: #fff;
      box-shadow: 0 8px 24px rgb(20 25 60 / 0.25);
    }
    .alerta.error {
      background: var(--error);
    }
    .icono {
      font-weight: 700;
    }
    button {
      border: 0;
      background: none;
      color: inherit;
      font-size: 1.4rem;
      line-height: 1;
      cursor: pointer;
    }
  `,
})
export class Alertas {
  protected readonly servicio = inject(AlertasService);
}
