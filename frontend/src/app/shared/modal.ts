import { afterNextRender, Component, ElementRef, input, output, viewChild } from '@angular/core';

/** Ventana modal accesible sobre el elemento nativo dialog: atrapa el foco y cierra con Escape. */
@Component({
  selector: 'app-modal',
  template: `
    <dialog #dialogo aria-labelledby="titulo-modal" (cancel)="$event.preventDefault(); cerrar.emit()">
      <h2 id="titulo-modal">{{ titulo() }}</h2>
      <ng-content />
    </dialog>
  `,
  styles: `
    dialog {
      width: min(480px, calc(100vw - 2rem)); padding: 1.5rem; border: 0; border-radius: 14px;
      color: var(--texto); box-shadow: 0 20px 60px rgb(20 25 60 / .35);
    }
    dialog::backdrop { background: rgb(20 25 60 / .5); }
    h2 { margin-bottom: 1rem; }
  `,
})
export class Modal {
  readonly titulo = input.required<string>();
  readonly cerrar = output<void>();
  private readonly dialogo = viewChild.required<ElementRef<HTMLDialogElement>>('dialogo');

  constructor() {
    afterNextRender(() => this.dialogo().nativeElement.showModal());
  }
}
