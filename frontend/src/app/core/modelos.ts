export interface Persona {
  id: number;
  nombre: string;
  cantidadNotas: number;
  /** Solo lo devuelve el recurso de estudiantes. */
  promedio?: number | null;
}

export interface GuardarPersona {
  nombre: string;
}

export interface Nota {
  id: number;
  nombre: string;
  idProfesor: number;
  nombreProfesor: string;
  idEstudiante: number;
  nombreEstudiante: string;
  valor: number;
}

export type GuardarNota = Pick<Nota, 'nombre' | 'idProfesor' | 'idEstudiante' | 'valor'>;

export interface Opcion {
  id: number;
  nombre: string;
}

export interface Resumen {
  totalEstudiantes: number;
  totalProfesores: number;
  totalNotas: number;
  promedioGeneral: number | null;
  notasAprobadas: number;
  notasReprobadas: number;
  mejoresEstudiantes: Persona[];
}

export interface ResultadoPaginado<T> {
  elementos: T[];
  pagina: number;
  tamanoPagina: number;
  total: number;
  totalPaginas: number;
}

/** Parámetros de consulta; los vacíos no se envían. */
export type Consulta = Record<string, string | number | boolean | null | undefined>;

export const NOTA_APROBATORIA = 3;
