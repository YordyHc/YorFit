export interface CreateMemberRequest {
  persona: {
    nombres: string;
    apellidos: string;
    tipoDocumento:
      | 'Dni'
      | 'CarneExtranjeria'
      | 'Pasaporte'
      | 'CarnePermisoTemporalPermanencia';
    numeroDocumento: string;
    codigoPais: string;
    numeroNacional: string;
    lineaDireccion1: string;
    lineaDireccion2?: string | null;
    distrito: string;
    provincia: string;
    referencia?: string | null;
    pais: string;
    fechaNacimiento: string;
  };

  usuario: {
    idSede: string;
    nombreUsuario: string;
    email: string;
    password: string;
    requiereCambioPassword: boolean;
  };

  idPlan: string;
  idPromociones?: string[];
}
