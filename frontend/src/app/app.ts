import { Component } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { Alertas } from './shared/alertas';

@Component({
  imports: [RouterLink, RouterLinkActive, RouterOutlet, Alertas],
  selector: 'app-root',
  styleUrl: './app.scss',
  templateUrl: './app.html',
})
export class App {}
