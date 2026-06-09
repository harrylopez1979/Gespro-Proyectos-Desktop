# Análisis y proceso: Dashboard web — Sección Proyectos

## 1. Resumen del sistema .NET actual

### 1.1 Aplicación de escritorio (GesProDiseño)

- **Tecnología:** Windows Forms (.NET Framework 4.8), C#, SQL Server vía `DaoLibrary` y `ConexionClass`.
- **Estructura:** Formulario principal (`FrmDiseñoPrincipalcs`) con menú lateral (NetBar), área de contenido y barra de estado (proceso, nombre, cargo).
- **Módulos del menú (imagen 1):**
  - **Proyectos:** Administrar Clientes, Crear Proyectos, Consulta de proyectos.
  - Otros: Personal, Base Materiales, Almacén, Optimización, Gestión de Producción.

### 1.2 Flujo “Administrar Clientes” (imagen 2)

- Desde **Proyectos → Administrar Clientes** se abre el formulario **FrmClientes** (“Administración Proyectos”).
- **FrmClientes** tiene un panel lateral con:
  - **Crear Clientes**
  - **Consultar Clientes**
  - **Contacto**
  - **Consultar Contactos**
- Al elegir **Crear Clientes** se carga el UserControl **CuCrearClientes** en el panel derecho.

---

## 2. Análisis detallado: Crear Cliente (CuCrearClientes)

### 2.1 Campos del formulario

| Campo (label)   | Control        | Validación / Notas                                      |
|-----------------|----------------|---------------------------------------------------------|
| Código Cliente  | TxtCodigo      | Solo lectura; se muestra en modo edición               |
| Razón Social    | TxtRazonSocial | Obligatorio                                             |
| País            | TxtPais        | Obligatorio, mayúsculas                                |
| Ciudad          | TxtCiudad      | Obligatorio, mayúsculas                                |
| Dirección       | TxtDireccion   | Obligatorio                                             |
| Teléfono        | TxtTelefono    | Obligatorio                                             |
| @email          | TxtEmail       | Obligatorio + validación regex de email                |
| Sigla           | TxtSigla       | Obligatorio, máx. 3 caracteres, única en BD            |
| Nit             | txtNit         | Máscara 9 dígitos                                      |
| Dígito verificación | txtDigitoverificacion | 1 dígito; NIT se guarda como "999999999-9"   |
| Logo            | PbLogoEmpresa  | Imagen opcional (JPG); por defecto “imagen no disponible” |

### 2.2 Validaciones (validadBotones)

- Todos los campos anteriores obligatorios (salvo logo).
- Email: expresión regular tipo `\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*`.
- Sigla: se valida unicidad con `SqlCliente.validarSigla(cc)` antes de insertar.

### 2.3 Operaciones

- **Crear:** `slqConsultas(..., "Agregar", ...)` → `SqlCliente.insertar(...)`. Tras insertar, limpia controles y carga `CuConsultaClientes` en el panel.
- **Actualizar:** constructor `CuCrearClientes(int codCliente)` carga datos con `consultaSql(codCliente)`; botón Actualizar llama `slqConsultas(..., "Actualizar", ...)` → `SqlCliente.Actualizar(...)`.

### 2.4 Modelo de datos (ClientesClase / tabla Clientes)

- **CodCliente** (int) — código interno.
- **NomCLiente** → en BD: `Nombre_Cliente`.
- **Direccion**, **Ciudad**, **Pais**, **Telefono**, **Email**.
- **Logo** (byte[]).
- **Sigla** (string, único).
- **Nit** (string, formato "999999999-9").

Tabla referenciada en SQL: `Clientes` (columnas: Codigo_cliente, Nombre_Cliente, Direccion, Ciudad, Pais, Telefono, email, Logo, Sigla, Nit). Existe también `Contactos_Clientes` vinculada a clientes.

---

## 3. Referencia de diseño: Dashboard web (imagen 3)

### 3.1 Descripción de la interfaz objetivo

- **Título:** “Gestión de Proyectos Premium” / portal empresarial.
- **Layout:** barra lateral izquierda + cabecera superior + área de contenido principal.

### 3.2 Barra lateral

- Logo y nombre: “Cma Ingeniería” + “ENTERPRISE PORTAL”.
- Navegación: Tablero, **Proyectos** (activo), Entregas, Contactos, Documentos.
- Botón destacado: **“Nuevo Proyecto”** (azul oscuro, con ícono +).
- Pie: avatar, nombre de usuario (“Ing. Carlos Mendoza”), rol (“Administrador”), ícono de configuración.

### 3.3 Cabecera

- Título de sección: “PROYECTOS DETALLES DE ORDEN”.
- Título del proyecto: “Orden de Trabajo: Sistema de Control Industrial”.
- Buscador: placeholder “Buscar expedientes...”.
- Ícono de notificaciones (campana).

### 3.4 Área de contenido (detalle de proyecto/orden)

- **Identificación:** ID (ej. “CMA-2023-OT-8921”), estado (“ACTIVO”), “Actualizado hace X”.
- **Progreso:** porcentaje (72%) y barra por etapas: Ingeniería Finalizada, Pruebas de Calidad, Instalación en Sitio, Cierre.
- **Sitio de entrega:** mapa (ej. Google Maps), dirección de planta, ciudad/estado/CP, puerta de acceso, referencia de seguridad, botón “Editar Mapa”.
- **Contacto de entrega:** tag VERIFICADO, nombre/cargo, email (con copiar), teléfono, instrucciones adicionales.
- **Equipo asignado:** avatares + “+2”.
- Acciones: “Exportar Reporte”, “Guardar Cambios”.

---

## 4. Mapeo: .NET → Dashboard web (sección Proyectos)

| Concepto .NET           | En el dashboard web (referencia)                    |
|-------------------------|----------------------------------------------------|
| Módulo Proyectos        | Navegación lateral “Proyectos” + vistas asociadas |
| Administrar Clientes    | Sección “Contactos” o subsección Clientes         |
| Crear Clientes          | Formulario “Crear Cliente” (misma lógica, nueva UI) |
| Crear Proyectos         | Botón “Nuevo Proyecto” + flujo de alta de proyecto |
| Consulta de proyectos   | Listado/búsqueda (“Buscar expedientes”) + detalle de orden |
| Detalle proyecto        | Vista “PROYECTOS DETALLES DE ORDEN” (ID, estado, progreso, sitio, contacto, equipo) |

Los datos del .NET (Clientes, Proyectos, Contactos_Clientes, órdenes de trabajo, sitios de entrega) deben poder servirse desde una API (por ejemplo tRPC) y mostrarse/editarse en estas vistas.

---

## 5. Proceso recomendado para implementar el dashboard web

### Fase 1: Base del proyecto web

1. **Crear proyecto Next.js 14** (App Router), TypeScript, Tailwind, next-intl (es/en).
2. **Configurar diseño base:** variables CSS (colores, radios), layout con sidebar + header según imagen 3.
3. **Implementar navegación:** rutas Tablero, Proyectos, Entregas, Contactos, Documentos; botón “Nuevo Proyecto” y bloque de usuario en el sidebar.

### Fase 2: Datos y API

4. **Conectar a SQL Server:** Prisma con el mismo servidor/BD que usa el .NET (o réplica), leyendo tablas existentes (Clientes, Contactos_Clientes, proyectos, OT, etc.).
5. **Definir routers tRPC:** al menos `clientes` (list, byId, create, update) y `proyectos` (list, byId, create, update, detalle para “detalles de orden”).
6. **Validar con Zod** todos los inputs (crear/actualizar cliente y proyecto), alineados a los campos y reglas del .NET.

### Fase 3: Sección Proyectos

7. **Vista listado de proyectos:** página bajo `/proyectos` con búsqueda (“Buscar expedientes”), tabla o cards y enlace al detalle.
8. **Vista detalle de proyecto/orden:** página tipo `/proyectos/[id]` con:
   - ID y estado
   - Barra de progreso por etapas
   - Bloque sitio de entrega (dirección, mapa si aplica)
   - Bloque contacto de entrega
   - Equipo asignado
   - Botones Exportar reporte y Guardar cambios
9. **Flujo “Nuevo Proyecto”:** formulario/modal para crear proyecto (campos mínimos alineados a ProyectosClase / OT en .NET).

### Fase 4: Clientes (equivalente a “Crear Cliente”)

10. **Listado de clientes:** dentro de Contactos o Proyectos, según navegación acordada.
11. **Formulario Crear/Editar Cliente:** mismos campos y reglas que CuCrearClientes (razón social, dirección, ciudad, país, teléfono, email, sigla, NIT con dígito, logo opcional); validación de sigla única y email; uso de tRPC para create/update.

### Fase 5: Ajustes y entrega

12. **i18n:** textos en `es.json` y `en.json` (sin hardcodear cadenas en UI).
13. **Seguridad:** validación de env, headers, no exponer secretos; en futura autenticación, proteger rutas y procedures.
14. **Pruebas:** al menos tests de utilidades de validación y de procedures críticos (crear/actualizar cliente).

---

## 6. Checklist de equivalencia “Crear Cliente” (.NET → Web)

- [ ] Razón Social, País, Ciudad, Dirección, Teléfono, Email, Sigla (máx. 3, única), NIT + dígito verificación.
- [ ] Validación de email (regex o Zod).
- [ ] Validación de sigla única antes de insertar.
- [ ] Logo opcional (subida de imagen, almacenamiento como en .NET o URL).
- [ ] Modos Crear y Actualizar; en edición, cargar datos por id/codCliente.
- [ ] Mensajes de éxito/error y manejo de errores de API.

Este documento sirve como especificación para desarrollar el dashboard web de la sección Proyectos y la funcionalidad equivalente a “Crear Cliente”, usando la tercera imagen como referencia de diseño.
