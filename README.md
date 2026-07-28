# Total Logistic - Conversor CSV/AES

Monorepo con frontend (HTML/CSS/JS puro) y backend (Node.js), listo para desplegar en Vercel.
Replica la funcionalidad del backend legacy en .NET (`legacy/backend/TotalLogisticController.cs`) y del frontend Angular (`legacy/frontend`), sin frameworks.

## Estructura

```
frontend/   -> pagina de login + aplicacion (HTML/CSS/JS puro)
backend/    -> funciones serverless Node.js (misma API que el backend legacy)
vercel.json -> configuracion de despliegue (rutas API + estaticos)
```

## Autenticacion

No hay base de datos. El acceso esta restringido a un unico usuario, definido directamente en `backend/lib/auth.js`:

- Usuario: `pepe`
- Contraseña: `pipi`

El login (`POST /api/auth/login`) devuelve un JWT (firmado con una clave definida tambien en `backend/lib/auth.js`) que el frontend guarda en `sessionStorage` y envia como `Authorization: Bearer <token>` en cada peticion de conversion.

## Rutas de la API (identicas al backend legacy)

- `POST /api/total-logistic/convert-csv`
- `POST /api/total-logistic/convert-csv-ipsi`
- `POST /api/total-logistic/convert-aes-csv`
- `POST /api/auth/login`

## Desarrollo local

```bash
npm run install:backend
npm run dev
```

Abre `http://localhost:3000` (usuario `pepe` / contraseña `pipi`).

## Despliegue en Vercel

1. Sube el repositorio a Git.
2. Importa el proyecto en Vercel (detectara `vercel.json`).
3. Deploy.

No se requiere configurar ninguna variable de entorno.

## Notas de la migracion

- La logica de agrupacion por capitulo TARIC, la validacion del codigo TARIC (incluida su particularidad de padding) y la busqueda de porcentaje IPSI se han portado literalmente desde el controlador .NET.
- El formateo exacto de decimales de .NET (`decimal.ToString(CultureInfo)`) no tiene equivalente directo en JS; se ha implementado un formateo con coma decimal que preserva el valor numerico sin forzar precision fija.
- `CsvUtils.RemoveSpecialCharacters` no estaba disponible en el codigo fuente proporcionado; se ha implementado una version que elimina separadores (`;`) y saltos de linea para no romper el CSV de salida.
