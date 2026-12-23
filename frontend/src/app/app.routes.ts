import { Routes } from '@angular/router';
import { Inicio } from './pages/inicio';
import { NoEncontrada } from './pages/no-encontrada';
import { Notas } from './pages/notas';
import { Personas } from './pages/personas';

// Estudiantes y Profesores comparten pantalla: solo cambia el tipo.
export const routes: Routes = [
  { path: '', component: Inicio, title: 'Inicio | Gestión de notas' },
  {
    path: 'estudiantes',
    component: Personas,
    data: { tipo: 'estudiantes' },
    title: 'Estudiantes | Gestión de notas',
  },
  {
    path: 'profesores',
    component: Personas,
    data: { tipo: 'profesores' },
    title: 'Profesores | Gestión de notas',
  },
  { path: 'notas', component: Notas, title: 'Notas | Gestión de notas' },
  { path: '**', component: NoEncontrada, title: 'Página no encontrada | Gestión de notas' },
];
