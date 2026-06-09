# Proceso: Implementación del dashboard web (Sección Proyectos)

## Objetivo

Tener un dashboard web que replique la sección **Proyectos** del sistema de escritorio, usando como referencia visual la tercera imagen (“Gestión de Proyectos Premium”) e incorporando la lógica de **Crear Cliente** analizada en el .NET.

## Entradas

- Análisis en [ANALISIS-DASHBOARD-WEB-PROYECTOS.md](./ANALISIS-DASHBOARD-WEB-PROYECTOS.md).
- Imagen 1: menú actual (Proyectos: Administrar Clientes, Crear Proyectos, Consulta de proyectos).
- Imagen 2: pantalla Administración Proyectos → Clientes → Crear Clientes.
- Imagen 3: maqueta del dashboard web (sidebar, cabecera, detalle de proyecto/orden).

## Stack objetivo (según reglas del proyecto)

- Next.js 14 (App Router), TypeScript, Tailwind CSS.
- tRPC + Zod para API y validación.
- Prisma + SQL Server (misma BD o réplica del .NET).
- next-intl (es/en), next-themes (dark mode opcional).
- Componentes: shadcn/ui + Radix.

## Orden del proceso

```
1. Crear app Next.js (si no existe)
2. Layout base: sidebar + header (referencia imagen 3)
3. Navegación: Proyectos, Tablero, Entregas, Contactos, Documentos
4. Prisma + SQL Server y modelos (Clientes, Proyectos, etc.)
5. tRPC: routers clientes y proyectos (list, byId, create, update)
6. Página listado proyectos + búsqueda
7. Página detalle proyecto/orden (ID, estado, progreso, sitio, contacto, equipo)
8. Flujo Nuevo Proyecto
9. Formulario Crear/Editar Cliente (campos y validaciones del .NET)
10. i18n, seguridad y pruebas
```

## Criterios de aceptación (resumen)

- Sidebar y cabecera alineados a la imagen de referencia.
- Sección Proyectos con listado, detalle de orden y “Nuevo Proyecto”.
- Crear/Editar Cliente con los mismos campos y reglas que CuCrearClientes (incl. sigla única y email válido).
- Textos en ES/EN vía next-intl; sin colores ni cadenas hardcodeados en UI.
- Validación de entradas con Zod; API vía tRPC.

## Siguiente paso

Si el proyecto Next.js ya existe en el repositorio, continuar por la **Fase 2** (Prisma + tRPC) y luego las vistas. Si no existe, ejecutar la **Fase 1** (scaffold de Next.js + layout + navegación) según [ANALISIS-DASHBOARD-WEB-PROYECTOS.md](./ANALISIS-DASHBOARD-WEB-PROYECTOS.md).
