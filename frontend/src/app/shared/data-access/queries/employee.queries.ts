import { Injectable, inject } from '@angular/core';
import { createCrudQueries } from '../../../core/query/CreateCrudQueries';
import { EmployeeService } from '../services/employee.service';
import type { Employee } from '../../../features/admin/employees/models/employee.model';

@Injectable({
  providedIn: 'root',
})
export class EmployeeQueries {
  private api = inject(EmployeeService);

  queries = createCrudQueries<Employee>('employees', {
    getAll: () => this.api.getAll(),
    getById: (id) => this.api.getById(id),
  });
}
