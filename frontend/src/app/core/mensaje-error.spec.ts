import { HttpErrorResponse } from '@angular/common/http';
import { mensajeError } from './mensaje-error';

describe('mensajeError', () => {
  const respuesta = (status: number, error: unknown) => new HttpErrorResponse({ status, error });

  it('une los mensajes de validación', () => {
    const error = { errors: { Nombre: ['El nombre es obligatorio.'], Valor: ['El valor es obligatorio.'] } };
    expect(mensajeError(respuesta(400, error))).toBe('El nombre es obligatorio. El valor es obligatorio.');
  });

  it('usa el detalle de la API', () => {
    expect(mensajeError(respuesta(409, { detail: 'Tiene notas.' }))).toBe('Tiene notas.');
  });

  it('avisa cuando no hay conexión', () => {
    expect(mensajeError(respuesta(0, null))).toContain('No hay conexión');
  });
});
