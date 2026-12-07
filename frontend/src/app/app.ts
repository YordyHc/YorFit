import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';

@Component({
  imports: [RouterOutlet],
  host: { class: 'block min-h-screen' },
  selector: 'app-root',
  templateUrl: './app.html',
})
export class App {
}
