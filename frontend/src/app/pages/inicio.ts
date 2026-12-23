import { DecimalPipe, PercentPipe } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { Api } from '../core/api';
import { mensajeError } from '../core/mensaje-error';
import { Resumen } from '../core/modelos';

@Component({
  imports: [DecimalPipe, PercentPipe, RouterLink],
  selector: 'app-inicio',
  templateUrl: './inicio.html',
  styleUrl: './inicio.scss',
})
export class Inicio {
  protected readonly resumen = signal<Resumen | null>(null);
  protected readonly error = signal('');

  constructor() {
    inject(Api).resumen().pipe(takeUntilDestroyed()).subscribe({
      next: resumen => this.resumen.set(resumen),
      error: error => this.error.set(mensajeError(error)),
    });
  }
}
