import { Injectable, signal } from '@angular/core';

export interface Alerta {
  id: number;
  tipo: 'exito' | 'error';
  mensaje: string;
}

const DURACION_MS = 5000;

@Injectable({ providedIn: 'root' })
export class AlertasService {
  private siguienteId = 1;
  private readonly lista = signal<Alerta[]>([]);
  readonly alertas = this.lista.asReadonly();

  exito(mensaje: string): void {
    this.mostrar('exito', mensaje);
  }

  error(mensaje: string): void {
    this.mostrar('error', mensaje);
  }

  cerrar(id: number): void {
    this.lista.update(alertas => alertas.filter(a => a.id !== id));
  }

  private mostrar(tipo: Alerta['tipo'], mensaje: string): void {
    const id = this.siguienteId++;
    this.lista.update(alertas => [...alertas, { id, tipo, mensaje }]);
    setTimeout(() => this.cerrar(id), DURACION_MS);
  }
}
