export interface Employee {
  id: number;
  name: string;
  username: string;
  email: string;
  phone: string;
  website: string;
  company: {
    name: string;
    catchPhrase: string;
    bs: string;
  };
}

export interface CreateEmployeeDto {
  name: string;
  email: string;
}

export interface UpdateEmployeeDto {
  name?: string;
  email?: string;
}
