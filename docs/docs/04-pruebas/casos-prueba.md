# Casos de prueba

Cada caso de prueba (CP) agrupa varias pruebas automáticas. Los requisitos son los de la matriz de trazabilidad v3.0 (ISO/IEC/IEEE 29148, base del SRS v1.0); «N/A» indica una funcionalidad que no tiene requisito en esa matriz.

Total: **68 casos de prueba** (58 de pruebas unitarias con 393 pruebas, más seguridad, rendimiento, carga y estrés). Resultados en [resultados-pruebas.md](resultados-pruebas.md).

## Índice

| Caso                           | Tipo                                  | Requisito                       | Título                                                                                    |
| ------------------------------ | ------------------------------------- | ------------------------------- | ----------------------------------------------------------------------------------------- |
| [CP001](casos-prueba.md#cp001) | Unitarias y de API (backend, pytest)  | RF-004.1 / RF-005.2             | Agente tutor: regla de la IA y evaluación de la decisión final (6 pruebas)                |
| [CP002](casos-prueba.md#cp002) | Unitarias y de API (backend, pytest)  | RF-005.1                        | Puntuación del caso y de la sesión (6 pruebas)                                            |
| [CP003](casos-prueba.md#cp003) | Unitarias y de API (backend, pytest)  | RF-001.1                        | Registro de usuarios (POST /auth/registro) (15 pruebas)                                   |
| [CP004](casos-prueba.md#cp004) | Unitarias y de API (backend, pytest)  | RF-002.1 / RF-004.2             | Catálogo de casos y seguridad (GET /casos) (15 pruebas)                                   |
| [CP005](casos-prueba.md#cp005) | Unitarias y de API (backend, pytest)  | RF-001.1                        | Perfil del usuario (GET /usuarios/me) (4 pruebas)                                         |
| [CP006](casos-prueba.md#cp006) | Unitarias y de API (backend, pytest)  | N/A                             | Cursos del docente (POST /cursos y GET /cursos/mio) (9 pruebas)                           |
| [CP007](casos-prueba.md#cp007) | Unitarias y de API (backend, pytest)  | N/A                             | Abrir una sesión de práctica (POST /sesiones) (8 pruebas)                                 |
| [CP008](casos-prueba.md#cp008) | Unitarias y de API (backend, pytest)  | RF-006.2                        | Mis sesiones (GET /sesiones/mias) (3 pruebas)                                             |
| [CP009](casos-prueba.md#cp009) | Unitarias y de API (backend, pytest)  | N/A                             | Sesión activa (GET /sesiones/activa) (5 pruebas)                                          |
| [CP010](casos-prueba.md#cp010) | Unitarias y de API (backend, pytest)  | RNF-007.1                       | API general, roles y validación (5 pruebas)                                               |
| [CP011](casos-prueba.md#cp011) | Unitarias y de API (backend, pytest)  | RF-005.1                        | Responder preguntas técnicas (4 pruebas)                                                  |
| [CP012](casos-prueba.md#cp012) | Unitarias y de API (backend, pytest)  | N/A                             | Acceso a las rutas del caso dentro de la sesión (5 pruebas)                               |
| [CP013](casos-prueba.md#cp013) | Unitarias y de API (backend, pytest)  | RF-003.1 / RNF-002.1            | Decisión inicial (5 pruebas)                                                              |
| [CP014](casos-prueba.md#cp014) | Unitarias y de API (backend, pytest)  | RF-004.1 / RF-004.2             | Recomendación del agente tutor (IA) (4 pruebas)                                           |
| [CP015](casos-prueba.md#cp015) | Unitarias y de API (backend, pytest)  | RF-004.3 / RF-005.2 / RNF-002.1 | Decisión final (confirmar o modificar) (5 pruebas)                                        |
| [CP016](casos-prueba.md#cp016) | Unitarias y de API (backend, pytest)  | RF-005.1 / RF-005.2 / RF-004.2  | Retroalimentación y nota del caso (5 pruebas)                                             |
| [CP017](casos-prueba.md#cp017) | Unitarias y de API (backend, pytest)  | RF-006.1 / RF-005.2 / RNF-002.1 | Cerrar la sesión y calcular el resultado (7 pruebas)                                      |
| [CP018](casos-prueba.md#cp018) | Unitarias y de API (backend, pytest)  | RF-007.1                        | Consultar el resultado de la sesión (2 pruebas)                                           |
| [CP019](casos-prueba.md#cp019) | Unitarias y de API (backend, pytest)  | N/A                             | Acceso al cierre, al resultado y regla de una sesión en curso (7 pruebas)                 |
| [CP020](casos-prueba.md#cp020) | Unitarias y de API (backend, pytest)  | N/A                             | Unirse a un curso con código (5 pruebas)                                                  |
| [CP021](casos-prueba.md#cp021) | Unitarias y de API (backend, pytest)  | N/A                             | Salirse de un curso y volver a unirse (5 pruebas)                                         |
| [CP022](casos-prueba.md#cp022) | Unitarias y de API (backend, pytest)  | N/A                             | Mis cursos y sesiones de un curso (4 pruebas)                                             |
| [CP023](casos-prueba.md#cp023) | Unitarias y de API (backend, pytest)  | RF-002.2                        | Ver un caso dentro de la sesión en curso (2 pruebas)                                      |
| [CP024](casos-prueba.md#cp024) | Unitarias y de API (backend, pytest)  | RF-001.1                        | Ver un caso sin haberse registrado (1 prueba)                                             |
| [CP025](casos-prueba.md#cp025) | Unitarias y de API (backend, pytest)  | N/A                             | Acceso a los casos (6 pruebas)                                                            |
| [CP026](casos-prueba.md#cp026) | Unitarias y de API (backend, pytest)  | RF-006.2                        | Vista del docente: listar las sesiones del curso (3 pruebas)                              |
| [CP027](casos-prueba.md#cp027) | Unitarias y de API (backend, pytest)  | RF-006.2                        | Vista del docente: detalle de una sesión (3 pruebas)                                      |
| [CP028](casos-prueba.md#cp028) | Unitarias y de API (backend, pytest)  | N/A                             | Acceso a la vista del docente (8 pruebas)                                                 |
| [CP029](casos-prueba.md#cp029) | Unitarias y de API (backend, pytest)  | RF-001.1                        | Registro: valores límite (8 pruebas)                                                      |
| [CP030](casos-prueba.md#cp030) | Unitarias y de API (backend, pytest)  | N/A                             | Cursos: código y nombre (6 pruebas)                                                       |
| [CP031](casos-prueba.md#cp031) | Unitarias y de API (backend, pytest)  | N/A                             | Cursos: nombre de solo espacios (defecto corregido) (1 prueba)                            |
| [CP032](casos-prueba.md#cp032) | Unitarias y de API (backend, pytest)  | N/A                             | Autenticación: token, rol y perfil (6 pruebas)                                            |
| [CP033](casos-prueba.md#cp033) | Unitarias y de API (backend, pytest)  | N/A                             | Configuración: orígenes CORS (3 pruebas)                                                  |
| [CP034](casos-prueba.md#cp034) | Unitarias y de API (backend, pytest)  | RF-002.1 / RF-004.1 / RNF-001.1 | Datos de los 7 casos clínicos (casos\_clinicos.json) (31 pruebas)                         |
| [CP035](casos-prueba.md#cp035) | Unitarias y de API (backend, pytest)  | RF-005.1                        | Puntuación: valores límite (40 pruebas)                                                   |
| [CP036](casos-prueba.md#cp036) | Unitarias y de API (backend, pytest)  | RF-005.1                        | Puntuación: rango validado (defectos corregidos) (2 pruebas)                              |
| [CP037](casos-prueba.md#cp037) | Unitarias y de API (backend, pytest)  | RF-004.1 / RF-004.2 / RF-005.2  | Agente tutor: combinaciones de decisiones (12 pruebas)                                    |
| [CP038](casos-prueba.md#cp038) | Unitarias y de API (backend, pytest)  | RF-002.2 / RF-004.1             | Consistencia Unity y backend (16 pruebas)                                                 |
| [CP039](casos-prueba.md#cp039) | Unitarias y de API (backend, pytest)  | RF-002.2 / RF-004.1             | Consistencia Unity y backend: dificultad (defecto) (1 prueba)                             |
| [CP040](casos-prueba.md#cp040) | Unitarias del simulador Unity (NUnit) | RF-002.2                        | Adaptador de casos (CaseDtoAdapter): transformación del caso (7 pruebas)                  |
| [CP041](casos-prueba.md#cp041) | Unitarias del simulador Unity (NUnit) | RF-002.2                        | Adaptador de casos (CaseDtoAdapter): datos nulos (defecto) (2 pruebas)                    |
| [CP042](casos-prueba.md#cp042) | Unitarias del simulador Unity (NUnit) | N/A                             | MockApi: sesión (5 pruebas)                                                               |
| [CP043](casos-prueba.md#cp043) | Unitarias del simulador Unity (NUnit) | RF-002.2                        | MockApi: caso, rutas y errores (4 pruebas)                                                |
| [CP044](casos-prueba.md#cp044) | Unitarias del simulador Unity (NUnit) | RF-002.2 / RF-005.1             | MockApi: preguntas técnicas y contenido enviado a la interfaz (6 pruebas)                 |
| [CP045](casos-prueba.md#cp045) | Unitarias del simulador Unity (NUnit) | RF-003.1 / RF-004.2 / RF-005.2  | MockApi: decisiones y recomendación de la IA (6 pruebas)                                  |
| [CP046](casos-prueba.md#cp046) | Unitarias del simulador Unity (NUnit) | RF-005.1 / RF-006.1             | MockApi: retroalimentación y cierre de sesión (4 pruebas)                                 |
| [CP047](casos-prueba.md#cp047) | Unitarias del simulador Unity (NUnit) | RF-004.1                        | MockApi: regla del tutor del backend (1 prueba)                                           |
| [CP048](casos-prueba.md#cp048) | Unitarias del simulador Unity (NUnit) | RNF-007.1                       | Cliente de la API (ApiClient) (7 pruebas)                                                 |
| [CP049](casos-prueba.md#cp049) | Unitarias del simulador Unity (NUnit) | RF-003.1 / RF-004.2 / RF-004.3  | GameManager: flujo de fases y envíos (7 pruebas)                                          |
| [CP050](casos-prueba.md#cp050) | Unitarias del simulador Unity (NUnit) | RF-003.1 / RF-006.1             | GameManager: errores y cierre de la simulación (4 pruebas)                                |
| [CP051](casos-prueba.md#cp051) | Unitarias del simulador Unity (NUnit) | N/A                             | GameManager: recuperar una sesión activa (1 prueba)                                       |
| [CP052](casos-prueba.md#cp052) | Unitarias del simulador Unity (NUnit) | RF-006.1 / RF-006.2             | Historial de análisis (HistorialManager) (11 pruebas)                                     |
| [CP053](casos-prueba.md#cp053) | Unitarias y de API (backend, pytest)  | N/A                             | Progreso de la sesión (GET /sesiones/{id\_sesion}/casos/{id\_caso}/progreso) (15 pruebas) |
| [CP054](casos-prueba.md#cp054) | Unitarias y de API (backend, pytest)  | RF-002.2                        | Formato del caso para Unity (caso\_para\_resolver con 8 preguntas) (9 pruebas)            |
| [CP055](casos-prueba.md#cp055) | Unitarias y de API (backend, pytest)  | N/A                             | Progreso de la sesión: pruebas de Marlin (backend/tests) (10 pruebas)                     |
| [CP056](casos-prueba.md#cp056) | Unitarias y de API (backend, pytest)  | N/A                             | Autenticación: no registra el texto del error (1 prueba)                                  |
| [CP057](casos-prueba.md#cp057) | Unitarias y de API (backend, pytest)  | RF-007.1                        | Detalle de una sesión completada (GET /sesiones/{id\_sesion}/detalle) (8 pruebas)         |
| [CP058](casos-prueba.md#cp058) | Unitarias y de API (backend, pytest)  | RF-006.2                        | Vista del docente: repaso completo de la sesión (2 pruebas)                               |
| [CP059](casos-prueba.md#cp059) | Seguridad (pytest)                    | N/A                             | Seguridad: rutas protegidas sin token (pytest) (24 pruebas)                               |
| [CP060](casos-prueba.md#cp060) | Seguridad (pytest)                    | N/A                             | Seguridad: token inválido o manipulado (pytest) (23 pruebas)                              |
| [CP061](casos-prueba.md#cp061) | Seguridad (pytest)                    | N/A                             | Seguridad: identificadores maliciosos en la URL (pytest) (35 pruebas)                     |
| [CP062](casos-prueba.md#cp062) | Seguridad (pytest)                    | N/A                             | Seguridad: cuerpos de solicitud extraños (pytest) (52 pruebas)                            |
| [CP063](casos-prueba.md#cp063) | Seguridad (pytest)                    | N/A                             | Seguridad: métodos, errores, CORS, perfil y documentación (pytest) (10 pruebas)           |
| [CP064](casos-prueba.md#cp064) | Seguridad (pytest)                    | N/A                             | Seguridad: encabezado X-Content-Type-Options (pytest) (1 prueba)                          |
| [CP065](casos-prueba.md#cp065) | Seguridad (OWASP ZAP)                 | N/A                             | Seguridad: escaneo activo con OWASP ZAP (1 prueba)                                        |
| [CP066](casos-prueba.md#cp066) | Rendimiento, carga y estrés (Locust)  | RNF-006.1                       | Rendimiento: 10 usuarios simultáneos (Locust) (1 prueba)                                  |
| [CP067](casos-prueba.md#cp067) | Rendimiento, carga y estrés (Locust)  | RNF-006.1                       | Carga: 50 usuarios simultáneos (Locust) (1 prueba)                                        |
| [CP068](casos-prueba.md#cp068) | Rendimiento, carga y estrés (Locust)  | RNF-006.1                       | Estrés: 400 usuarios simultáneos (Locust) (1 prueba)                                      |

## CP001

**Agente tutor: regla de la IA y evaluación de la decisión final (6 pruebas)**

* **Tipo:** Unitarias y de API (backend, pytest)
* **Requisito:** RF-004.1 / RF-005.2
* **Descripción del requisito:** \[RF-004.1] El sistema deberá almacenar en el catálogo de casos clínicos los parámetros de las respuestas del agente tutor, incluyendo respuesta correctas e incorrectas preconfiguradas para la simulación \[RF-005.2] El sistema deberá registrar y comparar la congruencia entre la decisión final del usuario y la recomendación del agente tutor
* **Datos de entrada:** Los 7 casos clínicos. En cada uno se simula que el estudiante acierta o falla en su decisión inicial y que en la decisión final sigue o no la recomendación de la IA.
* **Resultado esperado:** • Si el estudiante acertó en su decisión inicial, la IA le recomienda a propósito la opción incorrecta del caso. • Si el estudiante falló, la IA le recomienda la opción correcta. • Al evaluar la decisión final, el sistema indica bien si el estudiante acertó, si siguió a la IA y si la IA tenía razón, en las 4 combinaciones posibles.
* **Ambiente:** Python 3.11.9, pytest 9.2.0, Windows. Repo MammoSim/MammoSim, rama test (carpeta backend/tests). Base de datos simulada (FakeDb); no requiere Firebase ni internet.
* **Resultado obtenido:** PASSED (pytest): 6 de 6
* **Estado:** Aprobada
* **Fecha de ejecución:** 26-11-2026
* **Observaciones:** Detalle: D001–D006 de la hoja «Detalle».

<details>

<summary>Pruebas incluidas</summary>

Agente tutor: regla de la IA y evaluación de la decisión final (6 pruebas): • Si acerto la ia defiende la opcion incorrecta fija • Si fallo la ia recomienda la correcta • Acierta y mantiene su decision • Acierta y se deja llevar por la ia incorrecta • Falla y la ia lo corrige • Falla y no hace caso a la ia

Comando: python -m pytest backend/tests -v (archivos: test\_tutor.py)

</details>

## CP002

**Puntuación del caso y de la sesión (6 pruebas)**

* **Tipo:** Unitarias y de API (backend, pytest)
* **Requisito:** RF-005.1
* **Descripción del requisito:** \[RF-005.1] El sistema deberá comparar la decisión de detección e interpretación registrada con la respuesta clínica correcta predefinida para el caso clínico
* **Datos de entrada:** Se calcula la nota de: un caso perfecto (7 preguntas bien y las dos decisiones buenas), un caso en blanco, un caso con una sola decisión buena y una sesión de 3 casos. También se envían datos imposibles (8 preguntas o 0 casos).
* **Resultado esperado:** • Un caso perfecto (7 preguntas bien y las dos decisiones buenas) da nota 10; un caso en blanco da 0. • Con una sola decisión buena la nota es 9,38 y sin ninguna es 8,75 (con las 7 preguntas bien). • La nota de la sesión es el promedio de las notas de sus casos (ejemplo de la guía: 8,33). • Si se envían datos imposibles (8 preguntas en vez de 7, o 0 casos), el sistema da error en lugar de calcular.
* **Ambiente:** Python 3.11.9, pytest 9.2.0, Windows. Repo MammoSim/MammoSim, rama test (carpeta backend/tests). Base de datos simulada (FakeDb); no requiere Firebase ni internet.
* **Resultado obtenido:** PASSED (pytest): 6 de 6
* **Estado:** Aprobada
* **Fecha de ejecución:** 26-11-2026
* **Observaciones:** Detalle: D007–D012 de la hoja «Detalle».

<details>

<summary>Pruebas incluidas</summary>

Puntuación del caso y de la sesión (6 pruebas): • Caso perfecto es 10 • Caso en blanco es 0 • La decision vale la mitad inicial y la mitad final • Ejemplo de la guia • La sesion es el promedio de las notas de los casos • Entradas invalidas

Comando: python -m pytest backend/tests -v (archivos: test\_puntuacion.py)

</details>

## CP003

**Registro de usuarios (POST /auth/registro) (15 pruebas)**

* **Tipo:** Unitarias y de API (backend, pytest)
* **Requisito:** RF-001.1
* **Descripción del requisito:** \[RF-001.1] El sistema deberá proporcionar un mecanismo de registro que capture y valide los datos obligatorios del usuario antes de permitir su acceso al simulador
* **Datos de entrada:** Se intenta registrar: un usuario correcto; uno que no acepta los términos; uno que ya existe; docentes con correo autorizado, inactivo o institucional sin autorización; alguien que escribe «docente» como rol; una sesión iniciada sin correo; y datos incompletos o fuera de rango (nombre o carrera vacíos o con espacios, semestre 0 o 15, estudiante o docente sin semestre).
* **Resultado esperado:** • Registro correcto: se crea un usuario con rol estudiante, con el correo en minúsculas, el nombre sin espacios de más y las fechas de registro y de aceptación de términos. • Datos inválidos (falta un campo obligatorio, no aceptó términos, semestre fuera de rango, etc.): el sistema rechaza la solicitud (422: datos inválidos) y no guarda nada. • Usuario ya registrado: el sistema avisa del conflicto (409: conflicto con el estado actual) y no modifica el registro anterior. • Docente: solo se registra como docente si su correo está en la lista de autorizados y activo. • Si el correo es institucional pero no está autorizado como docente, el sistema deja un aviso. • Nadie puede ponerse el rol de docente escribiéndolo en los datos del registro: el rol lo decide el sistema.
* **Ambiente:** Python 3.11.9, pytest 9.2.0, Windows. Repo MammoSim/MammoSim, rama test (carpeta backend/tests). Base de datos simulada (FakeDb); no requiere Firebase ni internet.
* **Resultado obtenido:** PASSED (pytest): 15 de 15
* **Estado:** Aprobada
* **Fecha de ejecución:** 26-11-2026
* **Observaciones:** Detalle: D013–D027 de la hoja «Detalle».

<details>

<summary>Pruebas incluidas</summary>

Registro de usuarios (POST /auth/registro) (15 pruebas): • Registra un estudiante • Sin aceptar terminos da 422 y no guarda • Si ya existe da 409 y no lo pisa • Correo de docente autorizado queda docente • Docente inactivo queda estudiante • Correo institucional no autorizado da aviso • No se puede pedir rol docente en el cuerpo • Token sin correo da 422 • Datos invalidos dan 422 y no guardan (×5) • Estudiante sin semestre da 422 y no guarda • Docente puede registrarse sin semestre

Comando: python -m pytest backend/tests -v (archivos: test\_registro.py)

</details>

## CP004

**Catálogo de casos y seguridad (GET /casos) (15 pruebas)**

* **Tipo:** Unitarias y de API (backend, pytest)
* **Requisito:** RF-002.1 / RF-004.2
* **Descripción del requisito:** \[RF-002.1] El sistema deberá mostrar un catálogo de casos clínicos disponibles para la selección por parte del usuario \[RF-004.2] El sistema deberá presentar las recomendaciones generadas por el agente tutor únicamente después de que el usuario haya registrado su decisión inicial
* **Datos de entrada:** Se pide la lista de casos sin haber iniciado sesión, con un usuario no registrado y como docente. También se revisan los 7 casos y se agrega un campo nuevo en la base de datos para ver si se filtra.
* **Resultado esperado:** • Sin iniciar sesión (sin token) el sistema responde 401 (no autorizado, falta iniciar sesión); con un usuario que no se ha registrado, 403 (sin permiso); un docente sí puede ver el catálogo (200: correcto). • Cada caso del catálogo muestra solo los 7 datos permitidos; en ningún nivel aparecen respuestas correctas, explicaciones, hallazgos, retroalimentación ni datos de la IA. • Salen los 7 casos, ordenados y sin repetirse; si en la base se agrega un campo nuevo, no se filtra al estudiante. • Al responder una pregunta, el sistema dice «Correcto» o «Incorrecto» y da la explicación.
* **Ambiente:** Python 3.11.9, pytest 9.2.0, Windows. Repo MammoSim/MammoSim, rama test (carpeta backend/tests). Base de datos simulada (FakeDb); no requiere Firebase ni internet.
* **Resultado obtenido:** PASSED (pytest): 15 de 15
* **Estado:** Aprobada
* **Fecha de ejecución:** 26-11-2026
* **Observaciones:** Detalle: D028–D042 de la hoja «Detalle».

<details>

<summary>Pruebas incluidas</summary>

Catálogo de casos y seguridad (GET /casos) (15 pruebas): • Sin token responde 401 • Listar casos no revela respuestas • Listar casos sin registrar da 403 • Caso para resolver no filtra nada secreto • Caso para resolver conserva lo necesario • Resumen no trae preguntas • Feedback pregunta correcta • Feedback pregunta incorrecta dice cual era • Casos sin token responde 401 • Casos cada item trae solo la lista blanca • Casos no filtra campos privados a ningun nivel • Casos devuelve los 7 ordenados y sin repetir • Casos usuario sin registrar responde 403 • Casos un campo nuevo en firestore no se filtra • Casos lo puede ver un docente

Comando: python -m pytest backend/tests -v (archivos: test\_casos.py, test\_casos\_seguridad.py y test\_api.py)

</details>

## CP005

**Perfil del usuario (GET /usuarios/me) (4 pruebas)**

* **Tipo:** Unitarias y de API (backend, pytest)
* **Requisito:** RF-001.1
* **Descripción del requisito:** \[RF-001.1] El sistema deberá proporcionar un mecanismo de registro que capture y valide los datos obligatorios del usuario antes de permitir su acceso al simulador
* **Datos de entrada:** Se pide el perfil sin haber iniciado sesión, con un usuario registrado y con uno no registrado.
* **Resultado esperado:** • Sin token el sistema responde 401 (no autorizado, falta iniciar sesión). • Con un usuario registrado devuelve únicamente los datos de su perfil: id, nombre, correo, rol, carrera, semestre y aceptación de términos. • Si el usuario no está registrado responde 404 (no encontrado).
* **Ambiente:** Python 3.11.9, pytest 9.2.0, Windows. Repo MammoSim/MammoSim, rama test (carpeta backend/tests). Base de datos simulada (FakeDb); no requiere Firebase ni internet.
* **Resultado obtenido:** PASSED (pytest): 4 de 4
* **Estado:** Aprobada
* **Fecha de ejecución:** 26-11-2026
* **Observaciones:** Detalle: D043–D046 de la hoja «Detalle».

<details>

<summary>Pruebas incluidas</summary>

Perfil del usuario (GET /usuarios/me) (4 pruebas): • Mi perfil • Perfil sin token responde 401 • Perfil devuelve solo los campos del esquema • Perfil de usuario no registrado responde 404

Comando: python -m pytest backend/tests -v (archivos: test\_casos\_seguridad.py y test\_api.py)

</details>

## CP006

**Cursos del docente (POST /cursos y GET /cursos/mio) (9 pruebas)**

* **Tipo:** Unitarias y de API (backend, pytest)
* **Requisito:** N/A
* **Descripción del requisito:** Sin requerimiento en la matriz de trazabilidad v3.0: gestión de cursos por parte del docente (código de curso, un curso por docente); funcionalidad agregada después del SRS
* **Datos de entrada:** Se crea un curso como docente (con espacios en el nombre), como estudiante, un segundo curso y un nombre de 1 letra. Se consulta el curso propio, sin tener curso, el de otro docente y como estudiante. Además se generan 200 códigos de curso.
* **Resultado esperado:** • El docente crea su curso: queda con un código tipo MS-XXXXXX, el nombre sin espacios de más y el docente tomado de su sesión. • Un estudiante no puede crear cursos (403: sin permiso); un docente no puede crear un segundo curso (409: conflicto con el estado actual); un nombre demasiado corto se rechaza (422: datos inválidos). • Al consultar su curso el docente lo ve; si no tiene curso o intenta ver el de otro docente, 404 (no encontrado); un estudiante recibe 403 (sin permiso). • Los códigos generados son únicos y siempre tienen el formato correcto.
* **Ambiente:** Python 3.11.9, pytest 9.2.0, Windows. Repo MammoSim/MammoSim, rama test (carpeta backend/tests). Base de datos simulada (FakeDb); no requiere Firebase ni internet.
* **Resultado obtenido:** PASSED (pytest): 9 de 9
* **Estado:** Aprobada
* **Fecha de ejecución:** 26-11-2026
* **Observaciones:** Detalle: D047–D055 de la hoja «Detalle». Sin requerimiento en la matriz de trazabilidad v3.0.

<details>

<summary>Pruebas incluidas</summary>

Cursos del docente (POST /cursos y GET /cursos/mio) (9 pruebas): • El codigo tiene el formato y es distinto cada vez • El docente crea su curso • Un estudiante no puede crear cursos • Un docente no puede tener dos cursos • El nombre muy corto da 422 • Ver mi curso • Sin curso da 404 • No ve el curso de otro docente • Un estudiante no ve cursos mio

Comando: python -m pytest backend/tests -v (archivos: test\_cursos.py)

</details>

## CP007

**Abrir una sesión de práctica (POST /sesiones) (8 pruebas)**

* **Tipo:** Unitarias y de API (backend, pytest)
* **Requisito:** N/A
* **Descripción del requisito:** Sin requerimiento en la matriz de trazabilidad v3.0: apertura y control de sesiones de práctica (una sesión en curso por estudiante, sesión activa); funcionalidad agregada después del SRS
* **Datos de entrada:** Se abre una sesión de práctica libre; una segunda mientras la primera sigue en curso; otra después de completar la primera; con un caso que no existe, con casos repetidos, con la lista vacía, de un curso sin estar inscrito y como docente.
* **Resultado esperado:** • Un estudiante puede abrir una sesión de práctica libre (201: creado correctamente). • No puede tener dos sesiones en curso a la vez (409: conflicto con el estado actual), pero sí abrir otra cuando la anterior ya está completada. • Si pide un caso que no existe, 404 (no encontrado) y no se guarda nada; si repite casos o no envía ninguno, 422 (datos inválidos). • Para abrir una sesión de un curso debe estar inscrito; si no lo está, responde 403 (sin permiso). Un docente no puede abrir sesiones (403: sin permiso).
* **Ambiente:** Python 3.11.9, pytest 9.2.0, Windows. Repo MammoSim/MammoSim, rama test (carpeta backend/tests). Base de datos simulada (FakeDb); no requiere Firebase ni internet.
* **Resultado obtenido:** PASSED (pytest): 8 de 8
* **Estado:** Aprobada
* **Fecha de ejecución:** 26-11-2026
* **Observaciones:** Detalle: D056–D063 de la hoja «Detalle». Sin requerimiento en la matriz de trazabilidad v3.0.

<details>

<summary>Pruebas incluidas</summary>

Abrir una sesión de práctica (POST /sesiones) (8 pruebas): • Crea una sesion de practica libre • Segunda sesion en curso da 409 • Se puede abrir otra si la anterior esta completada • Caso que no existe da 404 y no guarda • Casos repetidos dan 422 • Sin casos da 422 • Con curso exige inscripcion activa • Un docente no puede abrir sesiones

Comando: python -m pytest backend/tests -v (archivos: test\_sesiones.py)

</details>

## CP008

**Mis sesiones (GET /sesiones/mias) (3 pruebas)**

* **Tipo:** Unitarias y de API (backend, pytest)
* **Requisito:** RF-006.2
* **Descripción del requisito:** \[RF-006.2] El sistema deberá proporcionar una intefraz de consulta que permita al usuario revisar el historial de casos clínicos evaluados, las decisiones tomadas, las recomendaciones emitidas por el agente tutor y la retroalimentación correspondiente
* **Datos de entrada:** Se listan las sesiones propias cuando hay varias, cuando hay sesiones de otros estudiantes y filtrando por curso.
* **Resultado esperado:** • El estudiante ve sus sesiones de la más reciente a la más antigua. • No aparecen sesiones de otros estudiantes. • Si filtra por curso, solo ve las de ese curso.
* **Ambiente:** Python 3.11.9, pytest 9.2.0, Windows. Repo MammoSim/MammoSim, rama test (carpeta backend/tests). Base de datos simulada (FakeDb); no requiere Firebase ni internet.
* **Resultado obtenido:** PASSED (pytest): 3 de 3
* **Estado:** Aprobada
* **Fecha de ejecución:** 26-11-2026
* **Observaciones:** Detalle: D064–D066 de la hoja «Detalle».

<details>

<summary>Pruebas incluidas</summary>

Mis sesiones (GET /sesiones/mias) (3 pruebas): • Mis sesiones de la mas reciente a la mas antigua • Mis sesiones no incluye las de otros • Mis sesiones filtra por curso

Comando: python -m pytest backend/tests -v (archivos: test\_sesiones.py)

</details>

## CP009

**Sesión activa (GET /sesiones/activa) (5 pruebas)**

* **Tipo:** Unitarias y de API (backend, pytest)
* **Requisito:** N/A
* **Descripción del requisito:** Sin requerimiento en la matriz de trazabilidad v3.0: apertura y control de sesiones de práctica (una sesión en curso por estudiante, sesión activa); funcionalidad agregada después del SRS
* **Datos de entrada:** Se pide la sesión activa: sin sesión en curso, con una recién abierta, con avance, con todos los casos terminados y habiendo sesiones completadas o de otros estudiantes.
* **Resultado esperado:** • Sin sesión en curso el sistema responde 404 (no encontrado). • Con una sesión recién abierta empieza en el primer caso y va informando en qué caso y en qué paso está el estudiante. • Cuando ya terminó todos los casos, el sistema lo indica. • Ignora las sesiones completadas y las de otros estudiantes.
* **Ambiente:** Python 3.11.9, pytest 9.2.0, Windows. Repo MammoSim/MammoSim, rama test (carpeta backend/tests). Base de datos simulada (FakeDb); no requiere Firebase ni internet.
* **Resultado obtenido:** PASSED (pytest): 5 de 5
* **Estado:** Aprobada
* **Fecha de ejecución:** 26-11-2026
* **Observaciones:** Detalle: D067–D071 de la hoja «Detalle». Sin requerimiento en la matriz de trazabilidad v3.0.

<details>

<summary>Pruebas incluidas</summary>

Sesión activa (GET /sesiones/activa) (5 pruebas): • Sin sesion en curso da 404 • Sesion activa empieza en el primer caso • Sesion activa sabe donde va • Sesion activa con todos los casos terminados • Sesion activa ignora las completadas y las ajenas

Comando: python -m pytest backend/tests -v (archivos: test\_sesiones.py)

</details>

## CP010

**API general, roles y validación (5 pruebas)**

* **Tipo:** Unitarias y de API (backend, pytest)
* **Requisito:** RNF-007.1
* **Descripción del requisito:** \[RNF-007.1] El sistema y el agente tutor deberán comunicarse mediante una API, de forma que al realizar una actualización en el agente no se verá afectada la interfaz web
* **Datos de entrada:** Se revisa la lista de rutas de la API, la ruta /salud, un estudiante entrando a una ruta de docente, un docente entrando a una de estudiante y un envío con datos mal formados.
* **Resultado esperado:** • La API tiene exactamente los 23 endpoints esperados (incluidos los nuevos de progreso y de detalle de la sesión). • La ruta /salud responde bien (200: correcto). • Un estudiante no puede usar rutas de docente ni un docente rutas de estudiante (403: sin permiso). • Si el cuerpo de la solicitud viene mal formado, el sistema responde 422 (datos inválidos).
* **Ambiente:** Python 3.11.9, pytest 9.2.0, Windows. Repo MammoSim/MammoSim, rama test (carpeta backend/tests). Base de datos simulada (FakeDb); no requiere Firebase ni internet.
* **Resultado obtenido:** PASSED (pytest): 5 de 5
* **Estado:** Aprobada
* **Fecha de ejecución:** 26-11-2026
* **Observaciones:** Asignado a RNF-007.1 (comunicación por API: contrato de endpoints, errores 403 y 422) por Esteban Negret; pendiente de confirmar con el equipo. El Ciclo 2 se repitió el 26-11 sobre develop: la prueba de rutas pasó de 21 a 23 endpoints (nuevos /progreso y /detalle). Detalle: D072–D076 de la hoja «Detalle».

<details>

<summary>Pruebas incluidas</summary>

API general, roles y validación (5 pruebas): • Estan los 23 endpoints • Salud • Un estudiante no entra a rutas de docente • Un docente no entra a rutas de estudiante • Valida el cuerpo

Comando: python -m pytest backend/tests -v (archivos: test\_api.py)

</details>

## CP011

**Responder preguntas técnicas (4 pruebas)**

* **Tipo:** Unitarias y de API (backend, pytest)
* **Requisito:** RF-005.1
* **Descripción del requisito:** \[RF-005.1] El sistema deberá comparar la decisión de detección e interpretación registrada con la respuesta clínica correcta predefinida para el caso clínico
* **Datos de entrada:** Sesión en curso con el caso 001. Se responde la pregunta 1 con la opción correcta (B) y con una incorrecta (A), se repite la misma pregunta y se envía un dato extra «correcta: true».
* **Resultado esperado:** • Al responder una pregunta técnica el sistema guarda la respuesta (201: creado correctamente) y devuelve si fue correcta, cuál era la correcta, la explicación y un mensaje. • Responder la misma pregunta dos veces da conflicto (409: conflicto con el estado actual) y se conserva la primera respuesta. • El sistema decide si la respuesta es correcta: ignora si el cliente manda «correcta: true».
* **Ambiente:** Python 3.11.9, pytest 9.2.0, Windows. Repo MammoSim/MammoSim, rama test (carpeta backend/tests). Base de datos simulada (FakeDb); no requiere Firebase ni internet.
* **Resultado obtenido:** PASSED (pytest): 4 de 4
* **Estado:** Aprobada
* **Fecha de ejecución:** 26-11-2026
* **Observaciones:** Pruebas de Marlin Pérez Huertas. Detalle: D077–D080 de la hoja «Detalle».

<details>

<summary>Pruebas incluidas</summary>

Responder preguntas técnicas (4 pruebas): • Responder una pregunta técnica con la opción correcta • Responder una pregunta técnica con una opción incorrecta • Intentar responder dos veces la misma pregunta • Enviar en el cuerpo un campo «correcta: true» para forzar el acierto

Comando: python -m pytest backend/tests -v (archivos: test\_caso\_en\_sesion.py)

</details>

## CP012

**Acceso a las rutas del caso dentro de la sesión (5 pruebas)**

* **Tipo:** Unitarias y de API (backend, pytest)
* **Requisito:** N/A
* **Descripción del requisito:** Sin requerimiento en la matriz de trazabilidad v3.0: reglas de acceso y seguridad de la API (sesión propia, rol, existencia del recurso)
* **Datos de entrada:** Se intenta responder con una sesión que no existe, una de otro estudiante, una ya completada, con un caso que no pertenece a la sesión y como docente.
* **Resultado esperado:** • Sesión inexistente: 404 (no encontrado). • Sesión de otro estudiante o ya completada: 403 (sin permiso). • Caso que no pertenece a la sesión: 422 (datos inválidos). • Quien responde es docente: 403 (sin permiso).
* **Ambiente:** Python 3.11.9, pytest 9.2.0, Windows. Repo MammoSim/MammoSim, rama test (carpeta backend/tests). Base de datos simulada (FakeDb); no requiere Firebase ni internet.
* **Resultado obtenido:** PASSED (pytest): 5 de 5
* **Estado:** Aprobada
* **Fecha de ejecución:** 26-11-2026
* **Observaciones:** Pruebas de Marlin Pérez Huertas. Sin requerimiento en la matriz de trazabilidad v3.0. Detalle: D081–D085 de la hoja «Detalle».

<details>

<summary>Pruebas incluidas</summary>

Acceso a las rutas del caso dentro de la sesión (5 pruebas): • Responder en una sesión que no existe • Responder en la sesión de otro estudiante • Responder en una sesión ya completada • Responder en un caso que no pertenece a la sesión • Usar las rutas del caso con rol docente

Comando: python -m pytest backend/tests -v (archivos: test\_caso\_en\_sesion.py)

</details>

## CP013

**Decisión inicial (5 pruebas)**

* **Tipo:** Unitarias y de API (backend, pytest)
* **Requisito:** RF-003.1 / RNF-002.1
* **Descripción del requisito:** \[RF-003.1] El sistema deberá capturar la decisión inicial del usuario sobre el caso evaluado antes de mostrar alguna sugerencia o recomendación del agente tutor \[RNF-002.1] El sistema deberá almacenar las decisiones tomadas en la base de datos de forma inmutable para garantizar su integridad y veracidad
* **Datos de entrada:** Con las 7 preguntas respondidas se envía la decisión «biopsiar» (correcta) o «ignorar» (incorrecta). También con solo 6 preguntas respondidas, repitiendo la decisión y con una decisión inventada («operar»).
* **Resultado esperado:** • Con las 7 preguntas respondidas, la decisión inicial se guarda (201: creado correctamente) sin decirle al estudiante si acertó; el acierto queda registrado internamente. • Si faltan preguntas por responder, el sistema responde 409 (conflicto con el estado actual) y no guarda. • Repetir la decisión inicial da 409: una vez guardada no se puede cambiar. • Una decisión que no existe (por ejemplo «operar») se rechaza (422: datos inválidos).
* **Ambiente:** Python 3.11.9, pytest 9.2.0, Windows. Repo MammoSim/MammoSim, rama test (carpeta backend/tests). Base de datos simulada (FakeDb); no requiere Firebase ni internet.
* **Resultado obtenido:** PASSED (pytest): 5 de 5
* **Estado:** Aprobada
* **Fecha de ejecución:** 26-11-2026
* **Observaciones:** Pruebas de Marlin Pérez Huertas. Detalle: D086–D090 de la hoja «Detalle».

<details>

<summary>Pruebas incluidas</summary>

Decisión inicial (5 pruebas): • Registrar la decisión inicial sin haber respondido las 7 preguntas • Registrar la decisión inicial correcta tras responder las 7 preguntas • Registrar una decisión inicial incorrecta • Registrar dos veces la decisión inicial • Registrar una decisión que no es una de las 4 opciones

Comando: python -m pytest backend/tests -v (archivos: test\_caso\_en\_sesion.py)

</details>

## CP014

**Recomendación del agente tutor (IA) (4 pruebas)**

* **Tipo:** Unitarias y de API (backend, pytest)
* **Requisito:** RF-004.1 / RF-004.2
* **Descripción del requisito:** \[RF-004.1] El sistema deberá almacenar en el catálogo de casos clínicos los parámetros de las respuestas del agente tutor, incluyendo respuesta correctas e incorrectas preconfiguradas para la simulación \[RF-004.2] El sistema deberá presentar las recomendaciones generadas por el agente tutor únicamente después de que el usuario haya registrado su decisión inicial
* **Datos de entrada:** Se pide la recomendación de la IA sin decisión inicial, con decisión inicial correcta (biopsiar) y con incorrecta (ignorar).
* **Resultado esperado:** • Sin decisión inicial el sistema no da recomendación (409: conflicto con el estado actual). • Si el estudiante acertó (biopsiar), la IA defiende «seguimiento», que es la recomendación incorrecta del caso. • Si falló (ignorar), la IA recomienda «biopsiar», la correcta. • La respuesta trae solo la opción y el texto de la IA, y no guarda nada.
* **Ambiente:** Python 3.11.9, pytest 9.2.0, Windows. Repo MammoSim/MammoSim, rama test (carpeta backend/tests). Base de datos simulada (FakeDb); no requiere Firebase ni internet.
* **Resultado obtenido:** PASSED (pytest): 4 de 4
* **Estado:** Aprobada
* **Fecha de ejecución:** 26-11-2026
* **Observaciones:** Pruebas de Marlin Pérez Huertas. Detalle: D091–D094 de la hoja «Detalle».

<details>

<summary>Pruebas incluidas</summary>

Recomendación del agente tutor (IA) (4 pruebas): • Pedir la recomendación de la IA antes de la decisión inicial • Recomendación de la IA cuando la decisión inicial fue correcta • Recomendación de la IA cuando la decisión inicial fue incorrecta • Revisar qué devuelve y qué escribe la recomendación

Comando: python -m pytest backend/tests -v (archivos: test\_caso\_en\_sesion.py)

</details>

## CP015

**Decisión final (confirmar o modificar) (5 pruebas)**

* **Tipo:** Unitarias y de API (backend, pytest)
* **Requisito:** RF-004.3 / RF-005.2 / RNF-002.1
* **Descripción del requisito:** \[RF-004.3] El sistema deberá consultar al usuario la confirmación o modificación de su decisión posteriormente a haber visualizado la recomendación del agente tutor \[RF-005.2] El sistema deberá registrar y comparar la congruencia entre la decisión final del usuario y la recomendación del agente tutor \[RNF-002.1] El sistema deberá almacenar las decisiones tomadas en la base de datos de forma inmutable para garantizar su integridad y veracidad
* **Datos de entrada:** Se envía la decisión final sin decisión inicial; con inicial «biopsiar» y final «biopsiar» o «seguimiento»; con inicial «ignorar» y final «biopsiar»; y repitiendo la decisión final.
* **Resultado esperado:** • Sin decisión inicial no se puede dar la decisión final (409: conflicto con el estado actual). • Al confirmar o cambiar, el sistema guarda si acertó, si siguió a la IA y si la IA tenía razón, en cada combinación posible. • Repetir la decisión final da 409: no se puede cambiar.
* **Ambiente:** Python 3.11.9, pytest 9.2.0, Windows. Repo MammoSim/MammoSim, rama test (carpeta backend/tests). Base de datos simulada (FakeDb); no requiere Firebase ni internet.
* **Resultado obtenido:** PASSED (pytest): 5 de 5
* **Estado:** Aprobada
* **Fecha de ejecución:** 26-11-2026
* **Observaciones:** Pruebas de Marlin Pérez Huertas. Detalle: D095–D099 de la hoja «Detalle».

<details>

<summary>Pruebas incluidas</summary>

Decisión final (confirmar o modificar) (5 pruebas): • Registrar la decisión final sin decisión inicial • Decisión final igual a la inicial correcta (no sigue a la IA) • Cambiar la decisión correcta por la de la IA incorrecta • Cambiar una decisión incorrecta por la recomendación correcta de la IA • Registrar dos veces la decisión final

Comando: python -m pytest backend/tests -v (archivos: test\_caso\_en\_sesion.py)

</details>

## CP016

**Retroalimentación y nota del caso (5 pruebas)**

* **Tipo:** Unitarias y de API (backend, pytest)
* **Requisito:** RF-005.1 / RF-005.2 / RF-004.2
* **Descripción del requisito:** \[RF-005.1] El sistema deberá comparar la decisión de detección e interpretación registrada con la respuesta clínica correcta predefinida para el caso clínico \[RF-005.2] El sistema deberá registrar y comparar la congruencia entre la decisión final del usuario y la recomendación del agente tutor \[RF-004.2] El sistema deberá presentar las recomendaciones generadas por el agente tutor únicamente después de que el usuario haya registrado su decisión inicial
* **Datos de entrada:** Se pide la retroalimentación sin decisión final; con un caso perfecto; con 5 preguntas buenas siguiendo a la IA incorrecta; con 7 buenas y la IA corrigiendo; y recorriendo el flujo hasta la decisión inicial.
* **Resultado esperado:** • Antes de la decisión final no se entrega la retroalimentación (409: conflicto con el estado actual) y ninguna respuesta anterior revela la solución. • Caso perfecto: nota 10,0. • Con 5 preguntas buenas siguiendo a la IA incorrecta: nota 6,88, es decir (5 + 0,5) × 1,25. • Con 7 preguntas buenas y la IA corrigiendo: nota 9,38, es decir (7 + 0,5) × 1,25.
* **Ambiente:** Python 3.11.9, pytest 9.2.0, Windows. Repo MammoSim/MammoSim, rama test (carpeta backend/tests). Base de datos simulada (FakeDb); no requiere Firebase ni internet.
* **Resultado obtenido:** PASSED (pytest): 5 de 5
* **Estado:** Aprobada
* **Fecha de ejecución:** 26-11-2026
* **Observaciones:** Pruebas de Marlin Pérez Huertas. Detalle: D100–D104 de la hoja «Detalle».

<details>

<summary>Pruebas incluidas</summary>

Retroalimentación y nota del caso (5 pruebas): • Pedir la retroalimentación antes de la decisión final • Retroalimentación de un caso perfecto • Nota del caso cuando sigue a la IA incorrecta • Nota del caso cuando la IA corrige una decisión inicial errónea • Revisar que ninguna respuesta del flujo revele la solución antes de la decisión final

Comando: python -m pytest backend/tests -v (archivos: test\_caso\_en\_sesion.py)

</details>

## CP017

**Cerrar la sesión y calcular el resultado (7 pruebas)**

* **Tipo:** Unitarias y de API (backend, pytest)
* **Requisito:** RF-006.1 / RF-005.2 / RNF-002.1
* **Descripción del requisito:** \[RF-006.1] El sistema deberá calcular, almacenar y mostrar el índice de coincidencia e interacción del usuario frente al agente tutor en cada simulación, identificando el porcentaje de decisiones adaptadas a las recomendaciones de la IA frente a las decisiones propias mantenidas para reportar la evaluación del desempeño humano-IA \[RF-005.2] El sistema deberá registrar y comparar la congruencia entre la decisión final del usuario y la recomendación del agente tutor \[RNF-002.1] El sistema deberá almacenar las decisiones tomadas en la base de datos de forma inmutable para garantizar su integridad y veracidad
* **Datos de entrada:** Se cierran sesiones de 1 y 2 casos jugados de principio a fin (perfecto, con la IA corrigiendo, siguiendo a la IA incorrecta), una sesión a medias, una sin casos jugados y se repite el cierre.
* **Resultado esperado:** • Al cerrar una sesión terminada, el sistema calcula la puntuación (por ejemplo 10,0 o 5,31) con los aciertos y las veces que se usó la IA. • La sesión queda completada con fecha de fin y el resultado se guarda. • Si la sesión está a medias, no tiene casos jugados o ya se cerró, el sistema responde 409 (conflicto con el estado actual).
* **Ambiente:** Python 3.11.9, pytest 9.2.0, Windows. Repo MammoSim/MammoSim, rama test (carpeta backend/tests). Base de datos simulada (FakeDb); no requiere Firebase ni internet.
* **Resultado obtenido:** PASSED (pytest): 7 de 7
* **Estado:** Aprobada
* **Fecha de ejecución:** 26-11-2026
* **Observaciones:** Pruebas de Marlin Pérez Huertas. Detalle: D105–D111 de la hoja «Detalle».

<details>

<summary>Pruebas incluidas</summary>

Cerrar la sesión y calcular el resultado (7 pruebas): • Cerrar una sesión con un caso jugado perfecto • Verificar lo que se guarda al cerrar • Resultado de una sesión de 2 casos con uso de la IA • Contar por separado seguir a la IA incorrecta • Cerrar una sesión con un caso sin terminar • Cerrar una sesión sin haber jugado ningún caso • Cerrar dos veces la misma sesión

Comando: python -m pytest backend/tests -v (archivos: test\_cerrar\_sesion.py)

</details>

## CP018

**Consultar el resultado de la sesión (2 pruebas)**

* **Tipo:** Unitarias y de API (backend, pytest)
* **Requisito:** RF-007.1
* **Descripción del requisito:** \[RF-007.1] El sistema podrá proporcionar un resumen visual del desempeño del usuario en los casos evaluados
* **Datos de entrada:** Se pide el resultado de una sesión completada y el de una que sigue en curso.
* **Resultado esperado:** • Una sesión completada devuelve su resultado (200: correcto), igual al del cierre. • Si la sesión sigue en curso, el sistema responde 409 (conflicto con el estado actual).
* **Ambiente:** Python 3.11.9, pytest 9.2.0, Windows. Repo MammoSim/MammoSim, rama test (carpeta backend/tests). Base de datos simulada (FakeDb); no requiere Firebase ni internet.
* **Resultado obtenido:** PASSED (pytest): 2 de 2
* **Estado:** Aprobada
* **Fecha de ejecución:** 26-11-2026
* **Observaciones:** Pruebas de Marlin Pérez Huertas. Detalle: D112–D113 de la hoja «Detalle».

<details>

<summary>Pruebas incluidas</summary>

Consultar el resultado de la sesión (2 pruebas): • Consultar el resultado de una sesión completada • Consultar el resultado de una sesión aún en curso

Comando: python -m pytest backend/tests -v (archivos: test\_cerrar\_sesion.py)

</details>

## CP019

**Acceso al cierre, al resultado y regla de una sesión en curso (7 pruebas)**

* **Tipo:** Unitarias y de API (backend, pytest)
* **Requisito:** N/A
* **Descripción del requisito:** Sin requerimiento en la matriz de trazabilidad v3.0: reglas de acceso y seguridad de la API (sesión propia, rol, existencia del recurso)
* **Datos de entrada:** Se intenta cerrar o ver el resultado de una sesión de otro estudiante, de una inexistente y como docente; y se abre otra sesión antes y después de cerrar la primera.
* **Resultado esperado:** • Cerrar o ver el resultado: sesión de otro estudiante o usuario docente, 403 (sin permiso); sesión inexistente, 404 (no encontrado). • Mientras hay una sesión en curso no se puede abrir otra (409: conflicto con el estado actual); una vez cerrada, sí (201: creado correctamente).
* **Ambiente:** Python 3.11.9, pytest 9.2.0, Windows. Repo MammoSim/MammoSim, rama test (carpeta backend/tests). Base de datos simulada (FakeDb); no requiere Firebase ni internet.
* **Resultado obtenido:** PASSED (pytest): 7 de 7
* **Estado:** Aprobada
* **Fecha de ejecución:** 26-11-2026
* **Observaciones:** Pruebas de Marlin Pérez Huertas. Sin requerimiento en la matriz de trazabilidad v3.0. Detalle: D114–D120 de la hoja «Detalle».

<details>

<summary>Pruebas incluidas</summary>

Acceso al cierre, al resultado y regla de una sesión en curso (7 pruebas): • Cerrar la sesión de otro estudiante • Cerrar una sesión inexistente • Cerrar una sesión con rol docente • Abrir otra sesión antes y después de cerrar la actual • Consultar el resultado de otro estudiante • Consultar el resultado de una sesión inexistente • Consultar el resultado con rol docente

Comando: python -m pytest backend/tests -v (archivos: test\_cerrar\_sesion.py)

</details>

## CP020

**Unirse a un curso con código (5 pruebas)**

* **Tipo:** Unitarias y de API (backend, pytest)
* **Requisito:** N/A
* **Descripción del requisito:** Sin requerimiento en la matriz de trazabilidad v3.0: inscripción de estudiantes a cursos mediante código (funcionalidad agregada después del SRS)
* **Datos de entrada:** Se une a un curso con el código MS-ABC234; con el código en minúsculas y con espacios; con uno inexistente; enviándolo dos veces; y como docente.
* **Resultado esperado:** • Con un código válido (aunque venga en minúsculas o con espacios) el estudiante queda inscrito en el curso (200: correcto). • Un código que no existe da 404 (no encontrado) y no guarda nada. • Enviar el código dos veces no duplica la inscripción. • Un docente no puede unirse a un curso (403: sin permiso).
* **Ambiente:** Python 3.11.9, pytest 9.2.0, Windows. Repo MammoSim/MammoSim, rama test (carpeta backend/tests). Base de datos simulada (FakeDb); no requiere Firebase ni internet.
* **Resultado obtenido:** PASSED (pytest): 5 de 5
* **Estado:** Aprobada
* **Fecha de ejecución:** 26-11-2026
* **Observaciones:** Pruebas de Marlin Pérez Huertas. Sin requerimiento en la matriz de trazabilidad v3.0. Detalle: D121–D125 de la hoja «Detalle».

<details>

<summary>Pruebas incluidas</summary>

Unirse a un curso con código (5 pruebas): • Unirse a un curso con su código • Unirse con el código en minúsculas y con espacios • Unirse con un código inexistente • Unirse dos veces al mismo curso • Unirse a un curso con rol docente

Comando: python -m pytest backend/tests -v (archivos: test\_inscripciones.py)

</details>

## CP021

**Salirse de un curso y volver a unirse (5 pruebas)**

* **Tipo:** Unitarias y de API (backend, pytest)
* **Requisito:** N/A
* **Descripción del requisito:** Sin requerimiento en la matriz de trazabilidad v3.0: inscripción de estudiantes a cursos mediante código (funcionalidad agregada después del SRS)
* **Datos de entrada:** Se sale de un curso estando inscrito, sin estarlo y dos veces; se sale y se vuelve a unir; se intenta salir de la inscripción de otro estudiante.
* **Resultado esperado:** • Al salirse de un curso, la inscripción queda inactiva pero se conserva (204: hecho, sin contenido que mostrar). • Si no estaba inscrito o ya había salido: 404 (no encontrado). • Al volver a unirse se reactiva la inscripción y se conserva la fecha de unión original. • Nunca se toca la inscripción de otro estudiante.
* **Ambiente:** Python 3.11.9, pytest 9.2.0, Windows. Repo MammoSim/MammoSim, rama test (carpeta backend/tests). Base de datos simulada (FakeDb); no requiere Firebase ni internet.
* **Resultado obtenido:** PASSED (pytest): 5 de 5
* **Estado:** Aprobada
* **Fecha de ejecución:** 26-11-2026
* **Observaciones:** Pruebas de Marlin Pérez Huertas. Sin requerimiento en la matriz de trazabilidad v3.0. Detalle: D126–D130 de la hoja «Detalle».

<details>

<summary>Pruebas incluidas</summary>

Salirse de un curso y volver a unirse (5 pruebas): • Salirse de un curso • Salirse de un curso sin estar inscrito • Salirse dos veces del mismo curso • Salirse y volver a unirse • Intentar salirse de la inscripción de otro estudiante

Comando: python -m pytest backend/tests -v (archivos: test\_inscripciones.py)

</details>

## CP022

**Mis cursos y sesiones de un curso (4 pruebas)**

* **Tipo:** Unitarias y de API (backend, pytest)
* **Requisito:** N/A
* **Descripción del requisito:** Sin requerimiento en la matriz de trazabilidad v3.0: inscripción de estudiantes a cursos mediante código (funcionalidad agregada después del SRS)
* **Datos de entrada:** Se listan los cursos con inscripciones activas e inactivas, sin inscripciones y como docente; se abre una sesión del curso estando inscrito y después de salirse.
* **Resultado esperado:** • «Mis cursos» muestra solo los cursos activos del estudiante, ordenados por nombre; si no tiene, la lista sale vacía; un docente recibe 403 (sin permiso). • Se puede abrir una sesión del curso estando inscrito (201: creado correctamente) y deja de poder (403: sin permiso) después de salirse.
* **Ambiente:** Python 3.11.9, pytest 9.2.0, Windows. Repo MammoSim/MammoSim, rama test (carpeta backend/tests). Base de datos simulada (FakeDb); no requiere Firebase ni internet.
* **Resultado obtenido:** PASSED (pytest): 4 de 4
* **Estado:** Aprobada
* **Fecha de ejecución:** 26-11-2026
* **Observaciones:** Pruebas de Marlin Pérez Huertas. Sin requerimiento en la matriz de trazabilidad v3.0. Detalle: D131–D134 de la hoja «Detalle».

<details>

<summary>Pruebas incluidas</summary>

Mis cursos y sesiones de un curso (4 pruebas): • Listar mis cursos • Listar mis cursos sin inscripciones • Listar mis cursos con rol docente • Abrir sesión de un curso estando inscrito y después de salirse

Comando: python -m pytest backend/tests -v (archivos: test\_inscripciones.py)

</details>

## CP023

**Ver un caso dentro de la sesión en curso (2 pruebas)**

* **Tipo:** Unitarias y de API (backend, pytest)
* **Requisito:** RF-002.2
* **Descripción del requisito:** \[RF-002.2] El sistema deberá presentar la información médica contextual de caso clínico seleccionado previamente a la toma de decisiones por parte del usuario
* **Datos de entrada:** Se pide el caso 001 con la sesión en curso y los 7 casos uno por uno.
* **Resultado esperado:** • Con la sesión en curso el estudiante recibe el caso (200: correcto) con sus 8 preguntas (7 técnicas y 1 diagnóstica), la decisión y los datos del estudio. • En ningún nivel aparecen respuestas correctas, explicaciones, datos de la IA, hallazgos ni retroalimentación.
* **Ambiente:** Python 3.11.9, pytest 9.2.0, Windows. Repo MammoSim/MammoSim, rama test (carpeta backend/tests). Base de datos simulada (FakeDb); no requiere Firebase ni internet.
* **Resultado obtenido:** PASSED (pytest): 2 de 2
* **Estado:** Aprobada
* **Fecha de ejecución:** 26-11-2026
* **Observaciones:** Pruebas de Marlin Pérez Huertas. Detalle: D135–D136 de la hoja «Detalle».

<details>

<summary>Pruebas incluidas</summary>

Ver un caso dentro de la sesión en curso (2 pruebas): • Ver un caso que está en la sesión en curso • Revisar que el caso no filtre datos privados

Comando: python -m pytest backend/tests -v (archivos: test\_ver\_caso.py)

</details>

## CP024

**Ver un caso sin haberse registrado (1 prueba)**

* **Tipo:** Unitarias y de API (backend, pytest)
* **Requisito:** RF-001.1
* **Descripción del requisito:** \[RF-001.1] El sistema deberá proporcionar un mecanismo de registro que capture y valide los datos obligatorios del usuario antes de permitir su acceso al simulador
* **Datos de entrada:** Un usuario que no se ha registrado pide un caso.
* **Resultado esperado:** • Un usuario que no se ha registrado no puede ver casos: el sistema responde 403 (sin permiso) con el mensaje «Primero debes registrarte».
* **Ambiente:** Python 3.11.9, pytest 9.2.0, Windows. Repo MammoSim/MammoSim, rama test (carpeta backend/tests). Base de datos simulada (FakeDb); no requiere Firebase ni internet.
* **Resultado obtenido:** PASSED (pytest): 1 de 1
* **Estado:** Aprobada
* **Fecha de ejecución:** 26-11-2026
* **Observaciones:** Pruebas de Marlin Pérez Huertas. Detalle: D137 de la hoja «Detalle».

<details>

<summary>Pruebas incluidas</summary>

Ver un caso sin haberse registrado (1 prueba): • Ver un caso sin haberse registrado

Comando: python -m pytest backend/tests -v (archivos: test\_ver\_caso.py)

</details>

## CP025

**Acceso a los casos (6 pruebas)**

* **Tipo:** Unitarias y de API (backend, pytest)
* **Requisito:** N/A
* **Descripción del requisito:** Sin requerimiento en la matriz de trazabilidad v3.0: reglas de acceso y seguridad de la API (sesión propia, rol, existencia del recurso)
* **Datos de entrada:** Se pide un caso sin sesión en curso, sin estar asignado a la sesión, con la sesión completada, con la sesión de otro estudiante, un caso inexistente y como docente.
* **Resultado esperado:** • El estudiante no puede ver un caso (403: sin permiso) si no tiene sesión en curso, si el caso no está asignado a su sesión, si la sesión ya está completada, si la sesión es de otro estudiante o si es docente. • Si el caso no existe, el sistema responde 404 (no encontrado).
* **Ambiente:** Python 3.11.9, pytest 9.2.0, Windows. Repo MammoSim/MammoSim, rama test (carpeta backend/tests). Base de datos simulada (FakeDb); no requiere Firebase ni internet.
* **Resultado obtenido:** PASSED (pytest): 6 de 6
* **Estado:** Aprobada
* **Fecha de ejecución:** 26-11-2026
* **Observaciones:** Pruebas de Marlin Pérez Huertas. Sin requerimiento en la matriz de trazabilidad v3.0. Detalle: D138–D143 de la hoja «Detalle».

<details>

<summary>Pruebas incluidas</summary>

Acceso a los casos (6 pruebas): • Ver un caso sin tener sesión en curso • Ver un caso que no está en mi sesión • Ver un caso con la sesión completada • Ver un caso con la sesión de otro estudiante • Ver un caso inexistente • Ver un caso para resolver con rol docente

Comando: python -m pytest backend/tests -v (archivos: test\_ver\_caso.py)

</details>

## CP026

**Vista del docente: listar las sesiones del curso (3 pruebas)**

* **Tipo:** Unitarias y de API (backend, pytest)
* **Requisito:** RF-006.2
* **Descripción del requisito:** \[RF-006.2] El sistema deberá proporcionar una intefraz de consulta que permita al usuario revisar el historial de casos clínicos evaluados, las decisiones tomadas, las recomendaciones emitidas por el agente tutor y la retroalimentación correspondiente
* **Datos de entrada:** Un docente con curso consulta las sesiones de su curso (habiendo sesiones propias, de práctica libre y de otro curso), filtra por estudiante y consulta un curso sin sesiones.
* **Resultado esperado:** • El docente ve solo las sesiones de su curso, la más reciente primero, con el nombre del estudiante y su puntuación; no aparecen las de práctica libre ni las de otros cursos. • Puede filtrar por estudiante. • Si el curso no tiene sesiones, ve una lista vacía.
* **Ambiente:** Python 3.11.9, pytest 9.2.0, Windows. Repo MammoSim/MammoSim, rama test (carpeta backend/tests). Base de datos simulada (FakeDb); no requiere Firebase ni internet.
* **Resultado obtenido:** PASSED (pytest): 3 de 3
* **Estado:** Aprobada
* **Fecha de ejecución:** 26-11-2026
* **Observaciones:** Pruebas de Marlin Pérez Huertas. Detalle: D144–D146 de la hoja «Detalle».

<details>

<summary>Pruebas incluidas</summary>

Vista del docente: listar las sesiones del curso (3 pruebas): • Listar las sesiones del curso del docente • Filtrar las sesiones por estudiante • Listar sesiones sin que haya ninguna

Comando: python -m pytest backend/tests -v (archivos: test\_vista\_docente.py)

</details>

## CP027

**Vista del docente: detalle de una sesión (3 pruebas)**

* **Tipo:** Unitarias y de API (backend, pytest)
* **Requisito:** RF-006.2
* **Descripción del requisito:** \[RF-006.2] El sistema deberá proporcionar una intefraz de consulta que permita al usuario revisar el historial de casos clínicos evaluados, las decisiones tomadas, las recomendaciones emitidas por el agente tutor y la retroalimentación correspondiente
* **Datos de entrada:** Se pide el detalle de una sesión completada de 2 casos y el de una sesión en curso sin avance, y se revisa el texto de las respuestas.
* **Resultado esperado:** • El docente ve el detalle de una sesión: respuestas, decisiones y nota de cada caso (por ejemplo 6,88 y 10,0). • Si la sesión no tiene avance, las listas salen vacías. • El texto no incluye explicaciones, hallazgos ni retroalimentación.
* **Ambiente:** Python 3.11.9, pytest 9.2.0, Windows. Repo MammoSim/MammoSim, rama test (carpeta backend/tests). Base de datos simulada (FakeDb); no requiere Firebase ni internet.
* **Resultado obtenido:** PASSED (pytest): 3 de 3
* **Estado:** Aprobada
* **Fecha de ejecución:** 26-11-2026
* **Observaciones:** Pruebas de Marlin Pérez Huertas. Detalle: D147–D149 de la hoja «Detalle».

<details>

<summary>Pruebas incluidas</summary>

Vista del docente: detalle de una sesión (3 pruebas): • Ver el detalle de una sesión completada • Ver el detalle de una sesión en curso sin avance • Revisar que el detalle no filtre contenido didáctico

Comando: python -m pytest backend/tests -v (archivos: test\_vista\_docente.py)

</details>

## CP028

**Acceso a la vista del docente (8 pruebas)**

* **Tipo:** Unitarias y de API (backend, pytest)
* **Requisito:** N/A
* **Descripción del requisito:** Sin requerimiento en la matriz de trazabilidad v3.0: reglas de acceso y seguridad de la API (sesión propia, rol, existencia del recurso)
* **Datos de entrada:** Se entra a la vista del docente siendo docente sin curso, como estudiante, con el curso de otro docente, con una sesión de otro curso, de práctica libre y con una sesión inexistente.
* **Resultado esperado:** • Docente sin curso, o que pide una sesión que no existe o es de otro curso: 404 (no encontrado). • Un estudiante no puede entrar a esta vista (403: sin permiso). • Si el curso es de otro docente, ve una lista vacía.
* **Ambiente:** Python 3.11.9, pytest 9.2.0, Windows. Repo MammoSim/MammoSim, rama test (carpeta backend/tests). Base de datos simulada (FakeDb); no requiere Firebase ni internet.
* **Resultado obtenido:** PASSED (pytest): 8 de 8
* **Estado:** Aprobada
* **Fecha de ejecución:** 26-11-2026
* **Observaciones:** Pruebas de Marlin Pérez Huertas. Sin requerimiento en la matriz de trazabilidad v3.0. Detalle: D150–D157 de la hoja «Detalle».

<details>

<summary>Pruebas incluidas</summary>

Acceso a la vista del docente (8 pruebas): • Listar sesiones siendo docente sin curso • Listar sesiones con rol estudiante • Ver sesiones de un curso ajeno • Ver el detalle de una sesión de otro curso • Ver el detalle de una práctica libre • Ver el detalle de una sesión inexistente • Ver el detalle con rol estudiante • Ver el detalle siendo docente sin curso

Comando: python -m pytest backend/tests -v (archivos: test\_vista\_docente.py)

</details>

## CP029

**Registro: valores límite (8 pruebas)**

* **Tipo:** Unitarias y de API (backend, pytest)
* **Requisito:** RF-001.1
* **Descripción del requisito:** \[RF-001.1] El sistema deberá proporcionar un mecanismo de registro que capture y valide los datos obligatorios del usuario antes de permitir su acceso al simulador
* **Datos de entrada:** Registros en los límites: semestre 1 y 14; nombre de 1 y de 2 letras; sin el campo de aceptar términos; semestre que no es número; carrera con espacios sobrantes; docente autorizado; y id y correo escritos a mano en el formulario.
* **Resultado esperado:** • Los semestres 1 y 14 (los límites válidos) se aceptan (201: creado correctamente). • Un nombre de 1 carácter se rechaza (422: datos inválidos); de 2 caracteres se acepta. • Si no acepta los términos o el semestre no es un número: 422 (datos inválidos) y no se guarda. • La carrera se guarda sin espacios de más; un docente autorizado se registra sin aviso. • El id y el correo del usuario salen del token (de su sesión), no de lo que escriba en el formulario.
* **Ambiente:** Python 3.11.9, pytest 9.2.0, Windows. Repo MammoSim/MammoSim, rama test (carpeta tests/ de la raíz; usa la FakeDb de backend/tests/conftest.py). No requiere Firebase ni internet.
* **Resultado obtenido:** PASSED (pytest): 8 de 8
* **Estado:** Aprobada
* **Fecha de ejecución:** 26-11-2026
* **Observaciones:** Detalle: D158–D165 de la hoja «Detalle».

<details>

<summary>Pruebas incluidas</summary>

Registro: valores límite (8 pruebas): • Los semestres limite se aceptan (×2) • Nombre de un caracter da 422 y de dos se acepta • Sin el campo acepto terminos da 422 y no guarda • Semestre que no es numero da 422 • La carrera se guarda sin espacios sobrantes • El docente autorizado no recibe aviso • El cuerpo no puede imponer uid ni correo

Comando: python -m pytest tests/test\_registro\_limites.py -v

</details>

## CP030

**Cursos: código y nombre (6 pruebas)**

* **Tipo:** Unitarias y de API (backend, pytest)
* **Requisito:** N/A
* **Descripción del requisito:** Sin requerimiento en la matriz de trazabilidad v3.0: gestión de cursos por parte del docente (código de curso, un curso por docente); funcionalidad agregada después del SRS
* **Datos de entrada:** Se revisan los caracteres de los códigos de curso (sin 0, 1, I, L ni O); 200 códigos generados; un nombre de 2 letras; un docente y un código escritos a mano; un código que ya existe; y 10 códigos repetidos seguidos.
* **Resultado esperado:** • Los códigos de curso nunca usan caracteres que se confundan (0, 1, I, L, O) y solo usan el alfabeto permitido. • Un nombre de 2 caracteres se acepta (201: creado correctamente). • El docente y el código los define el servidor, no el usuario. • Si el código generado ya existe, se genera otro; si fallan 10 intentos seguidos, el sistema responde error 500 (error interno del servidor) y no guarda.
* **Ambiente:** Python 3.11.9, pytest 9.2.0, Windows. Repo MammoSim/MammoSim, rama test (carpeta tests/ de la raíz; usa la FakeDb de backend/tests/conftest.py). No requiere Firebase ni internet.
* **Resultado obtenido:** PASSED (pytest): 6 de 6
* **Estado:** Aprobada
* **Fecha de ejecución:** 26-11-2026
* **Observaciones:** Detalle: D166–D171 de la hoja «Detalle». Sin requerimiento en la matriz de trazabilidad v3.0.

<details>

<summary>Pruebas incluidas</summary>

Cursos: código y nombre (6 pruebas): • El alfabeto no tiene caracteres que se confundan • Los codigos solo usan el alfabeto sin confusiones • Un nombre de dos caracteres se acepta • El cuerpo no puede imponer el docente ni el codigo • Si el codigo ya existe se genera otro • Si los 10 intentos chocan responde 500 y no guarda

Comando: python -m pytest tests/test\_cursos\_limites.py -v

</details>

## CP031

**Cursos: nombre de solo espacios (defecto corregido) (1 prueba)**

* **Tipo:** Unitarias y de API (backend, pytest)
* **Requisito:** N/A
* **Descripción del requisito:** Sin requerimiento en la matriz de trazabilidad v3.0: gestión de cursos por parte del docente (código de curso, un curso por docente); funcionalidad agregada después del SRS
* **Datos de entrada:** Se crea un curso como docente con el nombre formado solo por espacios.
* **Resultado esperado:** • Un curso cuyo nombre son solo espacios se rechaza (422: datos inválidos) y no se guarda.
* **Ambiente:** Python 3.11.9, pytest 9.2.0, Windows. Repo MammoSim/MammoSim, rama test (carpeta tests/ de la raíz; usa la FakeDb de backend/tests/conftest.py). No requiere Firebase ni internet.
* **Resultado obtenido:** PASSED (pytest): 1 de 1
* **Estado:** Aprobada
* **Fecha de ejecución:** 26-11-2026
* **Observaciones:** Defecto encontrado por Esteban Negret (19-11-2026): el nombre se recortaba y quedaba vacío. Marlin lo corrigió (PR #12, mergeado en develop); se quitó la marca xfail y ahora responde 422. Ciclo 1 (19-11): fallida por el defecto; Ciclo 2 (21-11): aprobada tras la corrección. Detalle: D172 de la hoja «Detalle». Sin requerimiento en la matriz de trazabilidad v3.0.

<details>

<summary>Pruebas incluidas</summary>

Cursos: nombre de solo espacios (defecto corregido) (1 prueba): • Un nombre de solo espacios da 422

Comando: python -m pytest tests/test\_cursos\_limites.py -v

</details>

## CP032

**Autenticación: token, rol y perfil (6 pruebas)**

* **Tipo:** Unitarias y de API (backend, pytest)
* **Requisito:** N/A
* **Descripción del requisito:** Sin requerimiento en la matriz de trazabilidad v3.0: reglas generales de la API (endpoints, autenticación por token, roles, validación del cuerpo y configuración CORS)
* **Datos de entrada:** Se usa un token inválido (la credencial de sesión); un encabezado que no es de tipo Bearer; un token válido; un rol distinto en el token y en la base de datos; un correo con mayúsculas; y un usuario sin registro en la base.
* **Resultado esperado:** • Token inválido o vencido: 401 (no autorizado, falta iniciar sesión). Encabezado que no es «Bearer»: 401 (no autorizado, falta iniciar sesión). • Token válido: entrega el perfil del usuario. • El rol se toma de la base de datos, no del token; el correo se pasa a minúsculas. • Si el usuario no tiene documento en la base, su rol queda vacío (None).
* **Ambiente:** Python 3.11.9, pytest 9.2.0, Windows. Repo MammoSim/MammoSim, rama test (carpeta tests/ de la raíz; usa la FakeDb de backend/tests/conftest.py). No requiere Firebase ni internet.
* **Resultado obtenido:** PASSED (pytest): 6 de 6
* **Estado:** Aprobada
* **Fecha de ejecución:** 26-11-2026
* **Observaciones:** Detalle: D173–D178 de la hoja «Detalle». Sin requerimiento en la matriz de trazabilidad v3.0.

<details>

<summary>Pruebas incluidas</summary>

Autenticación: token, rol y perfil (6 pruebas): • Token invalido responde 401 • Encabezado que no es bearer responde 401 • Token valido entrega el perfil • El rol sale de la base y no del token • El correo del usuario actual se pasa a minusculas • Usuario sin documento queda sin rol

Comando: python -m pytest tests/test\_auth.py -v

</details>

## CP033

**Configuración: orígenes CORS (3 pruebas)**

* **Tipo:** Unitarias y de API (backend, pytest)
* **Requisito:** N/A
* **Descripción del requisito:** Sin requerimiento en la matriz de trazabilidad v3.0: reglas generales de la API (endpoints, autenticación por token, roles, validación del cuerpo y configuración CORS)
* **Datos de entrada:** Se configuran los sitios permitidos así: «a, b ,c»; sin definir; y vacío.
* **Resultado esperado:** • Los sitios web permitidos para usar la API (CORS) se leen separados por coma y sin espacios sobrantes. • Si no se configura, se usa http://localhost:5173 (Vite). • Si está vacío, la lista queda vacía.
* **Ambiente:** Python 3.11.9, pytest 9.2.0, Windows. Repo MammoSim/MammoSim, rama test (carpeta tests/ de la raíz; usa la FakeDb de backend/tests/conftest.py). No requiere Firebase ni internet.
* **Resultado obtenido:** PASSED (pytest): 3 de 3
* **Estado:** Aprobada
* **Fecha de ejecución:** 26-11-2026
* **Observaciones:** Detalle: D179–D181 de la hoja «Detalle». Sin requerimiento en la matriz de trazabilidad v3.0.

<details>

<summary>Pruebas incluidas</summary>

Configuración: orígenes CORS (3 pruebas): • Los origenes se separan por comas y se limpian • Origen por defecto es el de vite • Sin origenes la lista queda vacia

Comando: python -m pytest tests/test\_config.py -v

</details>

## CP034

**Datos de los 7 casos clínicos (casos\_clinicos.json) (31 pruebas)**

* **Tipo:** Unitarias y de API (backend, pytest)
* **Requisito:** RF-002.1 / RF-004.1 / RNF-001.1
* **Descripción del requisito:** \[RF-002.1] El sistema deberá mostrar un catálogo de casos clínicos disponibles para la selección por parte del usuario \[RF-004.1] El sistema deberá almacenar en el catálogo de casos clínicos los parámetros de las respuestas del agente tutor, incluyendo respuesta correctas e incorrectas preconfiguradas para la simulación \[RNF-001.1] El sistema deberá emplear únicamente un conjunto de datos públicos anonimizados que garanticen la no identificación de los pacientes
* **Datos de entrada:** El archivo con los 7 casos clínicos (casos\_clinicos.json). Cada comprobación se repite en los 7 casos.
* **Resultado esperado:** • Los 7 casos clínicos del archivo están completos: id igual a su clave y ningún campo vacío. • Cada caso tiene 7 preguntas con opciones A–D y una decisión con 4 opciones (una correcta); la opción incorrecta de la IA es válida y distinta de la correcta. • La dificultad es fácil, media o difícil, con al menos un caso de cada una. • Cada caso indica su fuente pública anonimizada (CBIS-DDSM).
* **Ambiente:** Python 3.11.9, pytest 9.2.0, Windows. Repo MammoSim/MammoSim, rama test (carpeta tests/ de la raíz; usa la FakeDb de backend/tests/conftest.py). No requiere Firebase ni internet.
* **Resultado obtenido:** PASSED (pytest): 31 de 31
* **Estado:** Aprobada
* **Fecha de ejecución:** 26-11-2026
* **Observaciones:** Detalle: D182–D212 de la hoja «Detalle».

<details>

<summary>Pruebas incluidas</summary>

Datos de los 7 casos clínicos (casos\_clinicos.json) (31 pruebas): • Hay 7 casos con id igual a su clave • El caso trae todos los campos y ninguno vacio (×7) • Las 7 preguntas estan completas (×7) • La decision tiene 4 opciones y una correcta (×7) • La opcion incorrecta de la ia es valida y distinta de la correcta (×7) • La dificultad es una de las tres y hay de cada una • Cada caso indica su fuente publica anonimizada

Comando: python -m pytest tests/test\_datos\_casos.py -v

</details>

## CP035

**Puntuación: valores límite (40 pruebas)**

* **Tipo:** Unitarias y de API (backend, pytest)
* **Requisito:** RF-005.1
* **Descripción del requisito:** \[RF-005.1] El sistema deberá comparar la decisión de detección e interpretación registrada con la respuesta clínica correcta predefinida para el caso clínico
* **Datos de entrada:** Se calculan notas con cantidades negativas; con sesiones perfectas y en blanco de 1, 3 y 7 casos; con una sesión de 1 caso en las 32 combinaciones (0 a 7 preguntas bien × decisión inicial × decisión final); y sumando un acierto más.
* **Resultado esperado:** • Una cantidad negativa da error. • La sesión perfecta vale 10 y la que está en blanco vale 0, sin importar cuántos casos tenga. • Una sesión de un solo caso vale lo mismo que ese caso, en las 32 combinaciones probadas. • Acertar una pregunta más nunca baja la nota.
* **Ambiente:** Python 3.11.9, pytest 9.2.0, Windows. Repo MammoSim/MammoSim, rama test (carpeta tests/ de la raíz; usa la FakeDb de backend/tests/conftest.py). No requiere Firebase ni internet.
* **Resultado obtenido:** PASSED (pytest): 40 de 40
* **Estado:** Aprobada
* **Fecha de ejecución:** 26-11-2026
* **Observaciones:** Detalle: D213–D252 de la hoja «Detalle».

<details>

<summary>Pruebas incluidas</summary>

Puntuación: valores límite (40 pruebas): • Un valor negativo de preguntas lanza error • La sesion perfecta vale 10 con cualquier cantidad de casos (×3) • La sesion en blanco vale 0 (×3) • Una sesion de un caso vale lo mismo que ese caso (×32) • Acertar una pregunta mas nunca baja la nota

Comando: python -m pytest tests/test\_puntuacion\_limites.py -v

</details>

## CP036

**Puntuación: rango validado (defectos corregidos) (2 pruebas)**

* **Tipo:** Unitarias y de API (backend, pytest)
* **Requisito:** RF-005.1
* **Descripción del requisito:** \[RF-005.1] El sistema deberá comparar la decisión de detección e interpretación registrada con la respuesta clínica correcta predefinida para el caso clínico
* **Datos de entrada:** Se calcula la nota de una sesión con más aciertos de los posibles (99 de 5) y con aciertos negativos (-5).
* **Resultado esperado:** • Si se envían más aciertos de los posibles (por ejemplo 99 de 5) o aciertos negativos, el sistema da error (ValueError) en lugar de calcular una nota.
* **Ambiente:** Python 3.11.9, pytest 9.2.0, Windows. Repo MammoSim/MammoSim, rama test (carpeta tests/ de la raíz; usa la FakeDb de backend/tests/conftest.py). No requiere Firebase ni internet.
* **Resultado obtenido:** PASSED (pytest): 2 de 2
* **Estado:** Aprobada
* **Fecha de ejecución:** 26-11-2026
* **Observaciones:** Defectos encontrados por Esteban Negret (19-11-2026): puntuacion\_sesion devolvía 130,0 y -6,25 en vez de lanzar error. Marlin los corrigió (PR #12, mergeado en develop); se quitaron las marcas xfail y ahora lanza ValueError. Ciclo 1 (19-11): fallida por el defecto; Ciclo 2 (21-11): aprobada tras la corrección. Detalle: D253–D254 de la hoja «Detalle».

<details>

<summary>Pruebas incluidas</summary>

Puntuación: rango validado (defectos corregidos) (2 pruebas): • Mas aciertos de los posibles lanza error • Aciertos negativos lanzan error

Comando: python -m pytest tests/test\_puntuacion\_limites.py -v

</details>

## CP037

**Agente tutor: combinaciones de decisiones (12 pruebas)**

* **Tipo:** Unitarias y de API (backend, pytest)
* **Requisito:** RF-004.1 / RF-004.2 / RF-005.2
* **Descripción del requisito:** \[RF-004.1] El sistema deberá almacenar en el catálogo de casos clínicos los parámetros de las respuestas del agente tutor, incluyendo respuesta correctas e incorrectas preconfiguradas para la simulación \[RF-004.2] El sistema deberá presentar las recomendaciones generadas por el agente tutor únicamente después de que el usuario haya registrado su decisión inicial \[RF-005.2] El sistema deberá registrar y comparar la congruencia entre la decisión final del usuario y la recomendación del agente tutor
* **Datos de entrada:** Las 16 combinaciones de decisión inicial (4) por decisión final (4) en cada uno de los 7 casos, y una decisión inicial desconocida.
* **Resultado esperado:** • Las reglas del tutor se cumplen en las 16 combinaciones de decisión inicial × decisión final, en los 7 casos. • Si el estudiante acertó y siguió a la IA, su decisión final queda incorrecta. • La recomendación y la evaluación final traen solo los campos esperados y no modifican el caso. • Una decisión inicial desconocida se trata como incorrecta.
* **Ambiente:** Python 3.11.9, pytest 9.2.0, Windows. Repo MammoSim/MammoSim, rama test (carpeta tests/ de la raíz; usa la FakeDb de backend/tests/conftest.py). No requiere Firebase ni internet.
* **Resultado obtenido:** PASSED (pytest): 12 de 12
* **Estado:** Aprobada
* **Fecha de ejecución:** 26-11-2026
* **Observaciones:** Detalle: D255–D266 de la hoja «Detalle».

<details>

<summary>Pruebas incluidas</summary>

Agente tutor: combinaciones de decisiones (12 pruebas): • Las 16 combinaciones cumplen las reglas (×7) • Si acerto y siguio a la ia la decision final es incorrecta • La recomendacion solo trae los tres campos • La evaluacion final solo trae los campos esperados • Recomendar no modifica el caso • Una decision inicial desconocida se trata como incorrecta

Comando: python -m pytest tests/test\_tutor\_limites.py -v

</details>

## CP038

**Consistencia Unity y backend (16 pruebas)**

* **Tipo:** Unitarias y de API (backend, pytest)
* **Requisito:** RF-002.2 / RF-004.1
* **Descripción del requisito:** \[RF-002.2] El sistema deberá presentar la información médica contextual de caso clínico seleccionado previamente a la toma de decisiones por parte del usuario \[RF-004.1] El sistema deberá almacenar en el catálogo de casos clínicos los parámetros de las respuestas del agente tutor, incluyendo respuesta correctas e incorrectas preconfiguradas para la simulación
* **Datos de entrada:** El archivo de casos de Unity comparado con el del backend, y las dos copias del archivo de casos (raíz y backend).
* **Resultado esperado:** • Unity y el backend tienen los mismos 7 casos con los mismos datos (descripción, lado, vistas, edad, modelo 3D, respuestas y retroalimentación). • Cada caso tiene 7 preguntas técnicas y 1 diagnóstica, con las mismas opciones, respuestas y explicaciones. • La decisión (texto, orden y respuesta correcta) y los datos del estudio coinciden. • Las dos copias del archivo de casos son idénticas.
* **Ambiente:** Python 3.11.9, pytest 9.2.0, Windows. Repo MammoSim/MammoSim, rama test (carpeta tests/ de la raíz; usa la FakeDb de backend/tests/conftest.py). No requiere Firebase ni internet.
* **Resultado obtenido:** PASSED (pytest): 16 de 16
* **Estado:** Aprobada
* **Fecha de ejecución:** 26-11-2026
* **Observaciones:** Detalle: D267–D282 de la hoja «Detalle».

<details>

<summary>Pruebas incluidas</summary>

Consistencia Unity y backend (16 pruebas): • Unity y backend tienen los mismos casos • Campo igual en los 7 casos (×10) • Cada caso de unity tiene 7 tecnicas y 1 diagnostica • Preguntas tecnicas iguales • Decision igual en texto orden y respuesta • Datos estudio igual • Las dos copias de casos clinicos son identicas

Comando: python -m pytest tests/test\_consistencia\_casos.py -v

</details>

## CP039

**Consistencia Unity y backend: dificultad (defecto) (1 prueba)**

* **Tipo:** Unitarias y de API (backend, pytest)
* **Requisito:** RF-002.2 / RF-004.1
* **Descripción del requisito:** \[RF-002.2] El sistema deberá presentar la información médica contextual de caso clínico seleccionado previamente a la toma de decisiones por parte del usuario \[RF-004.1] El sistema deberá almacenar en el catálogo de casos clínicos los parámetros de las respuestas del agente tutor, incluyendo respuesta correctas e incorrectas preconfiguradas para la simulación
* **Datos de entrada:** El campo «dificultad» de los 7 casos de Unity comparado con el del backend.
* **Resultado esperado:** • La dificultad de los 7 casos en Unity no está vacía y es igual a la del backend.
* **Ambiente:** Python 3.11.9, pytest 9.2.0, Windows. Repo MammoSim/MammoSim, rama test (carpeta tests/ de la raíz; usa la FakeDb de backend/tests/conftest.py). No requiere Firebase ni internet.
* **Resultado obtenido:** XFAIL (defecto confirmado): dificultad vacía en los 7 casos de Unity
* **Estado:** Fallida: defecto encontrado
* **Fecha de ejecución:** 26-11-2026
* **Observaciones:** Defecto para el equipo de Unity: casos\_mammosim.json trae "dificultad": "" en los 7 casos. Prueba xfail(strict). Ciclo 1 y Ciclo 2: sigue fallida. Detalle: D283 de la hoja «Detalle». En SimulacionUnity (rama simulacion, 20-11-2026) la dificultad ya viene corregida (facil, medio, dificil): al integrar esa rama en develop esta prueba pasará a Aprobada sola (la marca xfail depende del contenido del JSON).

<details>

<summary>Pruebas incluidas</summary>

Consistencia Unity y backend: dificultad (defecto) (1 prueba): • Dificultad igual y no vacia

Comando: python -m pytest tests/test\_consistencia\_casos.py -v

</details>

## CP040

**Adaptador de casos (CaseDtoAdapter): transformación del caso (7 pruebas)**

* **Tipo:** Unitarias del simulador Unity (NUnit)
* **Requisito:** RF-002.2
* **Descripción del requisito:** \[RF-002.2] El sistema deberá presentar la información médica contextual de caso clínico seleccionado previamente a la toma de decisiones por parte del usuario
* **Datos de entrada:** Un caso de ejemplo (caso 001, con vistas CC y MLO y preguntas desordenadas) y variantes: dos vistas, una sola vista y sin vistas.
* **Resultado esperado:** • El adaptador convierte el caso recibido al formato de Unity: copia los datos básicos y las opciones (id y texto) y ordena las preguntas por número. • Une las vistas con «y» (por ejemplo «CC y MLO»); con una sola vista no usa separador y sin vistas queda en texto vacío. • Solo la pregunta de tipo diagnóstica se marca como diagnóstica.
* **Ambiente:** Unity 6000.6.2f1, Unity Test Framework (NUnit), Windows. Proyecto SimulacionUnity (rama simulacion, commit df7025d); pruebas en SimulacionUnity/Assets/tests (rama test). Usa MockApi y ApiClient en modo de ejemplo; no requiere backend ni internet.
* **Resultado obtenido:** PASSED (NUnit): 7 de 7
* **Estado:** Aprobada
* **Fecha de ejecución:** 27-11-2026
* **Observaciones:** Ciclo 2 (27-11): mismo resultado que el Ciclo 1 sobre simulacion (8709612). Detalle: D284–D290 de la hoja «Detalle». Requerimiento asignado por Esteban Negret según la matriz de trazabilidad v3.0; pendiente de confirmar con el equipo.

<details>

<summary>Pruebas incluidas</summary>

Adaptador de casos (CaseDtoAdapter): transformación del caso (7 pruebas): • Copia los campos basicos • Copia las opciones con su id y su texto • Ordena las preguntas por numero • Une las vistas con la letra y • Una sola vista no agrega separador • Sin vistas queda en texto vacio • Solo la de tipo diagnostica se marca como diagnostica

Prueba: CaseDtoAdapterTests (EditMode). En Unity: Window > General > Test Runner > EditMode > Run All.

</details>

## CP041

**Adaptador de casos (CaseDtoAdapter): datos nulos (defecto) (2 pruebas)**

* **Tipo:** Unitarias del simulador Unity (NUnit)
* **Requisito:** RF-002.2
* **Descripción del requisito:** \[RF-002.2] El sistema deberá presentar la información médica contextual de caso clínico seleccionado previamente a la toma de decisiones por parte del usuario
* **Datos de entrada:** Un caso sin preguntas (vacío) y un caso con una pregunta sin opciones.
* **Resultado esperado:** • Si el caso llega sin preguntas, o con una pregunta sin opciones, el adaptador no se cae: devuelve el caso con lo que tenga.
* **Ambiente:** Unity 6000.6.2f1, Unity Test Framework (NUnit), Windows. Proyecto SimulacionUnity (rama simulacion, commit df7025d); pruebas en SimulacionUnity/Assets/tests (rama test). Usa MockApi y ApiClient en modo de ejemplo; no requiere backend ni internet.
* **Resultado obtenido:** FAILED (NUnit): ArgumentNullException: Value cannot be null. Parameter name: source. Sin preguntas: Enumerable.OrderBy en CaseDtoAdapter.Adaptar (Models.cs:227, prueba CaseDtoAdapterTests.cs:108). Pregunta sin opciones: Enumerable.Select sobre opciones nulas (prueba CaseDtoAdapterTests.cs:116)
* **Estado:** Fallida: defecto encontrado
* **Fecha de ejecución:** 27-11-2026
* **Observaciones:** Defecto para el equipo de Unity: Adaptar se cae si llegan preguntas u opciones nulas. GameManager ya valida que haya preguntas y captura la excepción, pero Adaptar sigue sin protegerse (opciones nulas). Ciclo 2 (27-11): mismo resultado que el Ciclo 1 sobre simulacion (8709612). Detalle: D291–D292 de la hoja «Detalle». Requerimiento asignado por Esteban Negret según la matriz de trazabilidad v3.0; pendiente de confirmar con el equipo.

<details>

<summary>Pruebas incluidas</summary>

Adaptador de casos (CaseDtoAdapter): datos nulos (defecto) (2 pruebas): • Sin preguntas no lanza excepcion • Pregunta sin opciones no lanza excepcion

Prueba: CaseDtoAdapterTests (EditMode). En Unity: Window > General > Test Runner > EditMode > Run All.

</details>

## CP042

**MockApi: sesión (5 pruebas)**

* **Tipo:** Unitarias del simulador Unity (NUnit)
* **Requisito:** N/A
* **Descripción del requisito:** Sin requerimiento en la matriz de trazabilidad v3.0: apertura y control de sesiones de práctica (una sesión en curso por estudiante, sesión activa); funcionalidad agregada después del SRS
* **Datos de entrada:** Crear una sesión con y sin casos; crear una segunda con una activa; consultar la sesión activa sin sesión y con sesión.
* **Resultado esperado:** • Crear una sesión devuelve una sesión de prueba en curso con el caso asignado. • Sin casos devuelve vacío (null) y registra un error; una segunda sesión con una activa devuelve null y avisa. • Consultar la sesión activa devuelve la sesión y su caso; si no hay sesión, devuelve null.
* **Ambiente:** Unity 6000.6.2f1, Unity Test Framework (NUnit), Windows. Proyecto SimulacionUnity (rama simulacion, commit df7025d); pruebas en SimulacionUnity/Assets/tests (rama test). Usa MockApi y ApiClient en modo de ejemplo; no requiere backend ni internet.
* **Resultado obtenido:** PASSED (NUnit): 5 de 5
* **Estado:** Aprobada
* **Fecha de ejecución:** 27-11-2026
* **Observaciones:** Ciclo 2 (27-11): mismo resultado que el Ciclo 1 sobre simulacion (8709612). Detalle: D293–D297 de la hoja «Detalle». Sin requerimiento en la matriz de trazabilidad v3.0.

<details>

<summary>Pruebas incluidas</summary>

MockApi: sesión (5 pruebas): • Crear sesion devuelve la sesion de prueba • Crear sesion sin casos devuelve null y registra error • Crear una segunda sesion con una activa devuelve null y avisa • Sesion activa sin sesion devuelve null • Sesion activa devuelve la sesion y su caso

Prueba: MockApiTests (EditMode). En Unity: Window > General > Test Runner > EditMode > Run All.

</details>

## CP043

**MockApi: caso, rutas y errores (4 pruebas)**

* **Tipo:** Unitarias del simulador Unity (NUnit)
* **Requisito:** RF-002.2
* **Descripción del requisito:** \[RF-002.2] El sistema deberá presentar la información médica contextual de caso clínico seleccionado previamente a la toma de decisiones por parte del usuario
* **Datos de entrada:** Pedir el caso 001 y el caso 999 (no existe); responder sin sesión ni caso; pedir una ruta que no existe.
* **Resultado esperado:** • Pedir un caso que existe lo devuelve; pedir uno que no existe devuelve null y avisa. • Responder sin sesión ni caso devuelve null y registra un error. • Una ruta desconocida devuelve null y avisa.
* **Ambiente:** Unity 6000.6.2f1, Unity Test Framework (NUnit), Windows. Proyecto SimulacionUnity (rama simulacion, commit df7025d); pruebas en SimulacionUnity/Assets/tests (rama test). Usa MockApi y ApiClient en modo de ejemplo; no requiere backend ni internet.
* **Resultado obtenido:** PASSED (NUnit): 4 de 4
* **Estado:** Aprobada
* **Fecha de ejecución:** 27-11-2026
* **Observaciones:** Ciclo 2 (27-11): mismo resultado que el Ciclo 1 sobre simulacion (8709612). Detalle: D298–D301 de la hoja «Detalle». Requerimiento asignado por Esteban Negret según la matriz de trazabilidad v3.0; pendiente de confirmar con el equipo.

<details>

<summary>Pruebas incluidas</summary>

MockApi: caso, rutas y errores (4 pruebas): • Caso existente devuelve el caso pedido • Caso inexistente devuelve null y avisa • Responder sin sesion ni caso devuelve null y registra error • Ruta desconocida devuelve null y avisa

Prueba: MockApiTests (EditMode). En Unity: Window > General > Test Runner > EditMode > Run All.

</details>

## CP044

**MockApi: preguntas técnicas y contenido enviado a la interfaz (6 pruebas)**

* **Tipo:** Unitarias del simulador Unity (NUnit)
* **Requisito:** RF-002.2 / RF-005.1
* **Descripción del requisito:** \[RF-002.2] El sistema deberá presentar la información médica contextual de caso clínico seleccionado previamente a la toma de decisiones por parte del usuario \[RF-005.1] El sistema deberá comparar la decisión de detección e interpretación registrada con la respuesta clínica correcta predefinida para el caso clínico
* **Datos de entrada:** El caso 001 como lo recibe la pantalla; respuestas a preguntas técnicas: inexistente, repetida, la diagnóstica y cada opción de la A a la D.
* **Resultado esperado:** • El caso que se envía a la pantalla no revela respuestas (ni respuesta correcta, explicación, hallazgos, retroalimentación ni datos de la IA). • Cada pregunta técnica tiene una sola opción correcta. • Al responder, devuelve el texto correcto y un mensaje según haya acertado o no. • Una pregunta inexistente o diagnóstica devuelve null; una ya respondida devuelve null y avisa.
* **Ambiente:** Unity 6000.6.2f1, Unity Test Framework (NUnit), Windows. Proyecto SimulacionUnity (rama simulacion, commit df7025d); pruebas en SimulacionUnity/Assets/tests (rama test). Usa MockApi y ApiClient en modo de ejemplo; no requiere backend ni internet.
* **Resultado obtenido:** PASSED (NUnit): 6 de 6
* **Estado:** Aprobada
* **Fecha de ejecución:** 27-11-2026
* **Observaciones:** Ciclo 2 (27-11): mismo resultado que el Ciclo 1 sobre simulacion (8709612). Detalle: D302–D307 de la hoja «Detalle». Requerimiento asignado por Esteban Negret según la matriz de trazabilidad v3.0; pendiente de confirmar con el equipo.

<details>

<summary>Pruebas incluidas</summary>

MockApi: preguntas técnicas y contenido enviado a la interfaz (6 pruebas): • El caso enviado a la interfaz no revela respuestas • Pregunta inexistente devuelve null • Pregunta ya respondida devuelve null y avisa • Pregunta diagnostica no se responde como tecnica • Cada pregunta tecnica tiene una sola opcion correcta • La respuesta trae el texto correcto y un mensaje segun el acierto

Prueba: MockApiTests (EditMode). En Unity: Window > General > Test Runner > EditMode > Run All.

</details>

## CP045

**MockApi: decisiones y recomendación de la IA (6 pruebas)**

* **Tipo:** Unitarias del simulador Unity (NUnit)
* **Requisito:** RF-003.1 / RF-004.2 / RF-005.2
* **Descripción del requisito:** \[RF-003.1] El sistema deberá capturar la decisión inicial del usuario sobre el caso evaluado antes de mostrar alguna sugerencia o recomendación del agente tutor \[RF-004.2] El sistema deberá presentar las recomendaciones generadas por el agente tutor únicamente después de que el usuario haya registrado su decisión inicial \[RF-005.2] El sistema deberá registrar y comparar la congruencia entre la decisión final del usuario y la recomendación del agente tutor
* **Datos de entrada:** Enviar la decisión inicial sin y con las 7 respuestas; la final sin decisión inicial; y las 4 decisiones posibles.
* **Resultado esperado:** • La decisión inicial exige las 7 respuestas y la final exige la inicial. • La recomendación de la IA solo existe después de la decisión inicial y trae opción, conducta y texto. • Solo una de las 4 decisiones acierta, y solo una decisión final coincide con la recomendación de la IA. • La recomendación de la API de ejemplo de Unity es siempre incorrecta (a propósito, para la simulación).
* **Ambiente:** Unity 6000.6.2f1, Unity Test Framework (NUnit), Windows. Proyecto SimulacionUnity (rama simulacion, commit df7025d); pruebas en SimulacionUnity/Assets/tests (rama test). Usa MockApi y ApiClient en modo de ejemplo; no requiere backend ni internet.
* **Resultado obtenido:** PASSED (NUnit): 6 de 6
* **Estado:** Aprobada
* **Fecha de ejecución:** 27-11-2026
* **Observaciones:** Ciclo 2 (27-11): mismo resultado que el Ciclo 1 sobre simulacion (8709612). Detalle: D308–D313 de la hoja «Detalle». Requerimiento asignado por Esteban Negret según la matriz de trazabilidad v3.0; pendiente de confirmar con el equipo.

<details>

<summary>Pruebas incluidas</summary>

MockApi: decisiones y recomendación de la IA (6 pruebas): • La decision inicial exige las 7 respuestas • La decision final exige la decision inicial • La recomendacion trae opcion conducta y texto • Solo una decision acierta • Solo una decision final coincide con la recomendacion de la IA • La recomendacion del mock siempre es incorrecta

Prueba: MockApiTests (EditMode). En Unity: Window > General > Test Runner > EditMode > Run All.

</details>

## CP046

**MockApi: retroalimentación y cierre de sesión (4 pruebas)**

* **Tipo:** Unitarias del simulador Unity (NUnit)
* **Requisito:** RF-005.1 / RF-006.1
* **Descripción del requisito:** \[RF-005.1] El sistema deberá comparar la decisión de detección e interpretación registrada con la respuesta clínica correcta predefinida para el caso clínico \[RF-006.1] El sistema deberá calcular, almacenar y mostrar el índice de coincidencia e interacción del usuario frente al agente tutor en cada simulación, identificando el porcentaje de decisiones adaptadas a las recomendaciones de la IA frente a las decisiones propias mantenidas para reportar la evaluación del desempeño humano-IA
* **Datos de entrada:** Pedir la retroalimentación antes y después de la decisión final; cerrar la sesión antes y después de terminar el caso.
* **Resultado esperado:** • La retroalimentación trae hallazgos, texto y el resultado de las 7 preguntas (nota entre 0 y 10); antes de la decisión final devuelve null. • Cerrar la sesión antes de terminar el caso devuelve null y avisa. • Cerrar al terminar devuelve la nota con los aciertos y deja la sesión inactiva.
* **Ambiente:** Unity 6000.6.2f1, Unity Test Framework (NUnit), Windows. Proyecto SimulacionUnity (rama simulacion, commit df7025d); pruebas en SimulacionUnity/Assets/tests (rama test). Usa MockApi y ApiClient en modo de ejemplo; no requiere backend ni internet.
* **Resultado obtenido:** PASSED (NUnit): 4 de 4
* **Estado:** Aprobada
* **Fecha de ejecución:** 27-11-2026
* **Observaciones:** Ciclo 2 (27-11): mismo resultado que el Ciclo 1 sobre simulacion (8709612). Detalle: D314–D317 de la hoja «Detalle». Requerimiento asignado por Esteban Negret según la matriz de trazabilidad v3.0; pendiente de confirmar con el equipo.

<details>

<summary>Pruebas incluidas</summary>

MockApi: retroalimentación y cierre de sesión (4 pruebas): • La retroalimentacion trae hallazgos y resultado de las 7 preguntas • La retroalimentacion antes de la decision final devuelve null • Cerrar antes de terminar el caso devuelve null y avisa • Cerrar devuelve la nota y deja la sesion inactiva

Prueba: MockApiTests (EditMode). En Unity: Window > General > Test Runner > EditMode > Run All.

</details>

## CP047

**MockApi: regla del tutor del backend (1 prueba)**

* **Tipo:** Unitarias del simulador Unity (NUnit)
* **Requisito:** RF-004.1
* **Descripción del requisito:** \[RF-004.1] El sistema deberá almacenar en el catálogo de casos clínicos los parámetros de las respuestas del agente tutor, incluyendo respuesta correctas e incorrectas preconfiguradas para la simulación
* **Datos de entrada:** La recomendación de la IA de ejemplo para las 4 decisiones iniciales posibles.
* **Resultado esperado:** • La IA de ejemplo de Unity debe seguir la misma regla que el tutor del backend: si el estudiante acertó, defiende la opción incorrecta fija; si falló, recomienda la correcta.
* **Ambiente:** Unity 6000.6.2f1, Unity Test Framework (NUnit), Windows. Proyecto SimulacionUnity (rama simulacion, commit df7025d); pruebas en SimulacionUnity/Assets/tests (rama test). Usa MockApi y ApiClient en modo de ejemplo; no requiere backend ni internet.
* **Resultado obtenido:** IGNORED (\[Ignore] de NUnit): no se ejecutó
* **Estado:** Ignorada: pendiente de integración
* **Fecha de ejecución:** 27-11-2026
* **Observaciones:** Pendiente hasta que el mock se integre con el backend real. El mock aún devuelve siempre la recomendación incorrecta fija. Ciclo 2 (27-11): mismo resultado que el Ciclo 1 sobre simulacion (8709612). Detalle: D318 de la hoja «Detalle». Requerimiento asignado por Esteban Negret según la matriz de trazabilidad v3.0; pendiente de confirmar con el equipo.

<details>

<summary>Pruebas incluidas</summary>

MockApi: regla del tutor del backend (1 prueba): • La IA del mock sigue la regla del tutor del backend

Prueba: MockApiTests (EditMode). En Unity: Window > General > Test Runner > EditMode > Run All.

</details>

## CP048

**Cliente de la API (ApiClient) (7 pruebas)**

* **Tipo:** Unitarias del simulador Unity (NUnit)
* **Requisito:** RNF-007.1
* **Descripción del requisito:** \[RNF-007.1] El sistema y el agente tutor deberán comunicarse mediante una API, de forma que al realizar una actualización en el agente no se verá afectada la interfaz web
* **Datos de entrada:** Pedir un caso y una ruta sin datos; crear una sesión con y sin casos; consultar la sesión activa con y sin sesión; guardar un token.
* **Resultado esperado:** • Pedir un caso entrega el caso; pedir una ruta sin datos avisa del fallo (Fail). • Crear una sesión entrega la sesión; sin casos avisa del fallo. • Consultar la sesión activa entrega los datos si existe; si no, avisa con «Sin datos para esta ruta» (así GameManager sabe que debe crear una). • Guardar el token no produce errores.
* **Ambiente:** Unity 6000.6.2f1, Unity Test Framework (NUnit), Windows. Proyecto SimulacionUnity (rama simulacion, commit df7025d); pruebas en SimulacionUnity/Assets/tests (rama test). Usa MockApi y ApiClient en modo de ejemplo; no requiere backend ni internet.
* **Resultado obtenido:** PASSED (NUnit): 7 de 7
* **Estado:** Aprobada
* **Fecha de ejecución:** 27-11-2026
* **Observaciones:** Ciclo 2 (27-11): mismo resultado que el Ciclo 1 sobre simulacion (8709612). Detalle: D319–D325 de la hoja «Detalle». Requerimiento asignado por Esteban Negret según la matriz de trazabilidad v3.0; pendiente de confirmar con el equipo.

<details>

<summary>Pruebas incluidas</summary>

Cliente de la API (ApiClient) (7 pruebas): • Get entrega el caso pedido • Get de una ruta sin datos llama a Fail • Post de sesiones entrega la sesion • Post de sesiones sin casos llama a Fail • Get de sesion activa sin sesion llama a Fail • Get de sesion activa con sesion entrega los datos • SetToken acepta un token sin lanzar excepcion

Prueba: ApiClientTests (PlayMode). En Unity: Window > General > Test Runner > PlayMode > Run All.

</details>

## CP049

**GameManager: flujo de fases y envíos (7 pruebas)**

* **Tipo:** Unitarias del simulador Unity (NUnit)
* **Requisito:** RF-003.1 / RF-004.2 / RF-004.3
* **Descripción del requisito:** \[RF-003.1] El sistema deberá capturar la decisión inicial del usuario sobre el caso evaluado antes de mostrar alguna sugerencia o recomendación del agente tutor \[RF-004.2] El sistema deberá presentar las recomendaciones generadas por el agente tutor únicamente después de que el usuario haya registrado su decisión inicial \[RF-004.3] El sistema deberá consultar al usuario la confirmación o modificación de su decisión posteriormente a haber visualizado la recomendación del agente tutor
* **Datos de entrada:** Recorrer un caso completo (sesión, 7 preguntas, decisión inicial, recomendación, decisión final y resultado); enviar dos veces; opción vacía; enviar antes de cargar el caso; pulsar Siguiente fuera de la retroalimentación; enviar en una fase equivocada.
* **Resultado esperado:** • La simulación recorre las fases en orden: 7 preguntas con su retroalimentación, la decisión inicial, la final y el resultado, sin errores. • El resultado llega a la pantalla con hallazgos y retroalimentación. • Se ignoran un doble envío, una opción vacía, un envío antes de cargar el caso y pulsar Siguiente fuera de la retroalimentación. • Un envío en la fase incorrecta no bloquea los envíos siguientes.
* **Ambiente:** Unity 6000.6.2f1, Unity Test Framework (NUnit), Windows. Proyecto SimulacionUnity (rama simulacion, commit df7025d); pruebas en SimulacionUnity/Assets/tests (rama test). Usa MockApi y ApiClient en modo de ejemplo; no requiere backend ni internet.
* **Resultado obtenido:** PASSED (NUnit): 7 de 7
* **Estado:** Aprobada
* **Fecha de ejecución:** 27-11-2026
* **Observaciones:** Incluye la prueba que fallaba en la versión anterior (envío en fase incorrecta bloqueaba los envíos siguientes): en SimulacionUnity el defecto ya está corregido. Ciclo 2 (27-11): mismo resultado que el Ciclo 1 sobre simulacion (8709612). Detalle: D326–D332 de la hoja «Detalle». Requerimiento asignado por Esteban Negret según la matriz de trazabilidad v3.0; pendiente de confirmar con el equipo.

<details>

<summary>Pruebas incluidas</summary>

GameManager: flujo de fases y envíos (7 pruebas): • Flujo completo recorre las fases en orden • El resultado llega a la interfaz con hallazgos y retroalimentacion • Un doble envio se ignora • Una opcion vacia se ignora • Enviar una opcion antes de cargar el caso no hace nada • Siguiente fuera de la retroalimentacion no hace nada • Enviar en una fase incorrecta no bloquea los envios siguientes

Prueba: GameManagerFlowTests (PlayMode). En Unity: Window > General > Test Runner > PlayMode > Run All.

</details>

## CP050

**GameManager: errores y cierre de la simulación (4 pruebas)**

* **Tipo:** Unitarias del simulador Unity (NUnit)
* **Requisito:** RF-003.1 / RF-006.1
* **Descripción del requisito:** \[RF-003.1] El sistema deberá capturar la decisión inicial del usuario sobre el caso evaluado antes de mostrar alguna sugerencia o recomendación del agente tutor \[RF-006.1] El sistema deberá calcular, almacenar y mostrar el índice de coincidencia e interacción del usuario frente al agente tutor en cada simulación, identificando el porcentaje de decisiones adaptadas a las recomendaciones de la IA frente a las decisiones propias mantenidas para reportar la evaluación del desempeño humano-IA
* **Datos de entrada:** Un caso que no existe; un caso que no es de la sesión actual; pulsar Terminar desde el resultado y desde otra fase.
* **Resultado esperado:** • Si el caso no existe o no es de la sesión actual, el juego pasa a la fase de Error con su mensaje. • Terminar desde el resultado cierra la sesión y avisa que la simulación finalizó. • Terminar desde otra fase no hace nada.
* **Ambiente:** Unity 6000.6.2f1, Unity Test Framework (NUnit), Windows. Proyecto SimulacionUnity (rama simulacion, commit df7025d); pruebas en SimulacionUnity/Assets/tests (rama test). Usa MockApi y ApiClient en modo de ejemplo; no requiere backend ni internet.
* **Resultado obtenido:** PASSED (NUnit): 4 de 4
* **Estado:** Aprobada
* **Fecha de ejecución:** 27-11-2026
* **Observaciones:** Ciclo 2 (27-11): mismo resultado que el Ciclo 1 sobre simulacion (8709612). Detalle: D333–D336 de la hoja «Detalle». Requerimiento asignado por Esteban Negret según la matriz de trazabilidad v3.0; pendiente de confirmar con el equipo.

<details>

<summary>Pruebas incluidas</summary>

GameManager: errores y cierre de la simulación (4 pruebas): • Un caso inexistente lleva a la fase Error • Un caso que no es de la sesion actual lleva a la fase Error • Terminar cierra la sesion y avisa que la simulacion finalizo • Terminar fuera del resultado no hace nada

Prueba: GameManagerFlowTests (PlayMode). En Unity: Window > General > Test Runner > PlayMode > Run All.

</details>

## CP051

**GameManager: recuperar una sesión activa (1 prueba)**

* **Tipo:** Unitarias del simulador Unity (NUnit)
* **Requisito:** N/A
* **Descripción del requisito:** Sin requerimiento en la matriz de trazabilidad v3.0: apertura y control de sesiones de práctica (una sesión en curso por estudiante, sesión activa); funcionalidad agregada después del SRS
* **Datos de entrada:** Recargar el juego con una sesión activa y una pregunta ya respondida.
* **Resultado esperado:** • Al recargar con una sesión activa y una pregunta ya respondida, el juego consulta el progreso y continúa en la pregunta 2.
* **Ambiente:** Unity 6000.6.2f1, Unity Test Framework (NUnit), Windows. Proyecto SimulacionUnity (rama simulacion, commit df7025d); pruebas en SimulacionUnity/Assets/tests (rama test). Usa MockApi y ApiClient en modo de ejemplo; no requiere backend ni internet.
* **Resultado obtenido:** IGNORED (\[Ignore] de NUnit): no se ejecutó
* **Estado:** Ignorada: pendiente de integración
* **Fecha de ejecución:** 27-11-2026
* **Observaciones:** Pendiente: MockApi no implementa GET .../progreso. Se activa al probar contra el backend real o cuando el mock la implemente. Ciclo 2 (27-11): mismo resultado que el Ciclo 1 sobre simulacion (8709612). Detalle: D337 de la hoja «Detalle». Sin requerimiento en la matriz de trazabilidad v3.0.

<details>

<summary>Pruebas incluidas</summary>

GameManager: recuperar una sesión activa (1 prueba): • Recuperar una sesion activa continua en la siguiente pregunta

Prueba: GameManagerFlowTests (PlayMode). En Unity: Window > General > Test Runner > PlayMode > Run All.

</details>

## CP052

**Historial de análisis (HistorialManager) (11 pruebas)**

* **Tipo:** Unitarias del simulador Unity (NUnit)
* **Requisito:** RF-006.1 / RF-006.2
* **Descripción del requisito:** \[RF-006.1] El sistema deberá calcular, almacenar y mostrar el índice de coincidencia e interacción del usuario frente al agente tutor en cada simulación, identificando el porcentaje de decisiones adaptadas a las recomendaciones de la IA frente a las decisiones propias mantenidas para reportar la evaluación del desempeño humano-IA \[RF-006.2] El sistema deberá proporcionar una intefraz de consulta que permita al usuario revisar el historial de casos clínicos evaluados, las decisiones tomadas, las recomendaciones emitidas por el agente tutor y la retroalimentación correspondiente
* **Datos de entrada:** Iniciar un análisis; registrar respuesta, decisión inicial con la recomendación de la IA y resultado final; guardar dos veces; guardar y volver a abrir; pedir uno fuera de rango; un archivo dañado; y sin análisis activo.
* **Resultado esperado:** • Al iniciar un análisis se guardan el caso, el título y la fecha; se registran respuestas, decisiones, recomendación de la IA y resultado con todos sus datos. • El historial acumula un análisis por caso; guardar dos veces el mismo no lo duplica y al volver a abrir se recupera. • Pedir un análisis fuera de rango devuelve null; pedir el historial entrega una copia. • Sin análisis activo no registra ni falla; un archivo dañado se ignora y se registra el error.
* **Ambiente:** Unity 6000.6.2f1, Unity Test Framework (NUnit), Windows. Proyecto SimulacionUnity (rama simulacion, commit df7025d); pruebas en SimulacionUnity/Assets/tests (rama test). Usa MockApi y ApiClient en modo de ejemplo; no requiere backend ni internet.
* **Resultado obtenido:** PASSED (NUnit): 11 de 11
* **Estado:** Aprobada
* **Fecha de ejecución:** 27-11-2026
* **Observaciones:** Ciclo 2 (27-11): mismo resultado que el Ciclo 1 sobre simulacion (8709612). Detalle: D338–D348 de la hoja «Detalle». Requerimiento asignado por Esteban Negret según la matriz de trazabilidad v3.0; pendiente de confirmar con el equipo.

<details>

<summary>Pruebas incluidas</summary>

Historial de análisis (HistorialManager) (11 pruebas): • IniciarAnalisis crea el analisis con caso titulo y fecha • RegistrarRespuesta agrega la respuesta con todos sus datos • RegistrarDecisionInicial guarda la decision y la recomendacion de la IA • RegistrarResultadoFinal copia los campos del resultado • El historial acumula un analisis por cada caso • Guardar dos veces el mismo analisis no lo duplica • Guardar y volver a abrir recupera el analisis • ObtenerAnalisis fuera de rango devuelve null • ObtenerHistorial devuelve una copia • Sin analisis activo no registra no guarda y no falla • Un archivo corrupto se ignora y se registra el error

Prueba: HistorialManagerTests (PlayMode). En Unity: Window > General > Test Runner > PlayMode > Run All.

</details>

## CP053

**Progreso de la sesión (GET /sesiones/{id\_sesion}/casos/{id\_caso}/progreso) (15 pruebas)**

* **Tipo:** Unitarias y de API (backend, pytest)
* **Requisito:** N/A
* **Descripción del requisito:** Sin requerimiento en la matriz de trazabilidad v3.0: apertura y control de sesiones de práctica (una sesión en curso por estudiante, sesión activa); funcionalidad agregada después del SRS
* **Datos de entrada:** Se consulta el progreso: sin respuestas; con 3; con respuestas en desorden; saltando una; con las 7; con decisión inicial y con ambas decisiones; con respuestas de otra sesión o de otro caso; con sesión inexistente, ajena o cerrada; con un caso que no está en la sesión; y como docente.
* **Resultado esperado:** • Devuelve el avance del estudiante en el caso: preguntas respondidas, cuál es la siguiente y si ya guardó la decisión inicial y la final (con su contenido). • Sin respuestas empieza en la pregunta 1; tras 3 respuestas sigue la 4; con las 7 ya no hay siguiente. • Las respondidas salen ordenadas aunque se contesten en desorden; si se saltó una, la siguiente es la que falta. • Solo cuenta lo de esa sesión y ese caso, y nunca revela respuestas correctas ni datos de la IA. • Errores: sesión inexistente, 404 (no encontrado); sesión de otro estudiante, ya cerrada o usuario docente, 403 (sin permiso); caso que no pertenece a la sesión, 422 (datos inválidos).
* **Ambiente:** Python 3.11.9, pytest 9.2.0, Windows. Repo MammoSim/MammoSim, rama test (carpeta tests/ de la raíz; usa la FakeDb de backend/tests/conftest.py), sobre develop (commit d665148, con el cambio de contrato de Luigi y los endpoints nuevos de Marlin). No requiere Firebase ni internet.
* **Resultado obtenido:** PASSED (pytest): 15 de 15
* **Estado:** Aprobada
* **Fecha de ejecución:** 26-11-2026
* **Observaciones:** Endpoint nuevo de Luigi (commit d1adedb) para que Unity retome una sesión activa. Archivo renombrado de tests/test\_progreso.py a tests/test\_progreso\_contrato.py porque coincidía con backend/tests/test\_progreso.py y pytest no podía correr ambas carpetas juntas. Sin requerimiento en la matriz de trazabilidad v3.0. Detalle: D349–D363 de la hoja «Detalle».

<details>

<summary>Pruebas incluidas</summary>

Progreso de la sesión (GET /sesiones/{id\_sesion}/casos/{id\_caso}/progreso) (15 pruebas): • Sin respuestas empieza en la pregunta 1 • Tras tres respuestas sigue la cuarta • Las preguntas respondidas salen ordenadas aunque se respondan desordenadas • La primera pregunta pendiente es la que falta si se salto una • Con las 7 respondidas ya no hay siguiente pregunta • Tras la decision inicial la devuelve y la final sigue pendiente • Tras la decision final devuelve las dos • Solo cuenta las respuestas de esa sesion y ese caso • Trae exactamente los campos que unity espera • Nunca revela respuestas ni la ia • Una sesion inexistente da 404 • Una sesion de otro estudiante da 403 • Una sesion que ya no esta en curso da 403 • Un caso que no esta en la sesion da 422 • Un docente no puede consultar el progreso

Comando: python -m pytest tests/test\_progreso\_contrato.py -v

</details>

## CP054

**Formato del caso para Unity (caso\_para\_resolver con 8 preguntas) (9 pruebas)**

* **Tipo:** Unitarias y de API (backend, pytest)
* **Requisito:** RF-002.2
* **Descripción del requisito:** \[RF-002.2] El sistema deberá presentar la información médica contextual de caso clínico seleccionado previamente a la toma de decisiones por parte del usuario
* **Datos de entrada:** Los 7 casos clínicos convertidos al formato de Unity y comparados con el caso original.
* **Resultado esperado:** • El caso que recibe Unity trae 8 preguntas ordenadas del 1 al 8: las 7 primeras técnicas, con opciones A, B, C y D en orden y con su texto, y la 8 diagnóstica, con el enunciado y las 4 opciones de decisión. • Cada pregunta trae solo número, tipo, enunciado y opciones (lista de id y texto). • La conversión no modifica el caso original.
* **Ambiente:** Python 3.11.9, pytest 9.2.0, Windows. Repo MammoSim/MammoSim, rama test (carpeta tests/ de la raíz; usa la FakeDb de backend/tests/conftest.py), sobre develop (commit d665148, con el cambio de contrato de Luigi y los endpoints nuevos de Marlin). No requiere Firebase ni internet.
* **Resultado obtenido:** PASSED (pytest): 9 de 9
* **Estado:** Aprobada
* **Fecha de ejecución:** 26-11-2026
* **Observaciones:** Formato que Luigi adaptó a lo que espera Unity (CaseDtoAdapter). Detalle: D364–D372 de la hoja «Detalle».

<details>

<summary>Pruebas incluidas</summary>

Formato del caso para Unity (caso\_para\_resolver con 8 preguntas) (9 pruebas): • Entrega 8 preguntas ordenadas del 1 al 8 • Las 7 primeras son tecnicas y la 8 es diagnostica • Cada pregunta trae solo numero tipo enunciado y opciones • Las opciones son una lista de id y texto • Las tecnicas tienen las opciones A B C D en orden • La tecnica conserva el texto de cada opcion • La pregunta 8 usa el enunciado y las opciones de la decision • Las cuatro decisiones posibles estan en la pregunta 8 • No modifica el caso original

Comando: python -m pytest tests/test\_caso\_formato\_unity.py -v

</details>

## CP055

**Progreso de la sesión: pruebas de Marlin (backend/tests) (10 pruebas)**

* **Tipo:** Unitarias y de API (backend, pytest)
* **Requisito:** N/A
* **Descripción del requisito:** Sin requerimiento en la matriz de trazabilidad v3.0: apertura y control de sesiones de práctica (una sesión en curso por estudiante, sesión activa); funcionalidad agregada después del SRS
* **Datos de entrada:** Se consulta el progreso sin nada contestado, tras dos respuestas, con las 7 respondidas y con decisiones guardadas; con sesión inexistente, de otro estudiante o completada; como docente; y con un caso que no está en la sesión.
* **Resultado esperado:** • El progreso de la sesión empieza en la pregunta 1, avanza a medida que se responde y con las 7 respondidas ya no hay siguiente pregunta. • Refleja las decisiones guardadas y no revela aciertos ni respuestas correctas. • Errores: sesión inexistente, 404 (no encontrado); sesión de otro estudiante, ya completada o usuario docente, 403 (sin permiso); caso que no está en la sesión, 422 (datos inválidos).
* **Ambiente:** Python 3.11.9, pytest 9.2.0, Windows. Repo MammoSim/MammoSim, rama test (carpeta tests/ de la raíz; usa la FakeDb de backend/tests/conftest.py), sobre develop (commit d665148, con el cambio de contrato de Luigi y los endpoints nuevos de Marlin). No requiere Firebase ni internet.
* **Resultado obtenido:** PASSED (pytest): 10 de 10
* **Estado:** Aprobada
* **Fecha de ejecución:** 26-11-2026
* **Observaciones:** Pruebas de Marlin Pérez Huertas (PR #15). Sin requerimiento en la matriz de trazabilidad v3.0. Detalle: D373–D382 de la hoja «Detalle».

<details>

<summary>Pruebas incluidas</summary>

Progreso de la sesión: pruebas de Marlin (backend/tests) (10 pruebas): • Sin nada contestado empieza en la pregunta 1 • Tras contestar dos sigue en la 3 • Con las 7 contestadas ya no hay siguiente pregunta • Refleja las decisiones guardadas • No revela aciertos ni respuestas correctas • Sesion que no existe da 404 • Sesion de otro estudiante da 403 • Sesion completada da 403 • Un docente no puede ver el progreso • Caso que no esta en la sesion da 422

Comando: python -m pytest backend/tests -v (archivos: test\_progreso.py)

</details>

## CP056

**Autenticación: no registra el texto del error (1 prueba)**

* **Tipo:** Unitarias y de API (backend, pytest)
* **Requisito:** N/A
* **Descripción del requisito:** Sin requerimiento en la matriz de trazabilidad v3.0: reglas generales de la API (endpoints, autenticación por token, roles, validación del cuerpo y configuración CORS)
* **Datos de entrada:** Se envía un token inválido y se revisan los registros del servidor.
* **Resultado esperado:** • El texto del error de autenticación no queda escrito en los registros del servidor.
* **Ambiente:** Python 3.11.9, pytest 9.2.0, Windows. Repo MammoSim/MammoSim, rama test (carpeta tests/ de la raíz; usa la FakeDb de backend/tests/conftest.py), sobre develop (commit d665148, con el cambio de contrato de Luigi y los endpoints nuevos de Marlin). No requiere Firebase ni internet.
* **Resultado obtenido:** PASSED (pytest): 1 de 1
* **Estado:** Aprobada
* **Fecha de ejecución:** 26-11-2026
* **Observaciones:** Prueba de Marlin Pérez Huertas (PR #15), ubicada en el archivo test\_progreso.py. Sin requerimiento en la matriz de trazabilidad v3.0. Detalle: D383 de la hoja «Detalle».

<details>

<summary>Pruebas incluidas</summary>

Autenticación: no registra el texto del error (1 prueba): • Auth no deja el texto del error en los registros

Comando: python -m pytest backend/tests -v (archivos: test\_progreso.py)

</details>

## CP057

**Detalle de una sesión completada (GET /sesiones/{id\_sesion}/detalle) (8 pruebas)**

* **Tipo:** Unitarias y de API (backend, pytest)
* **Requisito:** RF-007.1
* **Descripción del requisito:** \[RF-007.1] El sistema podrá proporcionar un resumen visual del desempeño del usuario en los casos evaluados
* **Datos de entrada:** Se pide el detalle de una sesión completada, de una en curso, de otro estudiante, de una inexistente y como docente.
* **Resultado esperado:** • El estudiante recibe el repaso completo de una sesión completada: lo que eligió y lo correcto, las decisiones con la recomendación del tutor y la nota de cada caso. • Si la sesión sigue en curso, 409 (conflicto con el estado actual) y no se adelantan respuestas. • Sesión de otro estudiante o usuario docente, 403 (sin permiso); sesión inexistente, 404 (no encontrado).
* **Ambiente:** Python 3.11.9, pytest 9.2.0, Windows. Repo MammoSim/MammoSim, rama test (carpeta tests/ de la raíz; usa la FakeDb de backend/tests/conftest.py), sobre develop (commit d665148, con el cambio de contrato de Luigi y los endpoints nuevos de Marlin). No requiere Firebase ni internet.
* **Resultado obtenido:** PASSED (pytest): 8 de 8
* **Estado:** Aprobada
* **Fecha de ejecución:** 26-11-2026
* **Observaciones:** Endpoint nuevo de Marlin Pérez Huertas (PR #16) para repasar una sesión completada. Requerimiento asignado por Esteban Negret (consultar el resultado de la sesión); pendiente de confirmar con el equipo. Detalle: D384–D391 de la hoja «Detalle».

<details>

<summary>Pruebas incluidas</summary>

Detalle de una sesión completada (GET /sesiones/{id\_sesion}/detalle) (8 pruebas): • Devuelve el repaso completo • Marca lo elegido y lo correcto • Decisiones y recomendacion del tutor • La nota del caso es la de la formula • Sesion en curso da 409 y no adelanta respuestas • Sesion de otro estudiante da 403 • Sesion que no existe da 404 • Un docente no puede usarlo

Comando: python -m pytest backend/tests -v (archivos: test\_detalle\_sesion.py)

</details>

## CP058

**Vista del docente: repaso completo de la sesión (2 pruebas)**

* **Tipo:** Unitarias y de API (backend, pytest)
* **Requisito:** RF-006.2
* **Descripción del requisito:** \[RF-006.2] El sistema deberá proporcionar una intefraz de consulta que permita al usuario revisar el historial de casos clínicos evaluados, las decisiones tomadas, las recomendaciones emitidas por el agente tutor y la retroalimentación correspondiente
* **Datos de entrada:** El docente pide el repaso de una sesión completada de su curso, de una en curso y de otro curso.
* **Resultado esperado:** • El docente ve el repaso completo de una sesión completada de su curso. • En una sesión en curso no se adelantan explicaciones ni hallazgos. • Solo puede ver el repaso de las sesiones de su propio curso.
* **Ambiente:** Python 3.11.9, pytest 9.2.0, Windows. Repo MammoSim/MammoSim, rama test (carpeta tests/ de la raíz; usa la FakeDb de backend/tests/conftest.py), sobre develop (commit d665148, con el cambio de contrato de Luigi y los endpoints nuevos de Marlin). No requiere Firebase ni internet.
* **Resultado obtenido:** PASSED (pytest): 2 de 2
* **Estado:** Aprobada
* **Fecha de ejecución:** 26-11-2026
* **Observaciones:** Pruebas nuevas de Marlin Pérez Huertas (PR #17). Detalle: D392–D393 de la hoja «Detalle».

<details>

<summary>Pruebas incluidas</summary>

Vista del docente: repaso completo de la sesión (2 pruebas): • Sesion completada trae el repaso completo • El repaso del docente solo es de su curso

Comando: python -m pytest backend/tests -v (archivos: test\_vista\_docente.py)

</details>

## CP059

**Seguridad: rutas protegidas sin token (pytest) (24 pruebas)**

* **Tipo:** Seguridad (pytest)
* **Requisito:** N/A
* **Descripción del requisito:** Sin requerimiento en la matriz de trazabilidad v3.0: reglas generales de la API (endpoints, autenticación por token, roles, validación del cuerpo y configuración CORS)
* **Datos de entrada:** Las 23 rutas del esquema OpenAPI llamadas sin encabezado Authorization; comprobación de que existen al menos 22 rutas protegidas
* **Resultado esperado:** Todas las rutas responden 401 sin token
* **Ambiente:** Python 3.11.9, pytest, FastAPI TestClient con FakeDb (sin Firebase ni internet). Rama test, carpeta tests/seguridad. Comando: python -m pytest tests/seguridad -v
* **Resultado obtenido:** PASSED (pytest): 24 de 24
* **Estado:** Aprobada
* **Fecha de ejecución:** 27-11-2026
* **Observaciones:** Prueba no funcional (seguridad). Sin requerimiento de seguridad en la matriz v3.0.

<details>

<summary>Pruebas incluidas</summary>

Seguridad: rutas protegidas sin token (pytest) (24 pruebas)

</details>

## CP060

**Seguridad: token inválido o manipulado (pytest) (23 pruebas)**

* **Tipo:** Seguridad (pytest)
* **Requisito:** N/A
* **Descripción del requisito:** Sin requerimiento en la matriz de trazabilidad v3.0: reglas generales de la API (endpoints, autenticación por token, roles, validación del cuerpo y configuración CORS)
* **Datos de entrada:** Las 23 rutas con un token manipulado (Bearer abc.def.ghi) y verificación del token fallando
* **Resultado esperado:** Todas responden 401 y no devuelven el token en la respuesta
* **Ambiente:** Python 3.11.9, pytest, FastAPI TestClient con FakeDb (sin Firebase ni internet). Rama test, carpeta tests/seguridad. Comando: python -m pytest tests/seguridad -v
* **Resultado obtenido:** PASSED (pytest): 23 de 23
* **Estado:** Aprobada
* **Fecha de ejecución:** 27-11-2026
* **Observaciones:** Prueba no funcional (seguridad). Sin requerimiento en la matriz de trazabilidad v3.0.

<details>

<summary>Pruebas incluidas</summary>

Seguridad: token inválido o manipulado (pytest) (23 pruebas)

</details>

## CP061

**Seguridad: identificadores maliciosos en la URL (pytest) (35 pruebas)**

* **Tipo:** Seguridad (pytest)
* **Requisito:** N/A
* **Descripción del requisito:** Sin requerimiento en la matriz de trazabilidad v3.0: reglas generales de la API (endpoints, autenticación por token, roles, validación del cuerpo y configuración CORS)
* **Datos de entrada:** IDs con ../, comillas, script, %00 y 3000 caracteres en 5 rutas con parámetro
* **Resultado esperado:** Nunca responde 500 ni 200; la API rechaza el identificador
* **Ambiente:** Python 3.11.9, pytest, FastAPI TestClient con FakeDb (sin Firebase ni internet). Rama test, carpeta tests/seguridad. Comando: python -m pytest tests/seguridad -v
* **Resultado obtenido:** PASSED (pytest): 35 de 35
* **Estado:** Aprobada
* **Fecha de ejecución:** 27-11-2026
* **Observaciones:** Prueba no funcional (seguridad). Sin requerimiento en la matriz de trazabilidad v3.0.

<details>

<summary>Pruebas incluidas</summary>

Seguridad: identificadores maliciosos en la URL (pytest) (35 pruebas)

</details>

## CP062

**Seguridad: cuerpos de solicitud extraños (pytest) (52 pruebas)**

* **Tipo:** Seguridad (pytest)
* **Requisito:** N/A
* **Descripción del requisito:** Sin requerimiento en la matriz de trazabilidad v3.0: reglas generales de la API (endpoints, autenticación por token, roles, validación del cuerpo y configuración CORS)
* **Datos de entrada:** Cuerpos nulos, de tipo erróneo, de 100.000 caracteres, con SQL, script y números enormes en las rutas POST y con los 2 roles; JSON mal formado
* **Resultado esperado:** Nunca responde 500; el JSON mal formado devuelve 422
* **Ambiente:** Python 3.11.9, pytest, FastAPI TestClient con FakeDb (sin Firebase ni internet). Rama test, carpeta tests/seguridad. Comando: python -m pytest tests/seguridad -v
* **Resultado obtenido:** PASSED (pytest): 52 de 52
* **Estado:** Aprobada
* **Fecha de ejecución:** 27-11-2026
* **Observaciones:** Prueba no funcional (seguridad): 48 pruebas de cuerpos extraños y 4 de JSON mal formado. Sin requerimiento en la matriz de trazabilidad v3.0.

<details>

<summary>Pruebas incluidas</summary>

Seguridad: cuerpos de solicitud extraños (pytest) (52 pruebas)

</details>

## CP063

**Seguridad: métodos, errores, CORS, perfil y documentación (pytest) (10 pruebas)**

* **Tipo:** Seguridad (pytest)
* **Requisito:** N/A
* **Descripción del requisito:** Sin requerimiento en la matriz de trazabilidad v3.0: reglas generales de la API (endpoints, autenticación por token, roles, validación del cuerpo y configuración CORS)
* **Datos de entrada:** Métodos no permitidos (PUT, DELETE, PATCH); un 404; origen CORS desconocido y el del frontend; perfil de otro usuario; /docs
* **Resultado esperado:** Métodos no permitidos 405; un 404 no filtra Traceback ni rutas internas; CORS rechaza el origen desconocido y permite el del frontend; el perfil no expone datos ajenos
* **Ambiente:** Python 3.11.9, pytest, FastAPI TestClient con FakeDb (sin Firebase ni internet). Rama test, carpeta tests/seguridad. Comando: python -m pytest tests/seguridad -v
* **Resultado obtenido:** PASSED (pytest): 10 de 10
* **Estado:** Aprobada
* **Fecha de ejecución:** 27-11-2026
* **Observaciones:** Prueba no funcional (seguridad): 5 de métodos, 1 de 404, 2 de CORS, 1 de perfil y 1 informativa (/docs y /openapi.json son públicos). Sin requerimiento en la matriz de trazabilidad v3.0.

<details>

<summary>Pruebas incluidas</summary>

Seguridad: métodos, errores, CORS, perfil y documentación (pytest) (10 pruebas)

</details>

## CP064

**Seguridad: encabezado X-Content-Type-Options (pytest) (1 prueba)**

* **Tipo:** Seguridad (pytest)
* **Requisito:** N/A
* **Descripción del requisito:** Sin requerimiento en la matriz de trazabilidad v3.0: reglas generales de la API (endpoints, autenticación por token, roles, validación del cuerpo y configuración CORS)
* **Datos de entrada:** Cualquier respuesta de la API
* **Resultado esperado:** Incluye el encabezado X-Content-Type-Options: nosniff
* **Ambiente:** Python 3.11.9, pytest, FastAPI TestClient con FakeDb (sin Firebase ni internet). Rama test, carpeta tests/seguridad. Comando: python -m pytest tests/seguridad -v
* **Resultado obtenido:** XFAIL (defecto confirmado): la API no envía el encabezado X-Content-Type-Options: nosniff
* **Estado:** Fallida: defecto encontrado
* **Fecha de ejecución:** 27-11-2026
* **Observaciones:** Defecto de riesgo bajo; se corrige con un middleware. La prueba está marcada xfail(strict) y pasará a fallar sola cuando se corrija, para quitar la marca. Sin requerimiento en la matriz de trazabilidad v3.0.

<details>

<summary>Pruebas incluidas</summary>

Seguridad: encabezado X-Content-Type-Options (pytest) (1 prueba)

</details>

## CP065

**Seguridad: escaneo activo con OWASP ZAP (1 prueba)**

* **Tipo:** Seguridad (OWASP ZAP)
* **Requisito:** N/A
* **Descripción del requisito:** Sin requerimiento en la matriz de trazabilidad v3.0: reglas generales de la API (endpoints, autenticación por token, roles, validación del cuerpo y configuración CORS)
* **Datos de entrada:** Definición OpenAPI de la API (24 endpoints) importada en ZAP y escaneo activo con token de prueba
* **Resultado esperado:** Cero alertas de riesgo alto o medio
* **Ambiente:** OWASP ZAP 2.17.0, escaneo activo sobre la definición OpenAPI de la API local (24 endpoints). Reporte: tests/seguridad/reporte\_zap\_2026-11-27.html
* **Resultado obtenido:** 4.342 solicitudes: 0 alto, 0 medio, 1 bajo (X-Content-Type-Options ausente)
* **Estado:** Aprobada
* **Fecha de ejecución:** 27-11-2026
* **Observaciones:** Hallazgos: bajo (nosniff), informativo (/docs y /openapi.json públicos) y sin límite de solicitudes (rate limiting). Pruebas hechas sobre la API local, no sobre producción. Sin requerimiento en la matriz de trazabilidad v3.0.

<details>

<summary>Pruebas incluidas</summary>

Seguridad: escaneo activo con OWASP ZAP (1 prueba)

</details>

## CP066

**Rendimiento: 10 usuarios simultáneos (Locust) (1 prueba)**

* **Tipo:** Rendimiento, carga y estrés (Locust)
* **Requisito:** RNF-006.1
* **Descripción del requisito:** \[RNF-006.1] El sistema deberá estar disponible durante las pruebas y el muestreo a los estudiantes
* **Datos de entrada:** 10 usuarios virtuales durante 40 s
* **Resultado esperado:** Sin fallos en ninguna petición
* **Ambiente:** Locust 2.47.0 contra la API FastAPI (develop, commit d665148) en un solo proceso uvicorn local con FakeDb; sin Firebase ni red. Usuario virtual: estudiante con sesión en curso, espera de 0,5 a 1,5 s; solo lecturas (GET /casos, /casos/{id}, /usuarios/me, /sesiones/mias, /salud). Archivos en tests/rendimiento.
* **Resultado obtenido:** 400 peticiones, 0 fallos; media 3,8 ms, p95 6 ms, p99 13 ms, máx. 23 ms; 10 peticiones/s
* **Estado:** Aprobada
* **Fecha de ejecución:** 26-11-2026
* **Observaciones:** Medido con datos simulados (FakeDb): mide el código de la API, no Firestore ni el servidor desplegado. Requerimiento asignado por Esteban Negret según la matriz de trazabilidad v3.0; pendiente de confirmar con el equipo.

<details>

<summary>Pruebas incluidas</summary>

Rendimiento: 10 usuarios simultáneos (Locust) (1 prueba)

</details>

## CP067

**Carga: 50 usuarios simultáneos (Locust) (1 prueba)**

* **Tipo:** Rendimiento, carga y estrés (Locust)
* **Requisito:** RNF-006.1
* **Descripción del requisito:** \[RNF-006.1] El sistema deberá estar disponible durante las pruebas y el muestreo a los estudiantes
* **Datos de entrada:** 50 usuarios virtuales durante 60 s
* **Resultado esperado:** Sin fallos en ninguna petición
* **Ambiente:** Locust 2.47.0 contra la API FastAPI (develop, commit d665148) en un solo proceso uvicorn local con FakeDb; sin Firebase ni red. Usuario virtual: estudiante con sesión en curso, espera de 0,5 a 1,5 s; solo lecturas (GET /casos, /casos/{id}, /usuarios/me, /sesiones/mias, /salud). Archivos en tests/rendimiento.
* **Resultado obtenido:** 2.885 peticiones, 0 fallos; media 3,6 ms, p95 6 ms, p99 17 ms, máx. 27 ms; 49 peticiones/s
* **Estado:** Aprobada
* **Fecha de ejecución:** 26-11-2026
* **Observaciones:** Medido con datos simulados (FakeDb); solo operaciones de lectura. Requerimiento asignado por Esteban Negret según la matriz de trazabilidad v3.0; pendiente de confirmar con el equipo.

<details>

<summary>Pruebas incluidas</summary>

Carga: 50 usuarios simultáneos (Locust) (1 prueba)

</details>

## CP068

**Estrés: 400 usuarios simultáneos (Locust) (1 prueba)**

* **Tipo:** Rendimiento, carga y estrés (Locust)
* **Requisito:** RNF-006.1
* **Descripción del requisito:** \[RNF-006.1] El sistema deberá estar disponible durante las pruebas y el muestreo a los estudiantes
* **Datos de entrada:** 400 usuarios virtuales durante 60 s
* **Resultado esperado:** Sin fallos; identificar el punto de quiebre
* **Ambiente:** Locust 2.47.0 contra la API FastAPI (develop, commit d665148) en un solo proceso uvicorn local con FakeDb; sin Firebase ni red. Usuario virtual: estudiante con sesión en curso, espera de 0,5 a 1,5 s; solo lecturas (GET /casos, /casos/{id}, /usuarios/me, /sesiones/mias, /salud). Archivos en tests/rendimiento.
* **Resultado obtenido:** 22.198 peticiones, 0 fallos; media 10,6 ms, p95 28 ms, p99 100 ms, máx. 190 ms; 376 peticiones/s
* **Estado:** Aprobada
* **Fecha de ejecución:** 26-11-2026
* **Observaciones:** No se alcanzó el punto de quiebre. Falta medir contra el servidor desplegado y el flujo de escritura (respuestas, cierre de sesión). Requerimiento asignado por Esteban Negret según la matriz de trazabilidad v3.0; pendiente de confirmar con el equipo.

<details>

<summary>Pruebas incluidas</summary>

Estrés: 400 usuarios simultáneos (Locust) (1 prueba)

</details>
