export interface MemberRequest {
  persona: {
    nombres: string;
    apellidos: string;
    fechaNacimiento: string;
  };

  membresia: {
    fechaInicio: string;
    fechaFin: string;
  };
}
