import { DecimalPipe } from '@angular/common';
import { Component, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { Observable } from 'rxjs';
import { AlertasService } from '../core/alertas.service';
import { Api } from '../core/api';
import { Listado } from '../core/listado';
import { mensajeError } from '../core/mensaje-error';
import { Persona } from '../core/modelos';
import { ColumnaOrden } from '../shared/columna-orden';
import { ConfirmarEliminar } from '../shared/confirmar-eliminar';
import { Modal } from '../shared/modal';
import { Paginador } from '../shared/paginador';

const TEXTOS = {
  estudiantes: { titulo: 'Estudiantes', singular: 'estudiante', etiqueta: 'Estudiante', filtro: 'idEstudiante' },
  profesores: { titulo: 'Profesores', singular: 'profesor', etiqueta: 'Profesor', filtro: 'idProfesor' },
};

/** Pantalla de Estudiantes y de Profesores; la ruta indica cuál de los dos recursos usa. */
@Component({
  imports: [DecimalPipe, ReactiveFormsModule, RouterLink, ColumnaOrden, ConfirmarEliminar, Modal, Paginador],
  selector: 'app-personas',
  templateUrl: './personas.html',
})
export class Personas {
  private readonly api = inject(Api);
  private readonly alertas = inject(AlertasService);
  private readonly destroyRef = inject(DestroyRef);

  protected readonly tipo = inject(ActivatedRoute).snapshot.data['tipo'] as 'estudiantes' | 'profesores';
  protected readonly textos = TEXTOS[this.tipo];
  private readonly recurso = this.api[this.tipo];

  protected readonly listado = new Listado<Persona>(consulta => this.recurso.listar(consulta));

  /** Registro en edición, 'nuevo' al crear o null con el formulario cerrado. */
  protected readonly editando = signal<Persona | 'nuevo' | null>(null);
  protected readonly eliminando = signal<Persona | null>(null);
  protected readonly procesando = signal(false);
  protected readonly errorAccion = signal('');

  // El patrón exige al menos tres caracteres sin contar los espacios de los extremos.
  protected readonly nombre = new FormControl('', {
    nonNullable: true,
    validators: [Validators.required, Validators.pattern(/^\s*\S.+\S\s*$/), Validators.maxLength(100)],
  });

  constructor() {
    this.listado.cargar();
  }

  /** Parámetros para abrir Notas ya filtrada por esta persona. */
  protected filtroNotas(persona: Persona): Record<string, number> {
    return { [this.textos.filtro]: persona.id };
  }

  protected abrirFormulario(persona: Persona | 'nuevo'): void {
    this.nombre.reset(persona === 'nuevo' ? '' : persona.nombre);
    this.errorAccion.set('');
    this.editando.set(persona);
  }

  protected pedirEliminar(persona: Persona): void {
    this.errorAccion.set('');
    this.eliminando.set(persona);
  }

  protected cerrar(): void {
    if (this.procesando()) return;
    this.editando.set(null);
    this.eliminando.set(null);
  }

  protected guardar(): void {
    const persona = this.editando();
    if (!persona || this.procesando()) return;
    if (this.nombre.invalid) {
      this.nombre.markAsTouched();
      return;
    }

    const datos = { nombre: this.nombre.value.trim() };
    const esNuevo = persona === 'nuevo';
    this.ejecutar(
      esNuevo ? this.recurso.crear(datos) : this.recurso.actualizar(persona.id, datos),
      `${this.textos.etiqueta} ${esNuevo ? 'creado' : 'actualizado'} exitosamente.`,
    );
  }

  protected eliminar(): void {
    const persona = this.eliminando();
    if (!persona || this.procesando()) return;
    this.ejecutar(this.recurso.eliminar(persona.id), `${this.textos.etiqueta} eliminado exitosamente.`);
  }

  private ejecutar(operacion: Observable<unknown>, exito: string): void {
    this.procesando.set(true);
    this.errorAccion.set('');
    operacion.pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: () => {
        this.procesando.set(false);
        this.cerrar();
        this.alertas.exito(exito);
        this.listado.cargar();
      },
      error: error => {
        this.procesando.set(false);
        this.errorAccion.set(mensajeError(error));
      },
    });
  }
}
