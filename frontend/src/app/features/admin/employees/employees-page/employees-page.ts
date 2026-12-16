import { Component, inject } from '@angular/core';
import { injectQuery } from '@tanstack/angular-query';
import { EmployeeQueries } from '../../../../shared/data-access/queries/employee.queries';
@Component({
  imports: [],
  selector: 'app-employees-page',
  styles: ``,
  templateUrl: './employees-page.html',
})
export class EmployeesPage {
  private employeeQueries = inject(EmployeeQueries);

  employeesQuery = injectQuery(() => this.employeeQueries.queries.all());

  employee6Query = injectQuery(() => this.employeeQueries.queries.detail('6'));
}
