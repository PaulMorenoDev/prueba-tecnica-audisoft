import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  imports: [RouterLink],
  selector: 'app-no-encontrada',
  template: `
    <h1>Página no encontrada</h1>
    <p>La dirección que buscas no existe. <a routerLink="/">Volver al inicio</a></p>
  `,
})
export class NoEncontrada {}
