import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BaseApiService } from '../../../core/services/BaseApi.service';

import type {
  Employee,
  CreateEmployeeDto,
  UpdateEmployeeDto,
} from '../../../features/admin/employees/models/employee.model';

@Injectable({
  providedIn: 'root',
})
export class EmployeeService extends BaseApiService<
  Employee,
  CreateEmployeeDto,
  UpdateEmployeeDto
> {
  constructor(http: HttpClient) {
    super(http, 'users');
  }
}
