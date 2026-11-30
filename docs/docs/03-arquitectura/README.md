# Arquitectura y diseño

MammoSim combina una aplicación React con un simulador Unity WebGL y una API FastAPI. El backend es el único componente que consulta y modifica Firestore. Firebase Authentication autentica las cuentas y FastAPI verifica sus tokens y permisos.

## Componentes

| Componente              | Responsabilidad                                                                                                                                           |
| ----------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------- |
| React y TypeScript      | Registro e inicio de sesión, selección de modalidad, catálogo, cursos, historial y ajustes. Integra el build WebGL y entrega el token y el curso a Unity. |
| Unity WebGL             | Presenta los modelos y las preguntas, recoge las decisiones y realiza las peticiones de simulación a FastAPI mediante ApiClient.                          |
| FastAPI                 | Valida tokens, roles, pertenencia al curso y propiedad de las sesiones; registra respuestas y decisiones y calcula resultados.                            |
| Tutor del backend       | Selecciona recomendaciones preconfiguradas según la decisión inicial. Esta implementación usa reglas; no se documenta como un modelo entrenado.           |
| Firebase Authentication | Gestiona las cuentas y emite los tokens de autenticación.                                                                                                 |
| Firestore               | Conserva perfiles, cursos, inscripciones, sesiones, respuestas, decisiones y resultados.                                                                  |

## Comunicación y despliegue

```mermaid
flowchart LR
  R[React en Firebase Hosting] -->|Token y contexto del curso| U[Unity WebGL en el navegador]
  R -->|HTTPS y token| A[FastAPI en Render]
  U -->|HTTPS y token| A
  R --> F[Firebase Authentication]
  A -->|Verificación del token| F
  A --> T[Tutor basado en reglas]
  A --> D[Firestore]
```

Los archivos WebGL y los modelos GLB se sirven desde Hosting. No se envían credenciales de Firebase Admin al navegador. El rol seleccionado en el login es una validación de interfaz; la autorización efectiva corresponde a FastAPI.

## Flujo de una simulación

1. El usuario inicia sesión; el servidor determina su rol.
2. El estudiante selecciona práctica individual o se inscribe mediante el código de un curso.
3. React entrega el token, el contexto del curso y el caso al puente de Unity.
4. Unity consulta o crea la sesión y obtiene el caso mediante FastAPI.
5. El estudiante responde las preguntas técnicas y registra su decisión inicial.
6. El backend devuelve la recomendación del tutor; el estudiante registra la decisión final.
7. El backend evalúa y permite cerrar la sesión cuando cumple las condiciones del contrato.
8. El estudiante consulta su historial; el docente consulta las sesiones asociadas a su propio curso.

## Documentación técnica

* [Backend y contrato de API](backend/).
* [Ejecución y despliegue](../05-operacion.md).
* [Resultados y limitaciones de pruebas](../04-pruebas/resultados-pruebas.md).

La arquitectura describe el diseño implementado; no sustituye las evidencias de una prueba de integración del build publicado.
