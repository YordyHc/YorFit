export interface MemberListItem {
  id: string;
  codigoSocio: string;
  fechaIngreso: string;
  estado: boolean;

  persona: {
    nombres: string;
    apellidos: string;
    fechaNacimiento: string;
  };

  membresia: {
    fechaInicio: string;
    fechaFin: string;
    estado: string;
  };
}

export interface MemberDetail {
  id: string;
  idPersona: string;
  codigoSocio: string;
  fechaIngreso: string;
  estado: boolean;
}
