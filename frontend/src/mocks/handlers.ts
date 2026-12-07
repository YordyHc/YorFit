import { http, HttpResponse } from 'msw';
import type { Member, MemberDetail } from '../app/core/services/admin-members.service';

interface MockMember extends Member {
  idPersona: string;
}

let members: MockMember[] = [
  {
    id: 'b2c3d4e5-1111-4aaa-8bbb-000000000001',
    idPersona: 'c3d4e5f6-1111-4aaa-8bbb-000000000001',
    codigoSocio: 'YF-2026-001',
    fechaIngreso: '2026-12-01T10:00:00Z',
    estado: true,
    persona: {
      nombres: 'María',
      apellidos: 'García',
      fechaNacimiento: '1998-06-14',
    },
    membresia: {
      fechaInicio: '2026-12-01',
      fechaFin: '2027-01-01',
      estado: 'Activa',
    },
  },
  {
    id: 'b2c3d4e5-1111-4aaa-8bbb-000000000002',
    idPersona: 'c3d4e5f6-1111-4aaa-8bbb-000000000002',
    codigoSocio: 'YF-2026-002',
    fechaIngreso: '2026-11-18T10:00:00Z',
    estado: true,
    persona: {
      nombres: 'Javier',
      apellidos: 'Ruiz',
      fechaNacimiento: '1992-03-22',
    },
    membresia: {
      fechaInicio: '2026-11-18',
      fechaFin: '2026-12-18',
      estado: 'Activa',
    },
  },
  {
    id: 'b2c3d4e5-1111-4aaa-8bbb-000000000003',
    idPersona: 'c3d4e5f6-1111-4aaa-8bbb-000000000003',
    codigoSocio: 'YF-2025-084',
    fechaIngreso: '2026-10-22T10:00:00Z',
    estado: false,
    persona: {
      nombres: 'Carlos',
      apellidos: 'Méndez',
      fechaNacimiento: '1989-12-05',
    },
    membresia: {
      fechaInicio: '2026-10-22',
      fechaFin: '2027-01-22',
      estado: 'Activa',
    },
  },
];

export const handlers = [
  http.get('/api/socios/listado', ({ request }) => {
    const url = new URL(request.url);
    const codigoSocio = url.searchParams.get('codigoSocio')?.toLocaleLowerCase();
    const estado = url.searchParams.get('estado');

    const result = members.filter(
      (member) =>
        (!codigoSocio || member.codigoSocio.toLocaleLowerCase().includes(codigoSocio)) &&
        (estado === null || member.estado === (estado.toLocaleLowerCase() === 'true')),
    );

    return HttpResponse.json(
      result.map(({ idPersona, ...member }) => member),
    );
  }),

  http.get('/api/socios/:id', ({ params }) => {
    const member = members.find((current) => current.id === params['id']);
    if (!member) {
      return HttpResponse.json(
        { title: 'Socio no encontrado', status: 404 },
        { status: 404 },
      );
    }

    const detail: MemberDetail = {
      id: member.id,
      idPersona: member.idPersona,
      codigoSocio: member.codigoSocio,
      fechaIngreso: member.fechaIngreso,
      estado: member.estado,
    };
    return HttpResponse.json(detail);
  }),

  http.delete('/api/socios/:id', ({ params }) => {
    const remainingMembers = members.filter((member) => member.id !== params['id']);
    if (remainingMembers.length === members.length) {
      return HttpResponse.json(
        { title: 'Socio no encontrado', status: 404 },
        { status: 404 },
      );
    }

    members = remainingMembers;
    return new HttpResponse(null, { status: 204 });
  }),
];
