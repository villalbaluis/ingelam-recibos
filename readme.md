# Ingelam PMS API

API REST desarrollada como solución para el módulo de **Recibo de Materia Prima** del PMS.

El objetivo de la solución es permitir registrar los recibos de materia prima que ingresan a la planta y gestionar parte de su proceso de inspección de calidad mediante lotes de inspección y muestreos.

---

## Tecnologías utilizadas

Para el desarrollo de la solución se utilizaron las siguientes tecnologías:

* .NET 10
* ASP.NET Core Web API
* C#
* Entity Framework Core
* SQL Server
* SQL Server Management Studio
* Postman
* Visual Studio

---

# Estructura de la solución

La solución fue separada en cuatro proyectos (Capas) con el objetivo de mantener responsabilidades claras y evitar concentrar toda la lógica dentro de la API.

```text
IngelamAPI
│
├── IngelamAPI
├── IngelamAPI.Application
├── IngelamAPI.Domain
└── IngelamAPI.Infrastructure
```

### IngelamAPI

Es el punto de entrada de la aplicación.

Su principal responsabilidad es recibir las solicitudes HTTP, enviarlas hacia la capa de aplicación y retornar las respuestas correspondientes.

Aquí se encuentran principalmente:

* Controllers.
* Configuración de la aplicación.
* Manejo global de errores.
* `Program.cs`.

Se buscó mantener los Controllers pequeños y evitar colocar reglas de negocio o acceso directo a la base de datos dentro de ellos.

### IngelamAPI.Application

Contiene los servicios y casos de uso de la aplicación.

Esta capa se encarga de ejecutar las operaciones solicitadas por la API y aplicar las validaciones y reglas necesarias antes de almacenar o consultar información.

También contiene:

* DTOs.
* Interfaces.
* Servicios.
* Excepciones controladas.
* Abstracción para el acceso a datos.
* Configuración de Dependency Injection.

### IngelamAPI.Domain

Contiene los elementos principales que representan el negocio.

Actualmente se encuentran las entidades:

* `ReciboMateriaPrima`
* `LoteInspeccion`
* `Muestreo`

También contiene los estados posibles de los recibos y lotes de inspección mediante enumeraciones.

Esta capa no conoce detalles relacionados con HTTP, SQL Server o Entity Framework.

### IngelamAPI.Infrastructure

Contiene los detalles relacionados con persistencia y acceso a datos.

Aquí se encuentran:

* Entity Framework Core.
* `PmsDbContext`.
* Configuración de las entidades.
* Relaciones entre las tablas.
* Configuración de SQL Server.

La capa Application trabaja con una abstracción (`IApplicationDbContext`) y no directamente con `PmsDbContext`.

De esta forma, Application no necesita conocer cómo se encuentra implementada físicamente la persistencia.

---

# Modelo de datos

La solución utiliza tres entidades principales:

```text
ReciboMateriaPrima
        │
        │ 1 : 0..1 (Uno a Uno)
        ▼
LoteInspeccion
        │
        │ 1 : N (Uno a Muchos)
        ▼
Muestreos
```

## Recibo de materia prima

Representa el ingreso de una materia prima a la planta.

Contiene información como:

* Proveedor.
* Materia prima.
* Placa del vehículo.
* Cantidad.
* Fecha de recepción.
* Estado.

Un recibo comienza siempre en estado:

`PendienteDeCalidad`

Una vez creado, no se implementaron operaciones para modificarlo o eliminarlo, siguiendo las reglas establecidas en el requerimiento.

## Lote de inspección

Representa el proceso de inspección asociado a un recibo.

Cada recibo puede tener un único lote de inspección.

El lote comienza en estado:

`Pendiente`

La relación se protege tanto desde la aplicación como desde la base de datos, donde `ReciboId` posee una restricción `UNIQUE`.

Esto evita que accidentalmente se registren varios lotes para el mismo recibo.

## Muestreos

Representan la información obtenida durante las inspecciones realizadas sobre un lote.

Inicialmente se planteó una relación de un único muestreo por lote.

Durante el desarrollo el requerimiento fue actualizado para permitir **múltiples muestreos por lote de inspección**.

La solución fue modificada para soportar la nueva relación:

```text
LoteInspeccion 1 ─────── N Muestreos
```

Por este motivo, `LoteInspeccionId` no posee una restricción `UNIQUE`.

En su lugar se creó un índice normal sobre esta columna para facilitar las consultas de los muestreos asociados a un lote.

---

# Base de datos

La aplicación utiliza SQL Server.

El script:

```text
IngelamPmsDb.sql
```

contiene la creación de:

* Base de datos.
* Tablas.
* Llaves primarias.
* Llaves foráneas.
* Restricciones.
* Índices.

La base de datos utilizada por la aplicación se llama:

```text
IngelamPmsDb
```

Para crearla, basta con abrir el script utilizando SQL Server Management Studio y ejecutarlo.

---

# Configuración de conexión

La cadena de conexión se encuentra en:

```text
appsettings.json
```

Ejemplo:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=SERVIDOR\\INSTANCIA;Database=IngelamPmsDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```


La solución desarrollada fue probada utilizando Windows Authentication.

---

# Ejecución del proyecto

Para ejecutar la aplicación:

1. Abrir la solución en Visual Studio.
2. Verificar que SQL Server se encuentre iniciado.
3. Ejecutar `IngelamPmsDb.sql` si la base de datos todavía no ha sido creada.
4. Configurar `DefaultConnection` en `appsettings.json`.
5. Establecer `IngelamAPI` como proyecto de inicio.
6. Compilar la solución.
7. Ejecutar la API.
8. Utilizar Postman para realizar las solicitudes.

---

# Funcionalidades implementadas

Durante el tiempo disponible se implementaron los siguientes requerimientos.

### RF-001 - Crear recibo de materia prima

Permite registrar un nuevo recibo.

```http
POST /api/recibos
```

Ejemplo:

```json
{
  "proveedor": "Alimentos del Valle",
  "materiaPrima": "Soya",
  "placaVehiculo": "ABC987",
  "cantidad": 2500.50
}
```

El estado inicial del recibo es asignado automáticamente como `PendienteDeCalidad`.

---

### RF-002 - Consultar recibos

Permite consultar los recibos registrados.

```http
GET /api/recibos
```

---

### RF-003 - Consultar detalle de recibo

Permite consultar toda la información correspondiente a un recibo.

```http
GET /api/recibos/{id}
```

Además de los datos principales del recibo, se incluye:

```text
Recibo
 └── Lote de inspección
      └── Muestreos
```

Si el recibo todavía no tiene un lote asociado, `loteInspeccion` será `null`.

Si el lote existe pero todavía no tiene muestreos, se retorna una colección vacía.

---

### RF-004 - Registrar lote de inspección

Permite registrar el lote asociado a un recibo.

```http
POST /api/recibos/{reciboId}/lote-inspeccion
```

Antes de crearlo se valida:

* Que el recibo exista.
* Que el recibo no tenga previamente otro lote.

El estado inicial del lote es `Pendiente`.

Si el recibo no existe se retorna `404 Not Found`.

Si ya posee un lote se retorna `409 Conflict`.

---

### RF-005 - Registrar muestreo

Permite registrar muestreos asociados a un lote de inspección.

```http
POST /api/lotes-inspeccion/{loteId}/muestreos
```

Ejemplo:

```json
{
  "descripcion": "La muestra presenta condiciones adecuadas de color, olor y apariencia."
}
```

Un mismo lote puede contener múltiples muestreos.

Antes de registrar un muestreo se valida:

* Que el lote exista.
* Que el lote continúe en estado `Pendiente`.

No se permite registrar nuevos muestreos cuando un lote ya ha sido aprobado o rechazado.

---

# Manejo de errores

Se implementó un middleware para centralizar el manejo de errores de la aplicación.


Entre las respuestas manejadas se encuentran:

| Situación               | Respuesta                   |
| ----------------------- | --------------------------- |
| Solicitud correcta      | `200 OK`                    |
| Recurso creado          | `201 Created`               |
| Datos inválidos         | `400 Bad Request`           |
| Recurso inexistente     | `404 Not Found`             |
| Conflicto con una regla | `409 Conflict`              |
| Error inesperado        | `500 Internal Server Error` |

Los errores inesperados son registrados internamente y al consumidor de la API se le entrega una respuesta controlada.

---

# Decisiones de diseño

Durante el desarrollo se tomaron algunas decisiones buscando mantener la solución sencilla y organizada.

### Separación por responsabilidades

Se utilizaron proyectos independientes para API, Application, Domain e Infrastructure.

El objetivo no fue agregar complejidad innecesaria, sino evitar mezclar responsabilidades como acceso a datos, reglas de aplicación y comunicación HTTP.

### Abstracción del acceso a datos

Application no utiliza directamente `PmsDbContext`.


Infrastructure implementa esta abstracción mediante Entity Framework Core.

Esto permite mantener Application independiente de la implementación concreta de persistencia.

### Estados mediante enumeraciones

Los estados de recibos y lotes se representan mediante `enum` en C# y valores enteros en SQL Server.

La base de datos también contiene restricciones para impedir estados diferentes a los definidos.

### Protección de relaciones

La relación entre recibo y lote se protege mediante una restricción `UNIQUE`.

De esta manera la regla de un único lote por recibo no depende exclusivamente del código de la aplicación.

### Sin modificación o eliminación de recibos

No se implementaron endpoints `PUT` o `DELETE` para los recibos porque el requerimiento establece que una vez registrados no deben modificarse ni eliminarse.

---

# Requerimientos pendientes

Debido al tiempo disponible para el desarrollo de la prueba, quedaron pendientes los siguientes requerimientos:

### RF-006 - Aprobar lote de inspección

La operación deberá cambiar:

```text
Lote:
Pendiente → Aprobado

Recibo:
PendienteDeCalidad → AprobadaPorCalidad
```

Ambos cambios deberán realizarse como parte de la misma operación.

### RF-007 - Rechazar lote de inspección

La operación deberá cambiar:

```text
Lote:
Pendiente → Rechazado

Recibo:
PendienteDeCalidad → RechazadaPorCalidad
```

También deberá impedirse modificar nuevamente un lote que ya haya alcanzado un estado final.

La estructura actual de la solución permite incorporar ambos casos sin modificar la arquitectura existente.

---

# Estado de la solución

Quedaron implementados y testeados:

```text
RF-001  Crear recibo                  ✓
RF-002  Consultar recibos             ✓
RF-003  Consultar detalle             ✓
RF-004  Registrar lote                ✓
RF-005  Registrar muestreo            ✓
RF-006  Aprobar lote                  Pendiente
RF-007  Rechazar lote                 Pendiente
```

Durante las pruebas se verificaron los flujos principales utilizando Postman y SQL Server Management Studio.
