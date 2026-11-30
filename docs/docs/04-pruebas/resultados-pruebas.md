# Resultados de pruebas

Resultados reales de las ejecuciones realizadas por Esteban Negret (Tester) entre el 19 y el 28 de noviembre de 2026. El detalle de cada caso está en [casos-prueba.md](casos-prueba.md); los defectos, en [registro-defectos.md](registro-defectos.md); y los archivos originales, en [evidencias/](https://github.com/MammoSim/MammoSim/tree/main/docs/04-pruebas/evidencias/README.md).

## 1. Resumen

| Tipo de prueba               | Herramienta                 | Pruebas            | Pasan                     | Fallan / xfail | Ignoradas | Fecha      |
| ---------------------------- | --------------------------- | ------------------ | ------------------------- | -------------- | --------- | ---------- |
| Unitarias y de API – backend | pytest (FakeDb)             | 328                | 327                       | 1 xfail        | 0         | 26-11-2026 |
| Unitarias – simulador Unity  | NUnit (EditMode y PlayMode) | 65                 | 61                        | 2 fallan       | 2         | 27-11-2026 |
| Seguridad (pytest)           | pytest                      | 145                | 144                       | 1 xfail        | 0         | 27-11-2026 |
| Seguridad (escaneo activo)   | OWASP ZAP 2.17.0            | 4.342 solicitudes  | 0 alertas altas, 0 medias | 1 baja         | –         | 27-11-2026 |
| Rendimiento (10 usuarios)    | Locust 2.47                 | 400 solicitudes    | 0 fallos                  | –              | –         | 26-11-2026 |
| Carga (50 usuarios)          | Locust 2.47                 | 2.885 solicitudes  | 0 fallos                  | –              | –         | 26-11-2026 |
| Estrés (400 usuarios)        | Locust 2.47                 | 22.198 solicitudes | 0 fallos                  | –              | –         | 26-11-2026 |

**Pruebas unitarias en total: 393** (328 de backend y 65 de Unity), agrupadas en 58 casos de prueba (CP001 a CP058). Con las de seguridad, el backend completo da **459 pasan y 2 xfailed** en la rama `test`.

**Cobertura del backend:** 98 % (medida el 19-11-2026 y confirmada el 28-11-2026 con `pytest --cov`: 625 líneas, 15 sin cubrir; captura en [evidencias/cobertura\_backend\_98.png](https://github.com/MammoSim/MammoSim/tree/main/docs/04-pruebas/evidencias/cobertura_backend_98.png)).

## 2. Pruebas unitarias del backend

* Ciclo 1 (19-11-2026) y Ciclo 2 (26-11-2026, rama develop, commit d665148).
* En el Ciclo 1 fallaron dos pruebas por defectos reales (CP031 y CP036); Marlin Pérez los corrigió (PR #12) y en el Ciclo 2 pasan.
* El único xfail es la prueba de dificultad de los casos de Unity (CP039): el JSON de `unity/MammoSim` en develop trae 7 casos con la dificultad vacía.
* Casos: CP001, CP002, CP003, CP004, CP005, CP006, CP007, CP008, CP009, CP010, CP011, CP012, CP013, CP014, CP015, CP016, CP017, CP018, CP019, CP020, CP021, CP022, CP023, CP024, CP025, CP026, CP027, CP028, CP029, CP030, CP031, CP032, CP033, CP034, CP035, CP036, CP037, CP038, CP039, CP053, CP054, CP055, CP056, CP057, CP058.

## 3. Pruebas unitarias de Unity

* Proyecto `SimulacionUnity` (rama `simulacion`, commit 8709612), Unity 6000.6.2f1, NUnit.
* 65 pruebas: 61 pasan, 2 fallan, 2 ignoradas.
* Fallan 2 pruebas de `CaseDtoAdapterTests` (CP041): el adaptador lanza `ArgumentNullException` si el caso llega con `preguntas` u `opciones` nulas. Gravedad baja; aceptado por el equipo.
* Ignoradas 2 pruebas (CP047 y CP051): pendientes de integración con el backend real (el mock no implementa la regla del tutor ni `GET .../progreso`).
* Capturas del Test Runner: [EditMode](https://github.com/MammoSim/MammoSim/tree/main/docs/04-pruebas/evidencias/unity_testrunner_editmode.png) (35 pruebas: 32 pasan, 2 fallan, 1 ignorada) y [PlayMode](https://github.com/MammoSim/MammoSim/tree/main/docs/04-pruebas/evidencias/unity_testrunner_playmode.png).
* Casos: CP040, CP041, CP042, CP043, CP044, CP045, CP046, CP047, CP048, CP049, CP050, CP051, CP052.

## 4. Seguridad

Pruebas con pytest (145, en `tests/seguridad`): rutas sin token, token inválido, identificadores maliciosos, cuerpos extraños, métodos no permitidos, 404, CORS, perfil y cabecera `nosniff`. Escaneo activo con OWASP ZAP sobre la definición OpenAPI (24 endpoints).

Hallazgos: 1 de riesgo bajo (falta `X-Content-Type-Options: nosniff`), 1 informativo (`/docs` y `/openapi.json` públicos) y sin límite de solicitudes por usuario. Detalle en [evidencias/resultados\_seguridad.md](https://github.com/MammoSim/MammoSim/tree/main/docs/04-pruebas/evidencias/resultados_seguridad.md) y el reporte [evidencias/reporte\_zap\_2026-11-27.html](https://github.com/MammoSim/MammoSim/tree/main/docs/04-pruebas/evidencias/reporte_zap_2026-11-27.html).

Capturas: escaneo activo terminado al 100 % con 4.342 peticiones ([evidencias/zap\_escaneo\_activo\_completado.png](https://github.com/MammoSim/MammoSim/tree/main/docs/04-pruebas/evidencias/zap_escaneo_activo_completado.png)) y árbol de sitios con la alerta de riesgo bajo por la cabecera ausente ([evidencias/zap\_arbol\_sitios\_alerta\_nosniff.png](https://github.com/MammoSim/MammoSim/tree/main/docs/04-pruebas/evidencias/zap_arbol_sitios_alerta_nosniff.png)).

Casos: CP059, CP060, CP061, CP062, CP063, CP064, CP065.

## 5. Rendimiento, carga y estrés

API local con base de datos simulada (FakeDb), solo operaciones de lectura; usuario virtual con espera de 0,5 a 1,5 s.

| Prueba                                                       | Usuarios | Duración     | Solicitudes | Fallos | Media (ms) | p95 (ms) | p99 (ms) | Máx. (ms) | Solicitudes/s |
| ------------------------------------------------------------ | -------- | ------------ | ----------- | ------ | ---------- | -------- | -------- | --------- | ------------- |
| Rendimiento                                                  | 10       | 40 s         | 400         | 0      | 3,8        | 6        | 13       | 23        | 10            |
| Carga                                                        | 50       | 60 s         | 2.885       | 0      | 3,6        | 6        | 17       | 27        | 49            |
| Estrés                                                       | 400      | 60 s         | 22.198      | 0      | 10,6       | 28       | 100      | 190       | 376           |
| Rendimiento, segunda corrida (equipo del tester, 28-11-2026) | 10       | unos 9 min   | 5.482       | 0      | 13,8       | 25       | 46       | 1.181     | 9,8           |
| Rendimiento, tercera corrida (equipo del tester, 29-11-2026) | 10       | unos 2,5 min | 1.368       | 0      | 16,9       | 26       | 41       | 120       | 9,5           |

No se alcanzó el punto de quiebre. Limitaciones: la medición es local con datos simulados; no mide Firestore ni el servidor desplegado, ni el flujo de escritura. CSV en [evidencias/](https://github.com/MammoSim/MammoSim/tree/main/docs/04-pruebas/evidencias/README.md). Capturas: segunda corrida ([evidencias/locust\_rendimiento\_10\_usuarios.png](https://github.com/MammoSim/MammoSim/tree/main/docs/04-pruebas/evidencias/locust_rendimiento_10_usuarios.png)); tercera corrida, tabla de estadísticas ([evidencias/locust\_29-11\_tabla\_estadisticas.png](https://github.com/MammoSim/MammoSim/tree/main/docs/04-pruebas/evidencias/locust_29-11_tabla_estadisticas.png)) y percentiles ([evidencias/locust\_29-11\_percentiles.png](https://github.com/MammoSim/MammoSim/tree/main/docs/04-pruebas/evidencias/locust_29-11_percentiles.png)); y el servidor respondiendo 200 OK a las peticiones ([evidencias/servidor\_uvicorn\_respuestas\_200.png](https://github.com/MammoSim/MammoSim/tree/main/docs/04-pruebas/evidencias/servidor_uvicorn_respuestas_200.png)). Casos: CP066, CP067, CP068.

## 6. Pruebas pendientes (planificadas)

Pruebas de sistema, aceptación, compatibilidad y usabilidad con participantes sobre el sistema desplegado (https://mammosim.web.app), registradas con una encuesta de experiencia en Microsoft Forms. Semana del 30-11 al 04-12-2026, fecha por definir. Sus resultados se incorporarán en la versión 1.1 del plan.
