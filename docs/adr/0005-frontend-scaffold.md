# ADR 0005 — Scaffold del frontend

**Fecha:** 2026-08-27
**Estado:** Aceptado — falta correr `npm install` (ver nota al final)

## Qué se generó

`npm create vite@latest frontend -- --template react-ts` + dependencias agregadas a `package.json`:

- `@mui/material`, `@emotion/react`, `@emotion/styled`, `@mui/icons-material`, `@fontsource/roboto` (MUI + su fuente recomendada, autoalojada en vez de por CDN de Google Fonts).
- `react-router-dom` para ruteo.
- `axios`, con un cliente (`src/api/client.ts`) que adjunta automáticamente el JWT guardado en `localStorage` a cada request vía interceptor.

Estructura:

```
frontend/src/
├── api/client.ts        # instancia de axios + helpers de token (save/get/clear)
├── theme/theme.ts        # tema de MUI (paleta, tipografía)
├── layouts/MainLayout.tsx  # AppBar + Drawer de navegación
├── pages/LoginPage.tsx      # formulario de login contra /api/auth/login
├── pages/DashboardPage.tsx  # placeholder de la pantalla de activos
└── routes/AppRoutes.tsx     # rutas + guardia de autenticación simple (basada en presencia de token)
```

`RequireAuth` en `AppRoutes.tsx` es deliberadamente simple: solo comprueba que exista un token en `localStorage`, no valida su expiración ni hace refresh. Suficiente para el MVP; si se necesita expiración proactiva o refresh tokens, es un cambio localizado en `api/client.ts` + `AppRoutes.tsx`.

## Nota importante: por qué no corrí `npm install` yo mismo

Igual que con el backend (ADR 0002), el paquete de dependencias quedó **declarado en `package.json` pero sin instalar (`node_modules` no existe)**. La razón esta vez es distinta a la del backend: el puente a tu máquina corre sobre una carpeta de Windows montada dentro de una VM Linux (WSL), y ese tipo de montaje es conocido por ser muy lento para operaciones con muchos archivos pequeños (exactamente lo que hace `npm install` al escribir `node_modules`) — los intentos tardaron más del límite de tiempo por comando y dejaron instalaciones a medias que después fallaban con errores de archivo/carpeta no vacíos.

**Antes de `npm run dev`, corre esto una vez en tu propia terminal de Windows** (ahí no hay overhead de montaje, debería tardar segundos):

```powershell
cd frontend
npm install
npm run dev
```

## Limpieza

Se eliminaron los archivos de ejemplo del template de Vite que ya no se usan (`src/App.css`, `src/index.css`, `src/assets/*`) y se actualizó el `<title>` de `index.html` a "TechAsset".
