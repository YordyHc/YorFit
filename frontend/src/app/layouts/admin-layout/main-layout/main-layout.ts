import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { Sidebar } from '../components/sidebar/sidebar';
@Component({
  imports: [RouterOutlet, Sidebar],
  selector: 'app-main-layout',
  templateUrl: './main-layout.html',
})
export class MainLayout {}
