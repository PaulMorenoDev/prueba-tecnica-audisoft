import { DecimalPipe } from '@angular/common';
import { Component, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, FormControl, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { forkJoin, Observable } from 'rxjs';
import { AlertasService } from '../core/alertas.service';
import { Api } from '../core/api';
import { Listado } from '../core/listado';
import { mensajeError } from '../core/mensaje-error';
import { GuardarNota, Nota, NOTA_APROBATORIA, Opcion } from '../core/modelos';
import { ColumnaOrden } from '../shared/columna-orden';
import { ConfirmarEliminar } from '../shared/confirmar-eliminar';
import { Modal } from '../shared/modal';
import { Paginador } from '../shared/paginador';

@Component({
  imports: [DecimalPipe, ReactiveFormsModule, ColumnaOrden, ConfirmarEliminar, Modal, Paginador],
  selector: 'app-notas',
  templateUrl: './notas.html',
})
export class Notas {
  private readonly api = inject(Api);
  private readonly alertas = inject(AlertasService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly fb = inject(FormBuilder);

  protected readonly notaAprobatoria = NOTA_APROBATORIA;
  protected readonly listado = new Listado<Nota>(consulta => this.api.notas.listar(consulta));
  protected readonly estudiantes = signal<Opcion[]>([]);
  protected readonly profesores = signal<Opcion[]>([]);

  protected readonly filtroEstudiante = new FormControl<number | null>(null);
  protected readonly filtroProfesor = new FormControl<number | null>(null);

  /** Registro en edición, 'nueva' al crear o null con el formulario cerrado. */
  protected readonly editando = signal<Nota | 'nueva' | null>(null);
  protected readonly eliminando = signal<Nota | null>(null);
  protected readonly procesando = signal(false);
  protected readonly errorAccion = signal('');

  protected readonly formulario = this.fb.group({
    nombre: this.fb.nonNullable.control('', [
      Validators.required, Validators.pattern(/^\s*\S.+\S\s*$/), Validators.maxLength(100),
    ]),
    idEstudiante: this.fb.control<number | null>(null, Validators.required),
    idProfesor: this.fb.control<number | null>(null, Validators.required),
    valor: this.fb.control<number | null>(null, [
      Validators.required, Validators.min(0), Validators.max(5), Validators.pattern(/^\d(\.\d{1,2})?$/),
    ]),
  });

  constructor() {
    // Permite abrir la página ya filtrada: /notas?idEstudiante=3
    const parametros = inject(ActivatedRoute).snapshot.queryParamMap;
    this.filtroEstudiante.setValue(Number(parametros.get('idEstudiante')) || null);
    this.filtroProfesor.setValue(Number(parametros.get('idProfesor')) || null);
    this.aplicarFiltros();

    forkJoin([this.api.estudiantes.opciones(), this.api.profesores.opciones()])
      .pipe(takeUntilDestroyed())
      .subscribe({
        next: ([estudiantes, profesores]) => {
          this.estudiantes.set(estudiantes);
          this.profesores.set(profesores);
        },
        error: error => this.alertas.error(mensajeError(error)),
      });
  }

  protected aplicarFiltros(): void {
    this.listado.filtrar({ idEstudiante: this.filtroEstudiante.value, idProfesor: this.filtroProfesor.value });
  }

  protected limpiarFiltros(): void {
    this.filtroEstudiante.setValue(null);
    this.filtroProfesor.setValue(null);
    this.aplicarFiltros();
  }

  protected abrirFormulario(nota: Nota | 'nueva'): void {
    // Al crear, propone el estudiante y el profesor que ya están filtrados.
    this.formulario.reset(nota === 'nueva'
      ? { nombre: '', idEstudiante: this.filtroEstudiante.value, idProfesor: this.filtroProfesor.value, valor: null }
      : { nombre: nota.nombre, idEstudiante: nota.idEstudiante, idProfesor: nota.idProfesor, valor: nota.valor });
    this.errorAccion.set('');
    this.editando.set(nota);
  }

  protected pedirEliminar(nota: Nota): void {
    this.errorAccion.set('');
    this.eliminando.set(nota);
  }

  protected cerrar(): void {
    if (this.procesando()) return;
    this.editando.set(null);
    this.eliminando.set(null);
  }

  protected invalido(campo: keyof typeof this.formulario.controls): boolean {
    const control = this.formulario.controls[campo];
    return control.touched && control.invalid;
  }

  protected guardar(): void {
    const nota = this.editando();
    if (!nota || this.procesando()) return;
    if (this.formulario.invalid) {
      this.formulario.markAllAsTouched();
      return;
    }

    const valores = this.formulario.getRawValue();
    const datos = { ...valores, nombre: valores.nombre.trim() } as GuardarNota;
    if (nota === 'nueva') {
      this.ejecutar(this.api.notas.crear(datos), 'Nota creada exitosamente.');
    } else {
      this.ejecutar(this.api.notas.actualizar(nota.id, datos), 'Nota actualizada exitosamente.');
    }
  }

  protected eliminar(): void {
    const nota = this.eliminando();
    if (!nota || this.procesando()) return;
    this.ejecutar(this.api.notas.eliminar(nota.id), 'Nota eliminada exitosamente.');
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
