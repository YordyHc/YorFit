# Payloads de consultas actuales

Este documento describe las respuestas JSON de los endpoints que usan `GET` en los controladores actuales.

Las respuestas de la API se envuelven en un formato común. `data` contiene el contenido descrito en los ejemplos de este documento. Las respuestas paginadas incluyen además `pagination`; las respuestas sin contenido (`204`) mantienen el cuerpo vacío.

```json
{
  "success": true,
  "data": {},
  "pagination": {
    "page": 1,
    "pageSize": 50,
    "totalCount": 125,
    "totalPages": 3
  }
}
```

En respuestas no exitosas, `success` es `false` y `data` contiene el detalle del error. `pagination` se omite cuando no aplica.

Todos los GET que devuelven colecciones aceptan `pagina` y `tamanoPagina`. El valor predeterminado es página `1` con `50` elementos; el tamaño máximo es `100`.

Esto aplica a `/api/socios/filtrado`, `/api/socios/listado`, `/api/sedes/filtrado`, `/api/roles/filtrado`, `/api/empleados/filtrado`, `/api/entrenadores/filtrado`, `/api/planes-membresia/filtrado`, `/api/promociones/filtrado`, `/api/membresias/socio/{idSocio}`, `/api/auditorias/filtrado` y `/api/envios-credenciales/filtrado`.

Los parámetros marcados como opcionales pueden omitirse. Las propiedades que terminan en `?` aceptan `null`.

## Socios

### Consultar socio por ID

```http
GET /api/socios/{id}
Authorization: Bearer <token>
```

```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "idPersona": "7b8e1234-5a67-4cde-b890-123456789abc",
  "codigoSocio": "SOC-001",
  "fechaIngreso": "2026-12-05T20:35:05-05:00",
  "estado": true
}
```

Roles: Administrador, Recepcionista o Entrenador.

### Filtrar socios

```http
GET /api/socios/filtrado?codigoSocio=SOC&idPersona={guid}&estado=true&pagina=1&tamanoPagina=50
Authorization: Bearer <token>
```

Parámetros opcionales:

- `codigoSocio`: string
- `idPersona`: GUID
- `estado`: boolean

```json
[
  {
    "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "idPersona": "7b8e1234-5a67-4cde-b890-123456789abc",
    "codigoSocio": "SOC-001",
    "fechaIngreso": "2026-12-05T20:35:05-05:00",
    "estado": true
  }
]
```

Roles: Administrador, Recepcionista o Entrenador.

### Listar socios con membresía vigente

```http
GET /api/socios/listado?codigoSocio=SOC&estado=true&pagina=1&tamanoPagina=50
Authorization: Bearer <token>
```

Parámetros opcionales:

- `codigoSocio`: string
- `estado`: boolean

La respuesta incluye los datos básicos del socio, la persona y su membresía vigente:

```json
[
  {
    "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "codigoSocio": "SOC-001",
    "fechaIngreso": "2026-12-05T20:35:05-05:00",
    "estado": true,
    "persona": {
      "nombres": "Juan Carlos",
      "apellidos": "Pérez López",
      "fechaNacimiento": "1995-04-18"
    },
    "membresia": {
      "fechaInicio": "2026-12-05",
      "fechaFin": "2027-01-04",
      "estado": "ACTIVA"
    }
  }
]
```

El listado solo incluye socios con una membresía activa y vigente para la fecha local de su sede. Si un socio tiene varias, se devuelve la más reciente.

Roles: Administrador o Recepcionista.

## Personas

### Consultar persona por ID

```http
GET /api/personas/{id}
Authorization: Bearer <token>
```

```json
{
  "id": "7b8e1234-5a67-4cde-b890-123456789abc",
  "nombres": "Juan Carlos",
  "apellidos": "Pérez López",
  "tipoDocumento": "Dni",
  "numeroDocumento": "12345678",
  "codigoPais": "+51",
  "numeroNacional": "987654321",
  "lineaDireccion1": "Av. Principal 123",
  "lineaDireccion2": "Departamento 402",
  "distrito": "Miraflores",
  "provincia": "Lima",
  "referencia": "Frente al parque",
  "pais": "Perú",
  "fechaNacimiento": "1995-04-18",
  "activo": true
}
```

Valores posibles de `tipoDocumento`: `Dni`, `CarneExtranjeria`, `Pasaporte`, `CarnePermisoTemporalPermanencia`.

Roles: Administrador, Recepcionista o Entrenador.

### Filtrar personas

```http
GET /api/personas/filtrado?nombres=Juan&apellidos=Pérez&numeroDocumento=123&activo=true
Authorization: Bearer <token>
```

Parámetros opcionales:

- `nombres`: string
- `apellidos`: string
- `numeroDocumento`: string
- `activo`: boolean

```json
[
  {
    "id": "7b8e1234-5a67-4cde-b890-123456789abc",
    "nombres": "Juan Carlos",
    "apellidos": "Pérez López",
    "tipoDocumento": "Dni",
    "numeroDocumento": "12345678",
    "activo": true
  }
]
```

## Usuarios

### Consultar usuario por ID

```http
GET /api/usuarios/{id}
Authorization: Bearer <token>
```

```json
{
  "id": "d9aa5c22-61b1-4e28-a5a2-111111111111",
  "idPersona": "7b8e1234-5a67-4cde-b890-123456789abc",
  "idSede": "cd72e111-4384-4df5-8321-333333333333",
  "idRol": "a812cc33-51c0-4d0b-b1e1-222222222222",
  "nombreUsuario": "juan.perez",
  "email": "juan@example.com",
  "estado": true,
  "requiereCambioPassword": false
}
```

El payload no incluye el hash de la contraseña.

### Filtrar usuarios

```http
GET /api/usuarios/filtrado?nombreUsuario=juan&email=example&idSede={guid}&idRol={guid}&estado=true
Authorization: Bearer <token>
```

Parámetros opcionales:

- `nombreUsuario`: string
- `email`: string
- `idSede`: GUID
- `idRol`: GUID
- `estado`: boolean

```json
[
  {
    "id": "d9aa5c22-61b1-4e28-a5a2-111111111111",
    "idPersona": "7b8e1234-5a67-4cde-b890-123456789abc",
    "idSede": "cd72e111-4384-4df5-8321-333333333333",
    "idRol": "a812cc33-51c0-4d0b-b1e1-222222222222",
    "nombreUsuario": "juan.perez",
    "email": "juan@example.com",
    "estado": true
  }
]
```

## Sedes

### Consultar sede por ID

```http
GET /api/sedes/{id}
Authorization: Bearer <token>
```

```json
{
  "id": "cd72e111-4384-4df5-8321-333333333333",
  "nombre": "YorFit Central",
  "codigo": "CENTRAL",
  "zonaHoraria": "America/Lima",
  "lineaDireccion1": "Av. Universitaria 500",
  "lineaDireccion2": null,
  "distrito": "San Miguel",
  "provincia": "Lima",
  "referencia": null,
  "pais": "Perú",
  "codigoPais": "+51",
  "numeroNacional": "014445566",
  "activo": true
}
```

### Filtrar sedes

```http
GET /api/sedes/filtrado?nombre=YorFit&codigo=CEN&activo=true&pagina=1&tamanoPagina=50
Authorization: Bearer <token>
```

Parámetros opcionales:

- `nombre`: string
- `codigo`: string
- `activo`: boolean

```json
[
  {
    "id": "cd72e111-4384-4df5-8321-333333333333",
    "nombre": "YorFit Central",
    "codigo": "CENTRAL",
    "zonaHoraria": "America/Lima",
    "distrito": "San Miguel",
    "provincia": "Lima"
  }
]
```

Rol: Administrador.

## Roles

### Consultar rol por ID

```http
GET /api/roles/{id}
Authorization: Bearer <token>
```

```json
{
  "id": "a812cc33-51c0-4d0b-b1e1-222222222222",
  "nombre": "Recepcionista",
  "descripcion": "Gestiona registros y asistencia",
  "estado": true
}
```

### Filtrar roles

```http
GET /api/roles/filtrado?nombre=Recep&estado=true&pagina=1&tamanoPagina=50
Authorization: Bearer <token>
```

Parámetros opcionales:

- `nombre`: string
- `estado`: boolean

```json
[
  {
    "id": "a812cc33-51c0-4d0b-b1e1-222222222222",
    "nombre": "Recepcionista",
    "descripcion": "Gestiona registros y asistencia"
  }
]
```

Rol: Administrador.

## Empleados

### Consultar empleado por ID

```http
GET /api/empleados/{id}
Authorization: Bearer <token>
```

```json
{
  "id": "e1aa1c22-61b1-4e28-a5a2-777777777777",
  "idPersona": "7b8e1234-5a67-4cde-b890-123456789abc",
  "cargo": "Recepcionista",
  "sueldo": 1800.0,
  "moneda": "PEN",
  "fechaIngreso": "2025-02-10",
  "estado": true
}
```

Roles: Administrador o Recepcionista.

### Filtrar empleados

```http
GET /api/empleados/filtrado?cargo=Recep&idPersona={guid}&estado=true&pagina=1&tamanoPagina=50
Authorization: Bearer <token>
```

Parámetros opcionales:

- `cargo`: string
- `idPersona`: GUID
- `estado`: boolean

```json
[
  {
    "id": "e1aa1c22-61b1-4e28-a5a2-777777777777",
    "idPersona": "7b8e1234-5a67-4cde-b890-123456789abc",
    "cargo": "Recepcionista",
    "sueldo": 1800.0,
    "moneda": "PEN",
    "estado": true
  }
]
```

## Entrenadores

### Consultar entrenador por ID

```http
GET /api/entrenadores/{id}
Authorization: Bearer <token>
```

```json
{
  "id": "f5aa1c22-61b1-4e28-a5a2-888888888888",
  "idEmpleado": "e1aa1c22-61b1-4e28-a5a2-777777777777",
  "especialidad": "Musculación",
  "estado": true
}
```

Roles: Administrador o Recepcionista.

### Filtrar entrenadores

```http
GET /api/entrenadores/filtrado?especialidad=Musculación&idEmpleado={guid}&estado=true&pagina=1&tamanoPagina=50
Authorization: Bearer <token>
```

Parámetros opcionales:

- `especialidad`: string
- `idEmpleado`: GUID
- `estado`: boolean

```json
[
  {
    "id": "f5aa1c22-61b1-4e28-a5a2-888888888888",
    "idEmpleado": "e1aa1c22-61b1-4e28-a5a2-777777777777",
    "especialidad": "Musculación",
    "estado": true
  }
]
```

## Membresías

### Consultar membresía por ID

```http
GET /api/membresias/{id}
Authorization: Bearer <token>
```

```json
{
  "id": "bcf42af0-2b3b-4e71-9fb1-444444444444",
  "idSocio": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "idPlan": "91cc7f3d-0ac7-4a34-8123-555555555555",
  "idMembresiaAnterior": null,
  "fechaCompra": "2026-12-05",
  "fechaInicio": "2026-12-05",
  "fechaFin": "2027-01-04",
  "precioBase": 150.0,
  "descuentoTotal": 30.0,
  "precioFinal": 120.0,
  "moneda": "PEN",
  "estado": "ACTIVA",
  "promociones": [
    {
      "idPromocion": "5f124bd9-1767-4dbb-90a1-666666666666",
      "descuentoAplicado": 30.0,
      "moneda": "PEN"
    }
  ]
}
```

Valores posibles de `estado`: `ACTIVA`, `VENCIDA`, `CANCELADA`.

Roles: Administrador, Recepcionista o Entrenador.

### Consultar historial de membresías de un socio

```http
GET /api/membresias/socio/{idSocio}?estado=ACTIVA&pagina=1&tamanoPagina=50
Authorization: Bearer <token>
```

Parámetro opcional:

- `estado`: `ACTIVA`, `VENCIDA` o `CANCELADA`

La respuesta es una lista con la misma estructura que una membresía:

```json
[
  {
    "id": "bcf42af0-2b3b-4e71-9fb1-444444444444",
    "idSocio": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "idPlan": "91cc7f3d-0ac7-4a34-8123-555555555555",
    "idMembresiaAnterior": null,
    "fechaCompra": "2026-12-05",
    "fechaInicio": "2026-12-05",
    "fechaFin": "2027-01-04",
    "precioBase": 150.0,
    "descuentoTotal": 30.0,
    "precioFinal": 120.0,
    "moneda": "PEN",
    "estado": "ACTIVA",
    "promociones": []
  }
]
```

Roles: Administrador, Recepcionista o Entrenador.

## Planes de membresía

### Consultar plan por ID

```http
GET /api/planes-membresia/{id}
Authorization: Bearer <token>
```

```json
{
  "id": "91cc7f3d-0ac7-4a34-8123-555555555555",
  "idSede": "cd72e111-4384-4df5-8321-333333333333",
  "nombre": "Mensual Premium",
  "duracionValor": 1,
  "unidadDuracion": "MESES",
  "precio": 150.0,
  "moneda": "PEN",
  "estado": "ACTIVO"
}
```

Valores posibles de `unidadDuracion`: `DIAS`, `SEMANAS`, `MESES`.
Valores posibles de `estado`: `ACTIVO`, `INACTIVO`.

### Filtrar planes

```http
GET /api/planes-membresia/filtrado?idSede={guid}&nombre=Mensual&estado=ACTIVO&pagina=1&tamanoPagina=50
Authorization: Bearer <token>
```

Parámetros opcionales:

- `idSede`: GUID
- `nombre`: string
- `estado`: `ACTIVO` o `INACTIVO`

La respuesta es una lista con la estructura del plan mostrada anteriormente.

Rol: Administrador.

## Promociones

### Consultar promoción por ID

```http
GET /api/promociones/{id}
Authorization: Bearer <token>
```

```json
{
  "id": "5f124bd9-1767-4dbb-90a1-666666666666",
  "idSede": "cd72e111-4384-4df5-8321-333333333333",
  "nombre": "Promoción fin de año",
  "tipoDescuento": "MONTO_FIJO",
  "valorDescuento": 30.0,
  "monedaDescuento": "PEN",
  "fechaInicio": "2026-12-01",
  "fechaFin": "2026-12-31",
  "estado": "ACTIVO",
  "creadoPor": "d9aa5c22-61b1-4e28-a5a2-111111111111",
  "idPlanes": ["91cc7f3d-0ac7-4a34-8123-555555555555"]
}
```

Valores posibles de `tipoDescuento`: `PORCENTAJE`, `MONTO_FIJO`.
Valores posibles de `estado`: `ACTIVO`, `INACTIVO`.

### Filtrar promociones

```http
GET /api/promociones/filtrado?idSede={guid}&nombre=Fin&estado=ACTIVO&vigenteEn=2026-12-10&pagina=1&tamanoPagina=50
Authorization: Bearer <token>
```

Parámetros opcionales:

- `idSede`: GUID
- `nombre`: string
- `estado`: `ACTIVO` o `INACTIVO`
- `vigenteEn`: fecha `yyyy-MM-dd`

La respuesta es una lista con la estructura de promoción mostrada anteriormente.

Rol: Administrador.

## Auditorías

### Filtrar auditorías

```http
GET /api/auditorias/filtrado?idUsuario={guid}&entidad=Miembro&idRegistro={guid}&desde=2026-12-01T00:00:00-05:00&hasta=2026-12-05T23:59:59-05:00&pagina=1&tamanoPagina=50
Authorization: Bearer <token>
```

Parámetros opcionales:

- `idUsuario`: GUID
- `entidad`: string
- `idRegistro`: GUID
- `desde`: DateTimeOffset
- `hasta`: DateTimeOffset
- `pagina`: entero; predeterminado `1`
- `tamanoPagina`: entero; predeterminado `50`

```json
[
  {
    "id": "9da11c22-61b1-4e28-a5a2-999999999999",
    "idUsuario": "d9aa5c22-61b1-4e28-a5a2-111111111111",
    "accion": "CREAR",
    "entidad": "Socio",
    "idRegistro": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "detalle": "Se creó el socio.",
    "fechaHora": "2026-12-05T20:35:05-05:00",
    "direccionIp": "192.168.1.10"
  }
]
```

Rol: Administrador.

## Envíos de credenciales

### Filtrar envíos de credenciales

```http
GET /api/envios-credenciales/filtrado?idUsuario={guid}&estado=ENVIADO&pagina=1&tamanoPagina=50
Authorization: Bearer <token>
```

Parámetros opcionales:

- `idUsuario`: GUID
- `estado`: string
- `pagina`: entero; predeterminado `1`
- `tamanoPagina`: entero; predeterminado `50`

```json
[
  {
    "id": "ada11c22-61b1-4e28-a5a2-aaaaaaaaaaaa",
    "idUsuario": "d9aa5c22-61b1-4e28-a5a2-111111111111",
    "canal": "EMAIL",
    "estado": "ENVIADO",
    "intentos": 1,
    "fechaIntento": "2026-12-05T20:35:05-05:00",
    "fechaEnvio": "2026-12-05T20:35:10-05:00",
    "codigoError": null
  }
]
```

Rol: Administrador.
