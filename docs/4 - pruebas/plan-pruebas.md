# Plan de Pruebas de Software – MammoSim

Versión 1.0 – 29/11/2026. Versión en Word: `Plan_de_Pruebas_de_Software.MammoSim.29-11-2026.V1.0.docx`.

# Historial de Versiones

|             |             |                       |                              |                                                                                                                                                                                     |
|-------------|-------------|-----------------------|------------------------------|-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| **Fecha**   | **Versión** | **Autor**             | **Organización**             | **Descripción**                                                                                                                                                                     |
| 29/11/2026  | 1.0         | Esteban Negret Zúñiga | Universidad Santiago de Cali | Versión inicial. Incluye resultados de las pruebas unitarias, de rendimiento, carga, estrés y seguridad ya ejecutadas; el resto de pruebas queda planificado.                       |
| Por definir | 1.1         | Esteban Negret Zúñiga | Universidad Santiago de Cali | Incorporación de los resultados de las pruebas de los participantes sobre el sistema desplegado (sistema, aceptación, compatibilidad y usabilidad) y de la encuesta de experiencia. |

# Información del Proyecto

|                                        |                                                                                                                |
|----------------------------------------|----------------------------------------------------------------------------------------------------------------|
| Empresa / Organización                 | Universidad Santiago de Cali – Departamento de Tecnologías de la Información (TI)                              |
| Proyecto                               | MammoSim – Simulador web académico de apoyo a la toma de decisiones con un agente tutor de IA (cáncer de mama) |
| Fecha de preparación                   | 29/11/2026                                                                                                     |
| Cliente                                | Estudiantes de Medicina, semestres 7 a 12, de la USC (Representante de usuarios: Rosa Nury Zambrano Bermeo)    |
| Patrocinador principal                 | No aplica: proyecto académico sin financiación ni patrocinador                                                 |
| Gerente / Líder de Proyecto            | Zaira Ramírez Mejía (Directora del Proyecto)                                                                   |
| Gerente / Líder de Pruebas de Software | Esteban Negret Zúñiga (Tester)                                                                                 |

# Aprobaciones

|                                 |                                           |                                 |           |           |
|---------------------------------|-------------------------------------------|---------------------------------|-----------|-----------|
| **Nombre y Apellido**           | **Cargo**                                 | **Departamento u Organización** | **Fecha** | **Firma** |
| Esteban Negret Zúñiga           | Tester – Líder de Pruebas (elabora)       | Dpto. TI – USC                  |           |           |
| Zaira Ramírez Mejía             | Directora del Proyecto (revisa y aprueba) | Dpto. TI – USC                  |           |           |
| Jair Enrique Sanclemente Castro | Propietario del Proyecto (aprueba)        | Dpto. TI – USC                  |           |           |
| Rosa Nury Zambrano Bermeo       | Representante de Usuarios (revisa)        | Universidad Santiago de Cali    |           |           |

# Resumen Ejecutivo

Este plan describe cómo se prueba **MammoSim**, el simulador web académico y experimental desarrollado por el equipo Assemblers de la Universidad Santiago de Cali (ONCO-IA, 2026B), en el que estudiantes de Medicina analizan casos clínicos de cáncer de mama con apoyo de un agente tutor de IA que, en algunos tramos, entrega recomendaciones incorrectas. El objetivo de las pruebas es verificar que el sistema cumple los 21 requisitos de la matriz de trazabilidad v3.0 (RF-001.1 a RNF-007.1) y los criterios de calidad del Plan de Gestión de la Calidad v1.0, y dejar evidencia trazable para el Informe de Pruebas (entregable E004 del Acta de Constitución).

El plan cubre los tipos de prueba exigidos por la plantilla del curso: funcionales (unitarias, integración, sistema, aceptación y regresión) y no funcionales (rendimiento, carga, estrés, seguridad, usabilidad y compatibilidad). Esta versión 1.0 (29/11/2026) ya incluye resultados reales de las pruebas automatizadas; las pruebas sobre el sistema desplegado con personas (sistema, aceptación, compatibilidad y usabilidad, registradas con una encuesta de experiencia en Microsoft Forms) están planificadas para la semana del 30/11 al 04/12/2026, con fecha por definir.

***Estado de ejecución al 29/11/2026***

| **Tipo de prueba**                                                                          | **Herramienta**                                                | **Resultado**                                                                                  | **Estado**                           |
|---------------------------------------------------------------------------------------------|----------------------------------------------------------------|------------------------------------------------------------------------------------------------|--------------------------------------|
| Unitarias y de API – backend                                                                | pytest (FakeDb)                                                | 328 pruebas: 327 pasan, 1 xfail (defecto conocido en el JSON de casos de Unity)                | Ejecutada                            |
| Unitarias – simulador Unity                                                                 | NUnit (EditMode / PlayMode)                                    | 65 pruebas: 61 pasan, 2 fallan (CP041, CaseDtoAdapter), 2 ignoradas                            | Ejecutada, con defecto bajo aceptado |
| Seguridad                                                                                   | pytest (145) + OWASP ZAP 2.17.0                                | 144 pasan y 1 xfail (cabecera nosniff); ZAP: 4.342 solicitudes, 0 riesgo alto, 0 medio, 1 bajo | Ejecutada                            |
| Rendimiento (10 usuarios)                                                                   | Locust 2.47                                                    | 400 solicitudes, 0 fallos, media 3,8 ms                                                        | Ejecutada                            |
| Carga (50 usuarios)                                                                         | Locust 2.47                                                    | 2.885 solicitudes, 0 fallos, media 3,6 ms                                                      | Ejecutada                            |
| Estrés (400 usuarios)                                                                       | Locust 2.47                                                    | 22.198 solicitudes, 0 fallos, media 10,6 ms, p95 28 ms, máx. 190 ms                            | Ejecutada                            |
| Integración real, sistema, aceptación, compatibilidad, usabilidad (encuesta de experiencia) | Uso del sistema desplegado por participantes + Microsoft Forms | Flujos de estudiante y de docente, navegadores usados y encuesta de experiencia                | Planificada                          |
| Regresión                                                                                   | pytest + NUnit                                                 | Se repite la suite completa en cada integración a develop                                      | Continua                             |

**Lectura del estado.** Los dos defectos abiertos son de gravedad baja y están identificados: (1) CaseDtoAdapter del simulador Unity no controla preguntas u opciones nulas (CP041); como los casos del backend siempre traen preguntas y opciones y GameManager atrapa el error, el equipo lo acepta sin corregir, porque Luigi Cubillos confirmó el 28/11/2026 que Unity ya no se modificará; y (2) falta la cabecera X-Content-Type-Options en la API. Ninguno es crítico, por lo que el criterio «100 % de las pruebas críticas pasan» se cumple.

Las pruebas de rendimiento, carga y estrés se hicieron sobre una API local con datos simulados (FakeDb) y solo con operaciones de lectura; sirven para detectar fallos de la aplicación, no para dimensionar el servidor de producción.

# Alcance de las Pruebas

## Elementos de Pruebas

Los componentes de MammoSim sometidos a prueba son:

| **Elemento**                      | **Descripción**                                                                                                                         | **Pruebas aplicadas**                                                              |
|-----------------------------------|-----------------------------------------------------------------------------------------------------------------------------------------|------------------------------------------------------------------------------------|
| API backend (FastAPI)             | 23 endpoints: autenticación, casos, sesiones de simulación, progreso, detalle de sesión y vista docente, con persistencia en Firestore. | Unitarias y de contrato, integración, seguridad, rendimiento, carga y estrés       |
| Simulador Unity (SimulacionUnity) | Cliente de simulación: adaptador de casos (CaseDtoAdapter), modelos de datos y flujo de decisión del estudiante. Unity 6000.6.2f1.      | Unitarias EditMode y PlayMode (NUnit)                                              |
| Aplicación web desplegada         | Sitio publicado en https://mammosim.web.app: inicio de sesión, selección de casos, simulación, historial y vista docente.               | Sistema, integración real, aceptación, compatibilidad, usabilidad, seguridad (ZAP) |
| Datos de casos clínicos           | JSON de casos, preguntas, opciones y dificultad usados por el simulador.                                                                | Unitarias de formato y contenido                                                   |
| Agente tutor de IA (API)          | Recomendaciones y retroalimentación, incluidas las incorrectas intencionales.                                                           | Sistema y aceptación (comportamiento visible para el usuario)                      |

## Nuevas Funcionalidades a Probar

Desde el punto de vista del usuario, se prueban las siguientes funcionalidades, trazadas a los requisitos de la matriz v3.0:

- **Estudiante:** registro e inicio de sesión; consulta del catálogo de casos; apertura de una sesión de simulación (solo si está inscrito); decisión inicial antes de ver la sugerencia del tutor; confirmación o cambio de decisión; retroalimentación explicativa; consulta del progreso y del historial.

- **Detalle de sesión (RF-007.1):** consulta del detalle de una sesión finalizada con decisiones y resultado.

- **Docente:** vista docente de resultados y repaso docente (RF-006.2); un docente no puede abrir sesiones de simulación.

- **Avisos académicos:** el sistema indica que los resultados son académicos y experimentales, no un diagnóstico (riesgo R03 del Acta).

- **Registro de la interacción humano-IA:** las decisiones y la confianza se guardan sin pérdida (riesgo R04 y criterio de éxito de trazabilidad).

- **Requisitos no funcionales:** tiempos de respuesta, seguridad de acceso, usabilidad y compatibilidad (RNF-001.1 a RNF-007.1).

## Pruebas de Regresión

Son las funcionalidades ya estables que podrían verse afectadas por cada integración a la rama develop:

- Autenticación y control de acceso por rol (estudiante, docente): 23 rutas exigen token válido.

- Catálogo de casos y reglas de apertura de sesión.

- Registro de decisiones y cálculo de progreso.

- Formato del JSON de casos que consume Unity (adaptador de casos).

- Cabeceras y comportamiento de seguridad de la API.

La regresión se ejecuta completa con python -m pytest backend/tests tests y con el Test Runner de Unity cada vez que se integra una rama a develop, y de nuevo tras corregir cualquier defecto. No existe integración continua (no hay workflows en el repositorio), por lo que la ejecución es manual y la registra el tester.

## Funcionalidades a No Probar

- Calidad clínica y exactitud médica de los casos y de las imágenes (validación de contenido a cargo del representante de usuarios y de los docentes).

- Precisión o sesgo del modelo de IA del agente tutor; solo se prueba lo observable por el usuario y la integración por API.

- Pruebas de carga o estrés sobre el entorno de producción (infraestructura gratuita; riesgo de afectar a otros usuarios y de agotar cuotas).

- Pruebas de intrusión manuales, ingeniería social y ataques de denegación de servicio distribuidos.

- Auditoría formal de accesibilidad (WCAG); la usabilidad se evalúa con la encuesta de experiencia de los participantes.

- Costos y presupuesto: el proyecto es académico y no se consideran costos.

## Enfoque de Pruebas (Estrategia)

Se usa una pirámide de pruebas: la base son pruebas automatizadas rápidas y repetibles que se ejecutan en el repositorio, y encima se agregan pruebas manuales guiadas sobre el sistema desplegado. Las pruebas viven únicamente en la rama test y se integran a develop mediante pull request que fusiona la directora del proyecto. Las pruebas nuevas del backend van en tests/; las originales y las de Marlin Pérez, en backend/tests; las de Unity, en SimulacionUnity/Assets/tests.

| **Tipo de prueba**      | **Objetivo**                                                            | **Técnica / herramienta**                                                                                  | **Estado**            |
|-------------------------|-------------------------------------------------------------------------|------------------------------------------------------------------------------------------------------------|-----------------------|
| Unitarias (funcional)   | Verificar cada función y endpoint de forma aislada con datos simulados. | pytest + FakeDb; NUnit en Unity. 393 pruebas unitarias en 58 filas de la matriz.                           | Ejecutada             |
| Integración (funcional) | Verificar la comunicación entre Unity, la API y Firestore.              | Contra FakeDb en el repositorio; contra el sistema real con los participantes.                             | Parcial / planificada |
| Sistema (funcional)     | Recorrer los flujos completos de estudiante y docente.                  | Participantes recorren los flujos de estudiante y docente en https://mammosim.web.app y reportan en Forms. | Planificada           |
| Aceptación (funcional)  | Confirmar que el sistema sirve a los usuarios finales.                  | Estudiantes de Medicina y representante de usuarios, con criterios del Acta.                               | Planificada           |
| Regresión (funcional)   | Detectar daños en lo ya estable tras cada cambio.                       | Re-ejecución de la suite completa.                                                                         | Continua              |
| Rendimiento             | Medir tiempos de respuesta con pocos usuarios.                          | Locust, 10 usuarios.                                                                                       | Ejecutada             |
| Carga                   | Comprobar el comportamiento con la carga esperada.                      | Locust, 50 usuarios.                                                                                       | Ejecutada             |
| Estrés                  | Encontrar el límite y ver cómo falla.                                   | Locust, 400 usuarios.                                                                                      | Ejecutada             |
| Seguridad               | Detectar accesos indebidos y vulnerabilidades.                          | pytest (145 pruebas) + OWASP ZAP 2.17.0 (escaneo activo).                                                  | Ejecutada             |
| Usabilidad              | Medir facilidad de uso.                                                 | Encuesta de experiencia en Microsoft Forms aplicada a los participantes después de usar el sistema.        | Planificada           |
| Compatibilidad          | Verificar navegadores y dispositivos.                                   | Los participantes indican en Forms el navegador y dispositivo que usaron y si funcionó.                    | Planificada           |

**Trazabilidad.** Cada prueba de la matriz se asocia a un requisito de la matriz de trazabilidad v3.0 (21 requisitos). Siete requisitos no tienen prueba unitaria porque dependen de la experiencia del usuario o del entorno desplegado; se cubren con las pruebas de los participantes y con las pruebas no funcionales. Hay 17 filas de la matriz marcadas «Sin requerimiento» que el equipo debe confirmar.

# Criterios de Aceptación o Rechazo

## Criterios de Aceptación o Rechazo

Basados en las métricas del Plan de Gestión de la Calidad v1.0 y en los criterios CA001–CA011 del Acta. El sistema se acepta cuando se cumplen todos los criterios siguientes:

| **Criterio**          | **Umbral de aceptación**                                                                                                                          | **Situación al 29/11/2026**                                                   |
|-----------------------|---------------------------------------------------------------------------------------------------------------------------------------------------|-------------------------------------------------------------------------------|
| Pruebas críticas      | 100 % de las pruebas críticas pasan.                                                                                                              | Cumplido: las 2 pruebas que fallan (CP041) son de gravedad baja, no críticas. |
| Cobertura del backend | ≥ 70 % en los módulos críticos.                                                                                                                   | Cumplido: 98 % medido el 19/11/2026.                                          |
| No conformidades      | Ninguna no conformidad crítica abierta.                                                                                                           | Cumplido: CP041 es de gravedad baja y está aceptado por el equipo.            |
| Seguridad             | Cero vulnerabilidades de riesgo alto o medio en ZAP; acceso sin token rechazado con 401.                                                          | Cumplido: 0 alto, 0 medio, 1 bajo.                                            |
| Carga y estrés        | Sin fallos HTTP bajo 50 y 400 usuarios simulados.                                                                                                 | Cumplido: 0 fallos en ambas.                                                  |
| Sistema y aceptación  | Flujos de estudiante y docente sin defectos críticos ni altos abiertos.                                                                           | Planificado.                                                                  |
| Usabilidad            | Los participantes completan el flujo de simulación sin asistencia técnica (RNF-004.1) y valoran su experiencia de forma favorable en la encuesta. | Planificado.                                                                  |

**Rechazo.** El plan o un entregable se rechaza si queda abierto un defecto crítico, si falla un requisito marcado como crítico en la matriz, o si no se pueden repetir las pruebas por falta de evidencia.

## Criterios de Suspensión

- La API o el sitio desplegado no están disponibles o devuelven errores 5xx de forma sostenida.

- Un defecto bloqueante impide continuar con el resto de las pruebas con participantes.

- Faltan cuentas de prueba (estudiante y docente) o la URL del backend de pruebas.

- Un cambio en develop rompe la suite de regresión en más de una función crítica.

- El ambiente de prueba no representa lo desplegado (versión distinta o datos corruptos).

## Criterios de Reanudación

- El defecto bloqueante está corregido, integrado a develop y verificado con su prueba.

- El servicio vuelve a responder y se confirma con una prueba de humo (/salud en estado ok).

- Se entregaron las cuentas y la URL de prueba.

- Se ejecutó la regresión completa y no aparecen fallos nuevos.

# Entregables

| **Entregable**                                                                        | **Formato**      | **Responsable** | **Estado**                       |
|---------------------------------------------------------------------------------------|------------------|-----------------|----------------------------------|
| Plan de Pruebas de Software (este documento)                                          | Word             | Esteban Negret  | V1.0 – 29/11/2026                |
| Matriz de pruebas unitarias (393 pruebas, 58 filas) sobre la plantilla del profesor   | Excel            | Esteban Negret  | Entregada                        |
| Encuesta de experiencia (Microsoft Forms) y resumen de sus respuestas                 | Forms / Excel    | Esteban Negret  | Planificada                      |
| Resultados de pruebas unitarias backend y Unity (EditMode y PlayMode)                 | Markdown / Excel | Esteban Negret  | Entregados                       |
| Resultados de rendimiento, carga y estrés (CSV de Locust y resumen)                   | CSV / Markdown   | Esteban Negret  | Entregados                       |
| Resultados de seguridad (pytest) y reporte OWASP ZAP del 27/11/2026                   | Markdown / HTML  | Esteban Negret  | Entregados                       |
| Código de las pruebas en el repositorio (rama test)                                   | Python / C#      | Esteban Negret  | Subida a develop pendiente de PR |
| Registro de defectos (CP041, nosniff y los que reporten los participantes)            | Matriz / informe | Esteban Negret  | Activo                           |
| Informe de pruebas, validación y análisis de interacción humano-IA (E004) y Plan v1.1 | Word             | Esteban Negret  | Por definir                      |

# Recursos

## Requerimientos de Entornos – Hardware

- Equipo de cómputo del tester con Windows para ejecutar pytest, Locust, ZAP y Unity.

- Equipos de los estudiantes (portátiles o de sala) para las pruebas de aceptación, usabilidad y compatibilidad.

- Conexión a internet estable para acceder a https://mammosim.web.app y al backend de pruebas.

- No se contratan servidores: el proyecto usa herramientas gratuitas o educativas.

## Requerimientos de Entornos – Software

| **Software**       | **Versión / detalle**                                                     | **Uso**                                        |
|--------------------|---------------------------------------------------------------------------|------------------------------------------------|
| Python y pytest    | Raíz del repositorio con pytest.ini (pythonpath=backend, testpaths=tests) | Pruebas del backend y de seguridad             |
| FastAPI y FakeDb   | Backend con base de datos simulada                                        | Pruebas sin tocar Firestore                    |
| Unity              | 6000.6.2f1 con NUnit Test Framework                                       | Pruebas EditMode y PlayMode                    |
| Navegadores        | Los que usen los participantes (se registran en la encuesta)              | Pruebas de sistema y compatibilidad            |
| Git y GitHub       | Rama test; pull request hacia develop                                     | Control de versiones                           |
| Sistema desplegado | https://mammosim.web.app y su backend                                     | Pruebas de sistema y aceptación                |
| Microsoft Excel    | Plantilla del profesor                                                    | Matriz y registro de resultados                |
| Microsoft Forms    | Encuesta de experiencia de uso                                            | Recolección de la opinión de los participantes |

## Herramientas de Pruebas Requeridas

| **Herramienta**           | **Propósito**                                                                                         |
|---------------------------|-------------------------------------------------------------------------------------------------------|
| pytest                    | Ejecutar las pruebas del backend; xfail para defectos conocidos.                                      |
| NUnit (Unity Test Runner) | Pruebas unitarias del simulador.                                                                      |
| Locust 2.47               | Rendimiento, carga y estrés.                                                                          |
| OWASP ZAP 2.17.0          | Escaneo activo de seguridad sobre la definición OpenAPI (24 endpoints).                               |
| Cobertura (pytest-cov)    | Medir cobertura del backend (98 % el 19/11/2026).                                                     |
| Microsoft Forms           | Recoger la experiencia de uso de los participantes (comodidad, claridad, dificultades y sugerencias). |

## Personal

| **Persona**                           | **Rol en el proyecto**    | **Participación en las pruebas**                                                      |
|---------------------------------------|---------------------------|---------------------------------------------------------------------------------------|
| Esteban Negret Zúñiga                 | Tester – Líder de Pruebas | Diseña, ejecuta y documenta las pruebas; registra y da seguimiento a defectos.        |
| Marlin Yomara Pérez Huertas           | Desarrolladora            | Corrige defectos del backend y la API; aporta pruebas propias en backend/tests.       |
| Luigi Alejandro Cubillos Riascos      | Diseñador                 | Autor del simulador Unity; confirmó que Unity ya no se modificará.                    |
| Alejandro Aguirre Quezada             | Analista                  | Revisa la trazabilidad de requisitos y la cobertura de las pruebas.                   |
| Zaira Ramírez Mejía                   | Directora del Proyecto    | Provee cuentas y entorno de pruebas; fusiona los pull requests a develop.             |
| Jair Enrique Sanclemente Castro       | Propietario del Proyecto  | Aprueba el plan y los resultados.                                                     |
| Rosa Nury Zambrano Bermeo             | Representante de Usuarios | Coordina a los estudiantes y valida casos y retroalimentación.                        |
| Estudiantes de Medicina (sem. 7 a 12) | Usuarios                  | Usan el sistema desplegado y responden la encuesta de experiencia en Microsoft Forms. |

## Entrenamiento

- Equipo de pruebas: flujo de Git del equipo (rama test, PR a develop), Unity Test Runner, Locust y OWASP ZAP; se resuelve con la guía de cada herramienta y el trabajo ya realizado.

- Estudiantes: explicación breve (unos 5 minutos) del objetivo académico del simulador y de cómo reportar problemas antes de la sesión.

- No se requiere capacitación adicional del equipo de desarrollo.

# Planificación y Organización

## Procedimientos para las Pruebas

- **Preparar el entorno:** actualizar la rama test con develop, instalar dependencias y comprobar /salud.

- **Ejecutar el backend:** python -m pytest backend/tests tests; registrar el resultado.

- **Ejecutar Unity:** Test Runner en EditMode y PlayMode sobre SimulacionUnity.

- **No funcionales:** Locust (10, 50 y 400 usuarios) y ZAP con escaneo activo; guardar CSV y reporte HTML en tests/rendimiento y tests/seguridad.

- **Pruebas con participantes:** usar el sistema desplegado (flujos de estudiante y docente) con las cuentas entregadas por la directora; al terminar, cada participante responde la encuesta de experiencia en Microsoft Forms y las respuestas se analizan y se resumen en el informe.

- **Registrar:** anotar cada resultado en la matriz (Aprobada / Fallida / Planificada) con fecha.

- **Reportar defectos:** identificador, pasos para reproducir, resultado esperado y obtenido, gravedad (crítica, alta, media, baja) y responsable.

- **Reprobar y repetir:** tras la corrección, repetir la prueba y la regresión; cerrar el defecto solo con evidencia.

- **Integrar:** subir a la rama test, abrir PR hacia develop y esperar la fusión de Zaira Ramírez.

## Matriz de Responsabilidades

R = Responsable, A = Aprueba, C = Consultado, I = Informado.

| **Actividad**                                                  | **Zaira (DP)** | **Jair (PP)** | **Alejandro** | **Luigi** | **Marlin** | **Esteban** | **Rosa Nury** |
|----------------------------------------------------------------|----------------|---------------|---------------|-----------|------------|-------------|---------------|
| Elaborar el Plan de Pruebas                                    | A              | I             | C             | I         | I          | R           | I             |
| Aprobar el plan y los resultados                               | R              | A             | I             | I         | I          | C           | I             |
| Diseñar y ejecutar pruebas automatizadas                       | I              | I             | C             | C         | C          | R           | —             |
| Corregir defectos del backend                                  | I              | —             | —             | —         | R          | C           | —             |
| Corregir defectos de Unity / interfaz                          | I              | —             | C             | R         | C          | C           | —             |
| Entregar cuentas y entorno de pruebas                          | R              | I             | —             | —         | C          | C           | —             |
| Coordinar las pruebas con participantes y registrar resultados | I              | —             | C             | C         | C          | R           | C             |
| Aceptación con estudiantes                                     | A              | I             | —             | —         | —          | R           | R             |
| Fusionar el PR de test a develop                               | R              | I             | —             | —         | I          | C           | —             |
| Revisar trazabilidad de requisitos                             | I              | —             | R             | —         | —          | C           | —             |

## Cronograma

Fechas de las pruebas ya ejecutadas y planificadas. Las actividades con persona final dependen de la agenda de Zaira Ramírez y de los estudiantes; por eso sus fechas están por definir. Las semanas 12, 14 y 16 del Acta (H008, H009, H010) son la referencia del proyecto.

| **Actividad**                                                               | **Fecha**                                        | **Estado**         |
|-----------------------------------------------------------------------------|--------------------------------------------------|--------------------|
| Pruebas unitarias del backend (328)                                         | 26/11/2026                                       | Ejecutada          |
| Pruebas unitarias de Unity, ciclo 2 (65)                                    | 27/11/2026                                       | Ejecutada          |
| Rendimiento, carga y estrés (Locust)                                        | 26/11/2026                                       | Ejecutada          |
| Seguridad: pytest y escaneo ZAP                                             | 27/11/2026                                       | Ejecutada          |
| Entrega del Plan de Pruebas V1.0                                            | 29/11/2026                                       | En curso           |
| PR de test a develop y fusión                                               | Por definir                                      | Pendiente          |
| Cuentas de prueba y backend de pruebas (Zaira)                              | Por definir                                      | Pendiente          |
| Pruebas con participantes en el sistema desplegado: sistema, compatibilidad | Semana del 30/11 al 04/12/2026 (día por definir) | Planificada (H008) |
| Aceptación con estudiantes y encuesta de experiencia                        | Por definir                                      | Planificada (H009) |
| Plan V1.1 e Informe de pruebas (E004)                                       | Por definir                                      | Planificada (H010) |

## Premisas

- La rama develop es estable al momento de las pruebas con participantes.

- La directora entrega las cuentas de prueba y la URL del backend antes de la semana de pruebas.

- Las pruebas con participantes se hacen sobre el sistema desplegado en https://mammosim.web.app.

- Los estudiantes y la representante de usuarios están disponibles en la fecha que se acuerde.

- Los casos clínicos son públicos y anonimizados.

- La matriz de trazabilidad v3.0 es la vigente.

- No se consideran costos ni patrocinador.

## Dependencias y Riesgos

Se usa la escala del Acta (probabilidad e impacto de 1 a 5; nivel = probabilidad × impacto). Los riesgos R03 y R04 del Acta se verifican con las pruebas de aceptación; R01 y R02 (calidad y sesgo de los casos) se tratan con las pruebas de formato del JSON.

| **ID** | **Riesgo o dependencia**                                                                            | **P** | **I** | **Nivel** | **Respuesta**                                                                 |
|--------|-----------------------------------------------------------------------------------------------------|-------|-------|-----------|-------------------------------------------------------------------------------|
| RP01   | Defecto CP041 de Unity sin corregir (Unity ya no se modificará).                                    | 1     | 2     | 2         | Aceptado: gravedad baja; los casos reales siempre traen preguntas y opciones. |
| RP02   | Cuentas de prueba o backend de pruebas no disponibles (dependencia con Zaira).                      | 3     | 4     | 12        | Solicitarlas ya y fijar fecha de entrega.                                     |
| RP03   | Fecha de pruebas con estudiantes sin definir (restricción de tiempo).                               | 4     | 3     | 12        | Acordar la fecha con Rosa Nury; mantener la encuesta lista.                   |
| RP04   | Rendimiento medido en local con FakeDb no representa producción.                                    | 3     | 3     | 9         | Limitar las conclusiones; hacer lecturas ligeras en el desplegado.            |
| RP05   | En develop, 7 casos del JSON de Unity tienen dificultad vacía (ya corregido en la rama simulacion). | 3     | 3     | 9         | Se resuelve al integrar simulacion; mantener la prueba xfail.                 |
| RP06   | Sin integración continua: la regresión depende de ejecución manual.                                 | 3     | 3     | 9         | Checklist de regresión por PR.                                                |
| RP07   | Cambios tardíos en develop rompen la suite.                                                         | 3     | 3     | 9         | Repetir la regresión completa antes de cada entrega.                          |
| RP08   | Cabecera nosniff ausente; /docs y /openapi.json públicos; sin límite de solicitudes.                | 2     | 2     | 4         | Informar a Marlin; no bloquea la entrega.                                     |

# Referencias

- Acta de Constitución del Proyecto MammoSim, v2.0, 11/10/2026.

- Matriz de trazabilidad de requisitos, v3.0 (21 requisitos, RF-001.1 a RNF-007.1).

- Plan de Gestión de la Calidad MammoSim, v1.0, 18/10/2026.

- Software Requirements Specification (SRS) MammoSim, v1.0 (ISO/IEC/IEEE 29148).

- Plan de Gestión del Alcance, Lista de Hitos y Plan de Gestión del Cronograma de MammoSim.

- Diseño de la base de datos (Firestore) de MammoSim.

- Matriz de pruebas unitarias MammoSim (plantilla del profesor) y resultados de Unity.

- Resultados de rendimiento, carga y estrés (Locust) y de seguridad (pytest y reporte OWASP ZAP del 27/11/2026).

- ONCO-IA USC 2026B y Formato de Proyectos TI 2026.

- Plantilla PMO Informática: Plan de Pruebas de Software.

# Glosario

| **Término**             | **Definición**                                                                                 |
|-------------------------|------------------------------------------------------------------------------------------------|
| API                     | Interfaz que permite que el simulador y el servidor se comuniquen.                             |
| CP###                   | Identificador de caso de prueba en la matriz (por ejemplo, CP041).                             |
| EditMode / PlayMode     | Modos de prueba de Unity: sin ejecutar la escena y ejecutándola.                               |
| FakeDb                  | Base de datos simulada en memoria para probar sin Firestore.                                   |
| Firestore               | Base de datos no relacional de MammoSim.                                                       |
| Locust                  | Herramienta para generar usuarios simulados y medir carga.                                     |
| Regresión               | Repetir pruebas para comprobar que un cambio no dañó lo existente.                             |
| Encuesta de experiencia | Formulario en Microsoft Forms donde los participantes cuentan cómo les fue al usar el sistema. |
| xfail                   | Prueba que se espera que falle por un defecto conocido y registrado.                           |
| ZAP                     | OWASP Zed Attack Proxy: escáner de seguridad de aplicaciones web.                              |
