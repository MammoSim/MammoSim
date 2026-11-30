# Guía del equipo backend

Esta guía reúne la configuración y las reglas de trabajo del backend FastAPI. La descripción de endpoints y sus respuestas se mantiene en [ENDPOINTS.md](endpoints.md); el modelo de persistencia, en [ESQUEMA\_BASE\_DE\_DATOS.md](esquema_base_de_datos.md).

## Responsabilidades

React y Unity WebGL consultan FastAPI mediante HTTP con el token de Firebase Authentication. React entrega a Unity el token y el contexto de la modalidad. Unity usa ApiClient para las peticiones de simulación. Solo FastAPI accede a Firestore.

La lógica del tutor reside en el backend y selecciona recomendaciones preconfiguradas a partir de la decisión inicial. La puntuación también se calcula en el servidor.

## Ejecución local

Desde la carpeta backend:

```powershell
python -m venv .venv
.\.venv\Scripts\Activate.ps1
python -m pip install -r requirements.txt
python -m uvicorn app.main:app --reload --port 8000
```

Configura FIREBASE\_PROJECT\_ID, GOOGLE\_APPLICATION\_CREDENTIALS y CORS\_ORIGINS según la [guía de operación](../../05-operacion.md). La credencial de servicio nunca se incluye en Git ni en el frontend.

## Pruebas

Desde la raíz del repositorio, con las dependencias de prueba instaladas:

```powershell
python -m pytest backend/tests tests
```

Las pruebas que utilizan FakeDb no necesitan acceso a Firestore. Consulta el [plan](../../04-pruebas/plan-pruebas.md), los [resultados históricos](../../04-pruebas/resultados-pruebas.md) y los [defectos registrados](../../04-pruebas/registro-defectos.md). No se fija aquí un número de pruebas aprobadas: depende de la versión ejecutada.

## Organización del backend

| Área                        | Responsabilidad                                                      |
| --------------------------- | -------------------------------------------------------------------- |
| routers/usuarios.py         | Registro y perfil.                                                   |
| routers/casos.py            | Catálogo y contenido del caso.                                       |
| routers/cursos.py           | Cursos, inscripciones y consulta del docente.                        |
| routers/sesiones.py         | Apertura, continuación, cierre, resultados y detalle de sesiones.    |
| routers/caso\_en\_sesion.py | Respuestas, decisiones, recomendación, retroalimentación y progreso. |
| services/tutor.py           | Reglas de recomendación.                                             |
| services/puntuacion.py      | Cálculo de puntuación.                                               |

Las rutas anteriores son relativas a backend/app. El contrato detallado se consulta en ENDPOINTS.md y se contrasta con OpenAPI de la versión desplegada; una ruta documentada no constituye evidencia de aprobación de pruebas.

## Reglas de implementación

* El uid y el correo se obtienen del token verificado.
* El servidor decide el rol y verifica la propiedad de las sesiones y la pertenencia a cursos.
* Los endpoints del docente solo permiten consultar sesiones de su propio curso.
* Las respuestas correctas y la retroalimentación se revelan únicamente en las fases autorizadas por el contrato.
* Las respuestas y decisiones de examen son de escritura única; no se permite reescribirlas para cambiar el resultado.
* Solo puede existir una sesión en curso por estudiante y no se cierra una sesión incompleta.
* La nota del caso es (preguntas acertadas + 0,5 por decisión inicial correcta + 0,5 por decisión final correcta) × 1,25. La nota de sesión es el promedio de los casos.
* Nunca incluir claves privadas, tokens reales o archivos .env con secretos en commits, capturas o reportes.

## Trabajo del equipo

Crear una rama de trabajo desde develop, describir el cambio y sus comprobaciones en un PR hacia develop y revisar compatibilidad con React y Unity cuando cambie un contrato. Las referencias antiguas a endpoints 501 y a PR pendientes de la primera versión se retiraron de esta guía porque no representan el estado actual documentado.
