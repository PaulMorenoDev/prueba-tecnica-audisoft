import { HttpErrorResponse } from '@angular/common/http';

/** Obtiene un mensaje para el usuario a partir de la respuesta ProblemDetails de la API. */
export function mensajeError(error: unknown): string {
  if (error instanceof HttpErrorResponse) {
    if ([0, 502, 503, 504].includes(error.status)) {
      return 'No hay conexión con el servidor. Verifica que la API esté en ejecución.';
    }

    const problema = error.error as { detail?: string; errors?: Record<string, string[]> } | null;
    const validaciones = Object.values(problema?.errors ?? {}).flat();
    if (validaciones.length) return validaciones.join(' ');
    if (problema?.detail) return problema.detail;
  }
  return 'Ocurrió un error inesperado. Intenta de nuevo.';
}
