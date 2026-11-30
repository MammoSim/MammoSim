# Ejecución y despliegue

## Componentes publicados

| Componente                                  | Ubicación                                  |
| ------------------------------------------- | ------------------------------------------ |
| Aplicación React, build Unity y modelos GLB | https://mammosim.web.app                   |
| API FastAPI                                 | https://mammosim.onrender.com              |
| Cuentas                                     | Firebase Authentication, proyecto mammosim |
| Persistencia                                | Firestore, proyecto mammosim               |

Estas direcciones identifican los servicios configurados; no acreditan su disponibilidad ni una nueva ejecución de pruebas. La ruta raíz de FastAPI puede responder 404; no es la página web del proyecto.

## Requisitos del entorno

* Node.js y npm compatibles con frontend/package.json y su archivo de bloqueo.
* Python compatible con backend/requirements.txt. Registrar las versiones utilizadas en cada ejecución; no asumir que la versión predeterminada del proveedor coincide con la probada.
* Unity según ProjectSettings/ProjectVersion.txt del proyecto que se exportará. Los reportes históricos indican Unity 6000.6.2f1.
* Acceso al proyecto Firebase y al servicio Render para publicar.

## Backend local

Desde la raíz:

```powershell
cd backend
python -m venv .venv
.\.venv\Scripts\Activate.ps1
python -m pip install -r requirements.txt
```

Configurar un .env local dentro de backend con los nombres que espera app/config.py:

```dotenv
FIREBASE_PROJECT_ID=mammosim
GOOGLE_APPLICATION_CREDENTIALS=C:/ruta/privada/cuenta-servicio.json
CORS_ORIGINS=http://localhost:5173
```

El archivo de cuenta de servicio se obtiene por un administrador del proyecto y se almacena fuera de Git. No compartir su contenido en documentación. Si se omite su ruta, el entorno debe proporcionar credenciales por defecto válidas; Render no las obtiene automáticamente de Firebase.

```powershell
python -m uvicorn app.main:app --reload --port 8000
```

## Frontend local y build

Desde la raíz, en otra terminal:

```powershell
cd frontend
npm ci
```

Crear frontend/.env.development:

```dotenv
VITE_API_URL=http://localhost:8000
```

Crear frontend/.env.production para generar el build publicado:

```dotenv
VITE_API_URL=https://mammosim.onrender.com
```

No poner punto y coma ni barra final. Las variables VITE\_ son públicas y se incorporan al compilar; nunca deben contener claves privadas. Cambiar una variable de producción requiere volver a generar el build.

```powershell
npm run dev
```

Para revisar el build de producción:

```powershell
npm run build
npm run preview -- --port 5173
```

Detener primero el servidor de desarrollo para liberar ese puerto. El preview consulta Render cuando el build utiliza la configuración de producción.

## Unity WebGL y modelos

1. Confirmar el proyecto y la escena a exportar; el repositorio contiene referencias históricas a unity/MammoSim y SimulacionUnity. No intercambiar builds de proyectos distintos sin comprobar la escena.
2. Fuera de Play, seleccionar ApiClient y verificar Base Url: https://mammosim.onrender.com, sin barra final, y datos de ejemplo desactivados.
3. En el cargador de modelos, verificar https://mammosim.web.app/modelos/; aquí se conserva la barra final para concatenar nombres.
4. Guardar la escena y exportar WebGL. Un cambio en C# o en el Inspector no modifica el build ya exportado.
5. Copiar juntos loader, framework, data y wasm de la misma exportación a frontend/public/build. Respetar las mayúsculas de la carpeta y las rutas reales de SimulationPage.tsx.
6. Mantener los GLB y ATRIBUCION.txt en frontend/public/modelos.
7. Si cambian las extensiones por compresión, ajustar las rutas y los encabezados correspondientes antes de publicar. No reutilizar una configuración de archivos sin comprimir para archivos .br o .gz.

## Render

| Parámetro                        | Valor configurado                                                               |
| -------------------------------- | ------------------------------------------------------------------------------- |
| Root Directory                   | backend                                                                         |
| Build Command                    | pip install -r requirements.txt                                                 |
| Start Command                    | uvicorn app.main:app --host 0.0.0.0 --port $PORT                                |
| FIREBASE\_PROJECT\_ID            | mammosim                                                                        |
| GOOGLE\_APPLICATION\_CREDENTIALS | /etc/secrets/firebase-service-account.json                                      |
| CORS\_ORIGINS                    | http://localhost:5173,https://mammosim.web.app,https://mammosim.firebaseapp.com |

El JSON privado se configura como Secret File con el nombre firebase-service-account.json. El comando usa $PORT del entorno Render. Verificar la rama seleccionada: durante la preparación se utilizó develop; cambiarla a main solo cuando la versión aprobada esté integrada allí. Auto-Deploy actualiza la rama configurada independientemente del despliegue de Hosting.

El plan gratuito puede suspender el servicio por inactividad y demorar la primera petición. Registrar esta condición en las pruebas de disponibilidad y tiempos.

## Firebase Hosting

La configuración está en frontend/firebase.json y frontend/.firebaserc. El directorio publicado es dist y las rutas de React se reescriben a index.html. La configuración actual incluye una política de caché para /build/\*\*; comprobar que coincide con la carpeta exportada.

Desde frontend, con la CLI de Firebase instalada:

```powershell
firebase login
firebase use mammosim
npm run build
firebase deploy --only hosting
```

El despliegue manual publica los archivos locales de dist: no necesita push previo y no actualiza Render. No usar firebase init para reemplazar una configuración existente sin revisarla. Comprobar los dominios autorizados de Firebase Authentication para los flujos utilizados.

## Comprobación de publicación

* Iniciar sesión con estudiante y docente, y comprobar el rechazo de una selección de rol incorrecta.
* Revisar en Network que las peticiones de React y Unity apunten a Render y no a localhost.
* Abrir catálogo, modelos e historial; recargar una ruta interna directamente.
* Completar una práctica individual y comprobar su historial.
* Completar una sesión con código y comprobar que el docente del curso vea el detalle.
* Probar la versión móvil y los controles de rotación y zoom.
* Registrar fecha, commit, build de Unity, navegador, resultado y evidencia.

## Preparación de main

Consultar la [revisión documental y pendientes](revision_documental.md). Una publicación exitosa y un build sin errores no sustituyen una prueba integral ni cierran automáticamente defectos históricos. La automatización mediante GitHub Actions debe documentarse si se configura; no se presupone habilitada.
