import { http, HttpResponse } from 'msw';
import type { Member } from '../app/core/services/admin-members.service';

let members: Member[] = [
  {
    id: 'b2c3d4e5-1111-4aaa-8bbb-000000000001',
    idPersona: 'c3d4e5f6-1111-4aaa-8bbb-000000000001',
    codigoSocio: 'YF-2026-001',
    fechaIngreso: '2026-01-12T10:00:00Z',
    estado: true,
  },
  {
    id: 'b2c3d4e5-1111-4aaa-8bbb-000000000002',
    idPersona: 'c3d4e5f6-1111-4aaa-8bbb-000000000002',
    codigoSocio: 'YF-2026-002',
    fechaIngreso: '2026-02-18T10:00:00Z',
    estado: true,
  },
  {
    id: 'b2c3d4e5-1111-4aaa-8bbb-000000000003',
    idPersona: 'c3d4e5f6-1111-4aaa-8bbb-000000000003',
    codigoSocio: 'YF-2025-084',
    fechaIngreso: '2025-08-22T10:00:00Z',
    estado: false,
  },
];

export const handlers = [
  http.get('/api/socios/filtrado', ({ request }) => {
    const url = new URL(request.url);
    const codigoSocio = url.searchParams.get('codigoSocio')?.toLocaleLowerCase();
    const idPersona = url.searchParams.get('idPersona');
    const estado = url.searchParams.get('estado');

    const result = members.filter(
      (member) =>
        (!codigoSocio || member.codigoSocio.toLocaleLowerCase().includes(codigoSocio)) &&
        (!idPersona || member.idPersona === idPersona) &&
        (estado === null || member.estado === (estado.toLocaleLowerCase() === 'true')),
    );

    return HttpResponse.json(result);
  }),

  http.get('/api/socios/:id', ({ params }) => {
    const member = members.find((current) => current.id === params['id']);
    return member
      ? HttpResponse.json(member)
      : HttpResponse.json({ title: 'Socio no encontrado', status: 404 }, { status: 404 });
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
