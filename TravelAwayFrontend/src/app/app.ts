import { Component, signal } from '@angular/core';

@Component({
  selector: 'app-root',
  standalone: false,
  styleUrl: './app.css',
  standalone: false, templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('TravelAwayFrontend');
}
