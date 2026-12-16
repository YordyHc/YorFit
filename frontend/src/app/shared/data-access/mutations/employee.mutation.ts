import { Injectable, inject } from '@angular/core';
import { createCrudMutations } from '../../../core/query/CreateCrudMutations';
import { EmployeeService } from '../services/employee.service';
import type {
  Employee,
  CreateEmployeeDto,
  UpdateEmployeeDto,
} from '../../../features/admin/employees/models/employee.model';
import { createQueryKeys } from '../../../core/query/CreateQueryKeys';

@Injectable({
  providedIn: 'root',
})
export class EmployeeMutations {
  private api = inject(EmployeeService);

  mutations = createCrudMutations<Employee, CreateEmployeeDto, UpdateEmployeeDto>(
    createQueryKeys('employees'),
    {
      create: (dto) => this.api.create(dto),

      update: (id, dto) => this.api.update(id, dto),

      delete: (id) => this.api.delete(id),
    },
  );
}
