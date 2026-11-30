# Registro de defectos – MammoSim

Defectos encontrados durante las pruebas. Severidad: crítica, alta, media, baja o informativa. Responsable: quien debe corregirlo.

## Defectos abiertos o aceptados

| ID | Descripción | Caso de prueba | Severidad | Prioridad | Responsable | Estado |
|---|---|---|---|---|---|---|
| DEF-01 | `CaseDtoAdapter.Adaptar` (Unity, `Models.cs`) lanza `ArgumentNullException` si el caso llega con `preguntas` u `opciones` nulas. `GameManager` ya valida y captura el error, y los casos del backend siempre traen ambas. | CP041 | Baja | Baja | Luigi Cubillos | **Aceptado**: Unity ya no se modificará (28-11-2026) |
| DEF-02 | En develop, 7 casos del JSON de `unity/MammoSim` tienen el campo `dificultad` vacío. | CP039 (xfail) | Media | Media | Equipo Unity (Luigi Cubillos) | **Corregido en la rama `simulacion`** (el JSON trae facil, medio, dificil); se cierra al integrarla a develop |
| DEF-03 | La API no envía la cabecera `X-Content-Type-Options: nosniff` (hallazgo de ZAP y de pytest). Se corrige con un middleware. | CP064, CP065 | Baja | Baja | Marlin Pérez | Abierto |
| DEF-04 | `/docs` y `/openapi.json` son públicos; conviene desactivarlos en producción. | CP063 | Informativa | Baja | Marlin Pérez | Abierto (a decidir) |
| DEF-05 | La API no limita las solicitudes por usuario (rate limiting). | Sin prueba (no existe la función) | Informativa | Baja | Marlin Pérez | Abierto (a decidir) |

## Defectos cerrados

| ID | Descripción | Caso de prueba | Severidad | Responsable | Cierre |
|---|---|---|---|---|---|
| DEF-06 | `POST /cursos` guardaba el curso con el nombre vacío (201 en lugar de 422). | CP031 | Media | Marlin Pérez | Corregido en el PR #12; verificado en el Ciclo 2 (21-11-2026) |
| DEF-07 | La puntuación devolvía 130,0 y -6,25 en lugar de lanzar `ValueError`. | CP036 | Media | Marlin Pérez | Corregido en el PR #12; verificado en el Ciclo 2 (21-11-2026) |
| DEF-08 | En la versión anterior de Unity, `GameManager` quedaba bloqueado tras un envío en fase incorrecta. | CP049 | Media | Equipo Unity | Corregido en `SimulacionUnity`; la prueba de regresión pasa |
