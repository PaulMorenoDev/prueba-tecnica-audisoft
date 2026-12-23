import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Consulta, GuardarNota, GuardarPersona, Nota, Opcion, Persona, ResultadoPaginado, Resumen } from './modelos';

/** Operaciones CRUD comunes a todos los recursos de la API. */
export class Recurso<T, TGuardar> {
  constructor(
    protected readonly http: HttpClient,
    protected readonly url: string,
  ) {}

  listar(consulta: Consulta): Observable<ResultadoPaginado<T>> {
    let params = new HttpParams();
    for (const [clave, valor] of Object.entries(consulta)) {
      if (valor !== null && valor !== undefined && valor !== '') params = params.set(clave, valor);
    }
    return this.http.get<ResultadoPaginado<T>>(this.url, { params });
  }

  crear(datos: TGuardar): Observable<T> {
    return this.http.post<T>(this.url, datos);
  }

  actualizar(id: number, datos: TGuardar): Observable<T> {
    return this.http.put<T>(`${this.url}/${id}`, datos);
  }

  eliminar(id: number): Observable<void> {
    return this.http.delete<void>(`${this.url}/${id}`);
  }
}

export class RecursoPersonas extends Recurso<Persona, GuardarPersona> {
  opciones(): Observable<Opcion[]> {
    return this.http.get<Opcion[]>(`${this.url}/opciones`);
  }
}

@Injectable({ providedIn: 'root' })
export class Api {
  private readonly http = inject(HttpClient);

  readonly estudiantes = new RecursoPersonas(this.http, '/api/estudiantes');
  readonly profesores = new RecursoPersonas(this.http, '/api/profesores');
  readonly notas = new Recurso<Nota, GuardarNota>(this.http, '/api/notas');

  resumen(): Observable<Resumen> {
    return this.http.get<Resumen>('/api/resumen');
  }
}
