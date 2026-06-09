# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

Legacy .NET Windows Forms desktop app (GesProDiseño, .NET Framework 4.8) being migrated to a modern Next.js 14 web application. Both coexist in this repo. The web app connects to the same existing SQL Server database used by the legacy system.

**Architecture decision:** 100% Next.js — no separate .NET backend. Do not suggest ASP.NET Core, Entity Framework, or any .NET backend for the web app.

## Build & Dev Commands

### Next.js Web App
```bash
npm run dev          # Start dev server
npm run build        # Production build
npm run lint         # ESLint
npm run format       # Prettier
npx tsc --noEmit     # Type check
npx vitest run       # Run all unit tests
npx vitest run src/path/to/file.test.ts  # Single test
npx playwright test  # E2E tests
npx prisma migrate dev    # Run DB migrations
npx prisma generate       # Regenerate Prisma client
npx prisma studio         # Visual DB browser
npx shadcn-ui add [name]  # Add UI component (never edit components/ui/ manually)
```

### Legacy .NET App
Build via Visual Studio or MSBuild. Target: .NET Framework 4.8, x86 platform. Solution file: `GesProDiseño.sln`.

## Tech Stack (Web App)

| Layer | Technology | Key Constraint |
|-------|-----------|----------------|
| Framework | Next.js 14 (App Router) | No Pages Router |
| Language | TypeScript ^5.4 strict | No `any`, no plain JS files |
| Styling | Tailwind CSS ^3.4 | No CSS Modules, no styled-components |
| UI | shadcn/ui + Radix UI | Install via CLI only, never edit manually |
| API | tRPC v11 | No manual REST endpoints for internal use |
| Validation | Zod ^3.23 | No Yup, Joi, Valibot |
| Auth | Auth.js v5 (NextAuth) | Google OAuth, DB sessions via Prisma |
| ORM | Prisma ^5.14 | No raw SQL, no TypeORM, no Drizzle |
| DB | SQL Server | Existing company server |
| i18n | next-intl ^3.14 | ES (primary) + EN, both required simultaneously |
| State | Zustand ^4.5 | UI state only; server state via TanStack Query/tRPC |
| Forms | React Hook Form + Zod | No Formik |
| Testing | Vitest (unit) + Playwright (E2E) | |

**Prohibited deps:** axios, moment.js, lodash, jQuery, Redux, styled-components, Formik, class-transformer, express/fastify

## Architecture

```
src/
  app/                    # Routes & layouts ONLY — zero business logic
    [locale]/             # i18n segment (es | en)
      (auth)/             # Public routes (login)
      (app)/              # Protected routes (dashboard, features)
    api/trpc/[trpc]/      # tRPC handler
    api/auth/[...nextauth]/ # Auth.js handler
  components/
    ui/                   # shadcn/ui — DO NOT edit manually
    shared/               # Cross-feature reusable components
    features/[name]/      # Feature-specific components
  server/                 # Server-only: tRPC routers, business logic
    routers/              # One router per business domain
  lib/                    # Library configs (auth, db, trpc, env, utils)
    db/prisma.ts          # Prisma singleton
    env.ts                # Env vars validated with Zod
  hooks/                  # Custom React hooks
  stores/                 # Zustand stores (UI state only)
  types/                  # Shared TypeScript types
  constants/              # App constants, color mappings, asset paths
  messages/               # i18n: es.json + en.json
  middleware.ts           # Auth guard + i18n routing
prisma/
  schema.prisma           # DB schema
  migrations/             # Prisma migrations
```

## Cross-Cutting Rules

- **Server Components by default** — add `'use client'` only when explicitly needed
- **Never hardcode colors** — use CSS variables from the design system
- **Never hardcode strings in JSX** — use next-intl; create entries in both es.json and en.json simultaneously
- **No business logic in `app/` route files** — move to tRPC routers or server actions
- **No importing from `server/` in Client Components**
- **Mobile-first** — design for mobile, scale up with breakpoints
- **Validate all user/API input with Zod**
- **Validate env vars with Zod at startup** (`src/lib/env.ts`)

## Naming Conventions

| Type | Convention | Example |
|------|-----------|---------|
| Component | PascalCase.tsx | `UserProfileCard.tsx` |
| Hook | camelCase with `use` | `useUserProfile.ts` |
| tRPC Router | camelCase.router.ts | `users.router.ts` |
| Zustand Store | camelCase.store.ts | `ui.store.ts` |
| Type/Interface | PascalCase | `UserProfileProps` |
| Constant | UPPER_SNAKE_CASE | `MAX_UPLOAD_SIZE` |
| Route folder | kebab-case | `user-profile/page.tsx` |
| Enum | PascalCase | `UserRole` |

Use `interface` for object shapes (props, entities). Use `type` for unions, intersections, and Zod inferred types.

## Commit Format

Conventional Commits in Spanish imperative:
```
tipo(scope): descripción corta
```
Types: `feat`, `fix`, `refactor`, `docs`, `chore`, `style`, `test`, `perf`

## Code Quality

- ESLint: `next/core-web-vitals` + `@typescript-eslint/recommended-type-checked` + `security`
- Prettier: single quotes, trailing commas, 100 char width, Tailwind plugin
- Pre-commit: Husky + lint-staged (eslint --fix, prettier, vitest related)
- Max component size: ~200 lines; max function size: ~30 lines
- Extract shared logic at 3rd repetition, not before

## New Dependency Checklist

Before adding a package not in the approved stack: >1M weekly downloads, actively maintained (commit in last 6 months), TypeScript support, <50KB bundle impact.
