import { Component } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';

const encabezados = [
  { key: '/admin', label: 'Dashboard' },
  { key: '/admin/members', label: 'Members' },
  { key: '/admin/employees', label: 'Employees' },
  { key: '/admin/communications', label: 'Communications' },
  { key: '/admin/promotions', label: 'Promotions' },
  { key: '/admin/plans', label: 'Plans' },
  { key: '/admin/audit', label: 'Audit' },
];

@Component({
  imports: [RouterLink, RouterLinkActive],
  selector: 'app-sidebar',
  styles: ``,
  templateUrl: './sidebar.html',
})
export class Sidebar {
  encabezados = encabezados;
}
