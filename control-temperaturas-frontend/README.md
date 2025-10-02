# Control de Temperaturas Frontend

Aplicación SPA construida con Vue 3, Vite y TailwindCSS para la gestióin de formularios de control de temperaturas. Consume la API de `ControlTemperaturas.API` y permite crear, editar, listar y revisar los registros.

## Requisitos previos
- Node.js 21 LTS o superior (recomendado ultima version 22)
- npm  (incluido con Node)
- Acceso a la API .NET (ver README del backend) y URL base disponible

## Puesta en marcha
1. **Instalar dependencias**
   ```bash
   npm install
   ```
2. **Configurar variables de entorno**
   Crear un archivo `.env.local` (o `.env`) en la raiz del proyecto con la URL del backend:
   ```env
   VITE_API_URL=http://localhost:5113/api
   ```
3. **Levantar el servidor de desarrollo**
   ```bash
   npm run dev
   ```
   El proyecto se abrirá en `http://localhost:5173/`.

## Scripts disponibles
- `npm run dev`  modo desarrollo con recarga en caliente
- `npm run build`  genera el build de producción en `dist/`
- `npm run preview`  sirve el build generado para verificación manual

## Estructura relevante
- `src/views/`  páginas principales (lista, detalle, reportes, formulario)
- `src/stores/` estado global con Pinia
- `src/api/` capa de acceso HTTP (Axios)
- `src/composables/` lógica reutilizable para formularios, reportes y detalle
- `src/types/` definiciones TypeScript compartidas con la API

## Integraci�n con la API
- El CORS está configurado para `http://localhost:5173` en el backend
- Asegúrate de que la API esté corriendo antes de usar la aplicación
- Ajusta `VITE_API_URL` si la API se hospeda en un dominio o puerto diferente

## Recomendaciones adicionales
- Usa `.nvmrc` (opcional) o tu gestor de versiones de Node para asegurar la versión
- Considera ejecutar `npm run build` antes de desplegar en producción
- Revisa el archivo `src/types/index.ts` cuando el backend cambie los contratos
