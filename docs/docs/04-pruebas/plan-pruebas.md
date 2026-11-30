# Plan de pruebas

## Plan de Pruebas de Software – MammoSim

Versión 1.0 – 29/11/2026. Versión en Word: `Plan_de_Pruebas_de_Software.MammoSim.29-11-2026.V1.0.docx`.

## Historial de Versiones

| **Fecha**  | **Versión** | **Autor**         | **Organización**             | **Descripción**                                                                                                                                                 |
| ---------- | ----------- | ----------------- | ---------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| 29/11/2026 | 1.0         | Equipo Assemblers | Universidad Santiago de Cali | Dentro de esta versión se incluye resultados de pruebas unitarias, de rendimiento, de carga, de estrés y seguridad, las pruebas restantes quedaran planificadas |
|            |             |                   |                              |                                                                                                                                                                 |
|            |             |                   |                              |                                                                                                                                                                 |
|            |             |                   |                              |                                                                                                                                                                 |

## Información del Proyecto

| Empresa / Organización                 | Universidad Santiago de Cali    |
| -------------------------------------- | ------------------------------- |
| Proyecto                               | MammoSim                        |
| Fecha de preparación                   | 29-11-2026                      |
| Cliente                                | Jair Enrique Sanclemente Castro |
| Patrocinador principal                 | No aplica                       |
| Gerente / Líder de Proyecto            | Zaira Ramírez Mejía             |
| Gerente / Líder de Pruebas de Software | Esteban Negret Zuñiga (Tester)  |

## Aprobaciones

| **Nombre y Apellido**           | **Cargo**                                       | **Departamento u Organización** | **Fecha**      | **Firma** |
| ------------------------------- | ----------------------------------------------- | ------------------------------- | -------------- | --------- |
| **Esteban Negret Zuñiga**       | **Tester – Líder de pruebas (Elabora)**         | **USC**                         | **29/11/2026** |           |
| **Zaira Ramírez Mejia**         | **Directora del proyecto - (Revisa y aprueba)** | **USC**                         | **29/11/2026** |           |
| Jair Enrique Sanclemente Castro | **Propietario del proyecto (aprueba)**          | **USC**                         |                |           |

## Resumen Ejecutivo

Este plan se encargará de describir como se prueba nuestro proyecto MammoSim, un simulador web de carácter académico el cual fue desarrollado por nuestro equipo llamada Assemblers, donde se busca que estudiantes de medicina analicen casos clínicos de Cáncer de mama, durante este proceso un agente tutor de IA los acompañará y en algunos tramos les dará recomendaciones incorrectas. El objetivo de estas pruebas es verificar que el sistema cumple con los 21 requerimientos funcionales establecidos dentro de la matriz de trazabilidad v3.0 y se cumplan también los criterios de calidad del plan de gestión de calidad v1.0.

Dentro de este plan se cumple con los tipos de prueba exigidos en el curso, contiene pruebas de carácter funcional (unitarias, integración, sistema, aceptación y regresión) y no funcional (rendimiento, carga, estrés, seguridad, usabilidad y compatibilidad). Esta versión ya contiene resultados reales de las pruebas automatizadas junto con las herramientas utilizadas.

| **Tipo de prueba**                                                | **Herramienta**                 | **Resultado**                                                                                  | **Estado**                     |
| ----------------------------------------------------------------- | ------------------------------- | ---------------------------------------------------------------------------------------------- | ------------------------------ |
| Unitarias y de API – backend                                      | pytest (FakeDb)                 | 328 pruebas: 327 pasan, 1 xfail (defecto conocido en el JSON de casos de Unity)                | Ejecutada                      |
| Unitarias – Frontend                                              | NUnit (EditMode / PlayMode)     | 65 pruebas: 61 pasan, 2 fallan (CP041, CaseDtoAdapter), 2 ignoradas                            | Ejecutada, con defecto abierto |
| Seguridad                                                         | pytest (145) + OWASP ZAP 2.17.0 | 144 pasan y 1 xfail (cabecera nosniff); ZAP: 4.342 solicitudes, 0 riesgo alto, 0 medio, 1 bajo | Ejecutada                      |
| Rendimiento (10 usuarios)                                         | Locust 2.47                     | 400 solicitudes, 0 fallos, media 3,8 ms                                                        | Ejecutada                      |
| Carga (50 usuarios)                                               | Locust 2.47                     | 2.885 solicitudes, 0 fallos, media 3,6 ms                                                      | Ejecutada                      |
| Estrés (400 usuarios)                                             | Locust 2.47                     | 22.198 solicitudes, 0 fallos, media 10,6 ms, p95 28 ms, máx. 190 ms                            | Ejecutada                      |
| Integración real, sistema, aceptación, compatibilidad, usabilidad | Microsoft Forms                 | Respuesta de usuarios en base a la experiencia después de utilizar la herramienta              | Planificada                    |
| Regresión                                                         | pytest + NUnit                  | Se repite la suite completa en cada integración a develop                                      | Continua                       |

Las pruebas de rendimiento, carga y estrés se realizaron mediante una API con datos simulados (FakeDB) y solo con operaciones de lectura con el propósito de detectar fallos en la aplicación y no dimensionar como seria en un servidor de producción.

## Alcance de las Pruebas

### Elementos de Pruebas

**Los componentes dentro de MammoSim los cuales fueron puestos a prueba son:**

| **Elemento**               | **Descripción**                                                                                                                                       | **Pruebas aplicadas**                                                              |
| -------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------- | ---------------------------------------------------------------------------------- |
| API backend (FastAPI)      | 23 endpoints: autenticación, casos, sesiones de simulación, progreso, detalle de sesión y vista docente, con persistencia en Firestore.               | Unitarias, integración, seguridad, rendimiento, carga y estrés                     |
| Frontend (SimulacionUnity) | Adaptador de casos (CaseDtoAdapter), modelos de datos y flujo de decisión del estudiante, esto se ejecuta en la versión de Unity 6000.6.2f1.          | Unitarias EditMode y PlayMode (NUnit)                                              |
| Aplicación web desplegada  | Sitio publicado en [https://mammosim.web.app](https://mammosim.web.app): inicio de sesión, selección de casos, simulación, historial y vista docente. | Sistema, integración real, aceptación, compatibilidad, usabilidad, seguridad (ZAP) |
| Datos de casos clínicos    | JSON de casos, preguntas, opciones y dificultad usados por el simulador.                                                                              | Unitarias de formato y contenido                                                   |
| Agente tutor de IA (API)   | Recomendaciones y retroalimentación, incluidas las incorrectas.                                                                                       | Sistema y aceptación (comportamiento visible para el usuario)                      |

### Nuevas Funcionalidades a Probar

En cuanto al punto de vista del usuario, se probaron ciertas funcionalidades:

* **Estudiante:** Se prueba el registro e inicio de sesión, la consulta de casos, tratar de abrir una sesión de simulación después de estar inscrito, la decisión inicial antes de ver que te recomienda el tutor, la confirmación o cambio de decisión después de la recomendación, la retroalimentación final y el historial de la sesión.
* **Detalle de sesión:** Se busca ver los detalles de una sesión ya finalizada.
* **Docentes:** Como funciona la vista de docente, se verifica que se cumpla con el requerimiento funcional que un docente no pueda abrir sesiones de simulación.
* **Avisos académicos:** El sistema debe indicar que los resultados son solo de carácter académico y para entrenar a los estudiantes y no sirven como diagnóstico.
* **Registro de la interacción humano-IA:** Se busca que las decisiones y la confianza se guarden en el historial sin perdida.
* **Requisitos no funcionales:** Se verifican requisitos que mejoran la calidad del proyecto como lo son los tiempos de respuesta, seguridad de acceso y su usabilidad y compatibilidad.

### Pruebas de Regresión

Estas son funcionalidades las cuales ya son estables pero que pueden sufrir afectaciones cada vez que se integre alguna función a la rama develop:

* La autenticación y control de acceso dependiendo del rol (23 rutas piden token valido).
* Catálogo de casos junto a sus reglas de apertura por sesión
* Registro de las decisiones y su progreso
* Comportamiento de la seguridad del API

La regresión se puede ejecutar mediante el comando python –m pytest backend/tests tests y dentro de unity mediante el test runner. No existe la integración continua (no hay workflows en el repositorio), la ejecución se realiza de manera manual y la realiza el tester.

### Funcionalidades a No Probar

* Calidad clínica y exactitud de que los casos e imágenes sean correctos (La validación fue cargo de al representante de usuarios)
* Precisión del modelo de IA del agente tutor ya que solo se prueba lo que observa el usuario y la integración mediante API.
* Pruebas de carga o estrés en un entorno que sea de producción (se utiliza una infraestructura gratuita y limitada)
* Pruebas de intrusión manuales y ataques de denegación.
* Auditoria formal de accesibilidad ya que la usabilidad se puede medir mediante la escala SUS.

### Enfoque de Pruebas (Estrategia)

La estrategia que utilizamos es una pirámide de pruebas donde la base vienen siendo las pruebas automatizadas rápidas y repetibles, todas estas ejecutadas dentro del repositorio, encima de estas se encuentran las pruebas manuales guiadas sobre el sistema desplegado. Las pruebas se encuentran dentro de la rama test y se integraran a develop con el tiempo cuando se fusione. Las pruebas nuevas del backend se encuentran en tests/, dentro de backend/tests se encuentran pruebas creadas por Marlin Perez las cuales realizo para tener un control de calidad mediante se realizaba su parte y dentro de unity se pueden ejecutar las pruebas de SimulacionUnity/Assets/tests.

| **Tipo de prueba**      | **Objetivo**                                                            | **Técnica / herramienta**                                                                                                                                                       | **Estado**  |
| ----------------------- | ----------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ----------- |
| Unitarias (funcional)   | Verificar cada función y endpoint de forma aislada con datos simulados. | pytest + FakeDb; NUnit en Unity. 393 pruebas unitarias en 58 filas de la matriz.                                                                                                | Ejecutada   |
| Integración (funcional) | Verificar la comunicación entre Unity, la API y Firestore.              | Contra FakeDb en el repositorio.                                                                                                                                                | Parcial     |
| Sistema (funcional)     | Recorrer los flujos completos de estudiante y docente.                  | Participantes recorren flujos de estudiante y docente dentro de [https://mammosim.web.app](https://mammosim.web.app) Despues de esto reportan su experiencia en Microsoft forms | Planificada |
| Aceptación (funcional)  | Confirmar que el sistema sirve a los usuarios finales.                  | Estudiantes de Medicina y representante de usuarios, con criterios del Acta.                                                                                                    | Planificada |
| Regresión (funcional)   | Detectar daños en lo ya estable tras cada cambio.                       | Re-ejecución de la suite completa.                                                                                                                                              | Continua    |
| Rendimiento             | Medir tiempos de respuesta con pocos usuarios.                          | Locust, 10 usuarios.                                                                                                                                                            | Ejecutada   |
| Carga                   | Comprobar el comportamiento con la carga esperada.                      | Locust, 50 usuarios.                                                                                                                                                            | Ejecutada   |
| Estrés                  | Encontrar el límite y ver cómo falla.                                   | Locust, 400 usuarios.                                                                                                                                                           | Ejecutada   |
| Seguridad               | Detectar accesos indebidos y vulnerabilidades.                          | pytest (145 pruebas) + OWASP ZAP 2.17.0 (escaneo activo).                                                                                                                       | Ejecutada   |
| Usabilidad              | Medir facilidad de uso.                                                 | Cuestionario de Microsoft Forms                                                                                                                                                 | Planificada |
| Compatibilidad          | Verificar navegadores y dispositivos.                                   | Respuesta de usuarios después de utilizarlo.                                                                                                                                    | Planificada |

## Criterios de Aceptación o Rechazo

### &#x20;Criterios de Aceptación o Rechazo

Teniendo en cuenta las métricas del plan de gestión de calidad y los criterios del CA001 a CA011 del acta. El sistema será aceptado después de cumplir estos criterios:

| **Criterio**          | **Umbral de aceptación**                                                                                                   | **Situación al 29/11/2026**                                                   |
| --------------------- | -------------------------------------------------------------------------------------------------------------------------- | ----------------------------------------------------------------------------- |
| Pruebas críticas      | 100 % de las pruebas críticas pasan.                                                                                       | Cumplido: las 2 pruebas que fallan (CP041) son de gravedad baja, no críticas. |
| Cobertura del backend | ≥ 70 % en los módulos críticos.                                                                                            | Cumplido: 98 % medido el 19/11/2026.                                          |
| No conformidades      | Ninguna no conformidad crítica abierta.                                                                                    | Cumplido: CP041 es de gravedad baja y está aceptado por el equipo.            |
| Seguridad             | Cero vulnerabilidades de riesgo alto o medio dentro de ZAP acceso sin token rechazado con 401.                             | Cumplido: 0 alto, 0 medio, 1 bajo.                                            |
| Carga y estrés        | Sin fallos HTTP bajo 50 y 400 usuarios simulados.                                                                          | Cumplido: 0 fallos en ambas.                                                  |
| Sistema y aceptación  | Flujos de estudiante y docente sin defectos críticos ni altos abiertos.                                                    | Planificado.                                                                  |
| Usabilidad            | Los participantes completan el flujo de simulación sin ayuda (RNF-004.1) y valoran su experiencia dentro de un formulario. | Planificado.                                                                  |

Se rechazará si se encuentra algún defecto crítico, si falla algún requisito marcado como crítico o si no se pueden repetir las pruebas.

### Criterios de Suspensión

* La API o sitio desplegada no se encuentra disponible o devuelve errores constantemente
* Un defecto impide continuar con el resto de las pruebas de los participantes
* Faltan alguna de las cuentas de prueba ya sea de rol de estudiante o docente o la url del backend de las pruebas
* Un cambio que se realice en develop rompe la regresión en más de una función
* El ambiente de prueba no representa correctamente lo desplegado ya sea por ser una versión distinta o por un error.

### Criterios de Reanudación

* El defecto encontrado el cual bloqueaba el proceso se resolvió, se integró a develop y se verifico con su prueba
* El servicio responde otra vez y confirma con una prueba de humo
* Se resuelven y se entregan las cuentas junto a su URL
* Se ejecuta la regresion sin fallas nuevas

## Entregables

| **Entregable**                                                                      | **Formato**      | **Responsable** | **Estado**        |
| ----------------------------------------------------------------------------------- | ---------------- | --------------- | ----------------- |
| Plan de Pruebas de Software (este documento)                                        | Word             | Esteban Negret  | V1.0 – 29/11/2026 |
| Matriz de pruebas unitarias (393 pruebas, 58 filas) sobre la plantilla del profesor | Excel            | Esteban Negret  | Entregada         |
| Encuesta de experiencia (Microsoft Forms) y resumen de sus respuestas               | Forms            | Esteban Negret  | Planificada       |
| Resultados de pruebas unitarias backend y Unity (EditMode y PlayMode)               | Markdown / Excel | Esteban Negret  | Entregados        |
| Resultados de rendimiento, carga y estrés (CSV de Locust y resumen)                 | CSV / Markdown   | Esteban Negret  | Entregados        |
| Resultados de seguridad (pytest) y reporte OWASP ZAP del 27/11/2026                 | Markdown / HTML  | Esteban Negret  | Entregados        |
| Código de las pruebas en el repositorio (rama test)                                 | Python / C#      | Esteban Negret  | Entregado         |

## Recursos

### &#x20;Requerimientos de Entornos – Hardware

* PC del tester el cual contenga Windows para poder ejecutar pytest, Locust, ZAP y Unity
* Equipos para estudiantes ya sean portatiles o de mesa para realizar las pruebas de aceptación, usabilidad y compatibilidad.
* Conexión a internet estable para lograr ingresar a la URL del simulador web y al backend de pruebas

### Requerimientos de Entornos – Software

| **Software**       | **Versión / detalle**                                                     | **Uso**                                        |
| ------------------ | ------------------------------------------------------------------------- | ---------------------------------------------- |
| Python y pytest    | Raíz del repositorio con pytest.ini (pythonpath=backend, testpaths=tests) | Pruebas del backend y de seguridad             |
| FastAPI y FakeDb   | Backend con base de datos simulada                                        | Pruebas sin tocar Firestore                    |
| Unity              | 6000.6.2f1 con NUnit Test Framework                                       | Pruebas EditMode y PlayMode                    |
| Navegadores        | Los que usen los participantes                                            | Pruebas de sistema y compatibilidad            |
| Git y GitHub       | Proyecto completo junto a sus ramas                                       | Control de versiones                           |
| Sistema desplegado | [https://mammosim.web.app](https://mammosim.web.app) y su backend         | Pruebas de sistema y aceptación                |
| Microsoft Excel    | Plantilla del profesor                                                    | Matriz y registro de resultados                |
| Microsoft Forms    | Encuesta de experiencia de uso                                            | Recolección de la opinión de los participantes |

### Herramientas de Pruebas Requeridas

| **Herramienta**           | **Propósito**                                                           |
| ------------------------- | ----------------------------------------------------------------------- |
| pytest                    | Ejecutar las pruebas del backend                                        |
| NUnit (Unity Test Runner) | Pruebas unitarias del simulador.                                        |
| Locust 2.47               | Rendimiento, carga y estrés.                                            |
| OWASP ZAP 2.17.0          | Escaneo activo de seguridad sobre la definición OpenAPI (24 endpoints). |
| Cobertura (pytest-cov)    | Medir cobertura del backend (98 % el 19/11/2026).                       |
| Microsoft Forms           | Recoger la experiencia de uso de los participantes                      |

### &#x20;Personal

| **Persona**                           | **Rol en el proyecto**    | **Participación en las pruebas**                                                                  |
| ------------------------------------- | ------------------------- | ------------------------------------------------------------------------------------------------- |
| Esteban Negret Zúñiga                 | Tester – Líder de Pruebas | Diseña, ejecuta y documenta las pruebas, registra errores para informarle al equipo de desarrollo |
| Marlin Yomara Pérez Huertas           | Desarrolladora            | Corrige defectos del backend y la API, aporta pruebas propias en backend/tests.                   |
| Luigi Alejandro Cubillos Riascos      | Diseñador                 | Autor del simulador Unity, corrige errores que sucedan en el frontend.                            |
| Alejandro Aguirre Quezada             | Analista                  | Revisa la trazabilidad de requisitos                                                              |
| Zaira Ramírez Mejía                   | Directora del Proyecto    | Provee cuentas para las pruebas y es la encargada de fusionar los pull requests a develop.        |
| Jair Enrique Sanclemente Castro       | Propietario del Proyecto  | Aprueba el plan y los resultados.                                                                 |
| Rosa Nury Zambrano Bermeo             | Representante de Usuarios | Verifica que los casos sean correctos                                                             |
| Estudiantes de Medicina (sem. 7 a 12) | Usuarios                  | Usan el sistema desplegado y responden la encuesta de experiencia en Microsoft Forms.             |

### Entrenamiento

* Para el equipo de pruebas se utilizó el test runner de unity, Locust y OWASP ZAP.
* A los estudiantes se les explica brevemente como utilizar la herramienta para que al prueben y reporten errores
* No se requiere de una capacitación extra para el equipo de desarrollo

## Planificación y Organización

### Procedimientos para las Pruebas

* **Preparar el entorno:** Se actualiza los ultimos cambios de la rama test con develop, instalar dependencias y comprobar /salud
* **Ejecutar el backend:** Dentro del repositorio se ejecuta el comando python –m pytest backend/tests tests y se registra el resultado
* **Ejecución del Unity:** Se ejecuta dentro del unity el test runner en EditMode y PlayMode sobre la simulación.
* **No funcionales:** Locust (10, 50 y 400 usuarios) y ZAP con escaneo activo después los resultados se guardan dentro de un CSV y se reporta en HTML a tests/rendimiento y tests/seguridad.
* **Pruebas con participantes:** Los usuarios utilizan el sistema desplegado, realizan los flujos de estudiante y docente, envían sus experiencias por medio de la encuesta a la directora del proyecto y las respuestas se analizan para mejorar la calidad del proyecto.
* **Registrar:** Se anotan los resultados de cada prueba con fecha incluida
* **Reportar defectos:** Se identifican y se informan al responsable para buscar una solución
* **Repetir pruebas:** Cuando se corrija el error, se repite la prueba buscando qué se solucionará completamente
* **Integrar:** Al finalizar el proceso se sube a la rama test, se abre PR hacia develop y la directora es la encargada de revisarlo y fusionarlo

### Matriz de Responsabilidades

| **Actividad**                                                  | **Zaira (DP)** | **Jair (PP)** | **Alejandro** | **Luigi** | **Marlin** | **Esteban** | **Rosa Nury** |
| -------------------------------------------------------------- | -------------- | ------------- | ------------- | --------- | ---------- | ----------- | ------------- |
| Elaborar el Plan de Pruebas                                    | A              | I             | C             | I         | I          | R           | I             |
| Aprobar el plan y los resultados                               | R              | A             | I             | I         | I          | C           | I             |
| Diseñar y ejecutar pruebas automatizadas                       | I              | I             | C             | C         | C          | R           | —             |
| Corregir defectos del backend                                  | I              | —             | I             | I         | R          | C           | —             |
| Corregir defectos de Unity / interfaz                          | I              | —             | C             | R         | C          | C           | —             |
| Entregar cuentas y entorno de pruebas                          | R              | I             | I             | I         | I          | C           | —             |
| Coordinar las pruebas con participantes y registrar resultados | I              | —             | C             | C         | C          | R           | C             |
| Revisar trazabilidad de requisitos                             | I              | —             | R             | —         | —          | C           | —             |

### Cronograma

| **Actividad**                                                               | **Fecha**                                        | **Estado**         |
| --------------------------------------------------------------------------- | ------------------------------------------------ | ------------------ |
| Pruebas unitarias del backend (328)                                         | 26/11/2026                                       | Ejecutada          |
| Pruebas unitarias de Unity, ciclo 2 (65)                                    | 27/11/2026                                       | Ejecutada          |
| Rendimiento, carga y estrés (Locust)                                        | 26/11/2026                                       | Ejecutada          |
| Seguridad: pytest y escaneo ZAP                                             | 27/11/2026                                       | Ejecutada          |
| Entrega del Plan de Pruebas V1.0                                            | 29/11/2026                                       | En curso           |
| PR de test a develop y fusión                                               | Por definir                                      | Pendiente          |
| Pruebas con participantes en el sistema desplegado: sistema, compatibilidad | Semana del 30/11 al 04/12/2026 (día por definir) | Planificada (H008) |
| Aceptación con estudiantes y encuesta de experiencia                        | Por definir                                      | Planificada (H009) |

### Premisas

* La rama develop se encuentra estable cuando se realicen las pruebas con participantes
* Las pruebas con participantes se realizan mediante este URL con el sistema desplegado [https://mammosim.web.app](https://mammosim.web.app).
* Los casos clínicos son públicos y anonimizados
* La matriz de trazabilidad v3.0 es la vigente

### Dependencias y Riesgos

Se utiliza la escala establecida dentro del Acta donde la probabilidad e impacto se mide de 1 a 5 donde nivel = probabilidad x impacto, los riesgos R03 y R04 del Acta se verificarán mediante las pruebas de aceptación, R01 y R02 se tratan con las pruebas de formato del JSON.

| **ID** | **Riesgo o dependencia**                                                                            | **P** | **I** | **Nivel** | **Respuesta**                                                                                  |
| ------ | --------------------------------------------------------------------------------------------------- | ----- | ----- | --------- | ---------------------------------------------------------------------------------------------- |
| RP01   | Defecto CP041 de Unity sin corregir                                                                 | 1     | 2     | 2         | Aceptado: gravedad baja, se acepta ya que los casos reales siempre traen preguntas y opciones. |
| RP02   | Cuentas de prueba o backend de pruebas no disponibles (dependencia con Zaira).                      | 3     | 4     | 12        | Solicitarlas ya y fijar fecha de entrega.                                                      |
| RP03   | Fecha de pruebas con estudiantes sin definir (restricción de tiempo).                               | 4     | 3     | 12        | Se hablará con los estudiantes y se mantendrá la encuesta lista.                               |
| RP04   | Rendimiento medido en local con FakeDb no representa producción.                                    | 3     | 3     | 9         | Se harán lecturas ligeras en el desplegado.                                                    |
| RP05   | En develop, 7 casos del JSON de Unity tienen dificultad vacía (ya corregido en la rama simulacion). | 3     | 3     | 9         | Se resuelve al integrar simulacion, mantener la prueba xfail.                                  |
| RP06   | Sin integración continua: la regresión depende de ejecución manual.                                 | 3     | 3     | 9         | Checklist de regresión por PR.                                                                 |
| RP07   | Cambios tardíos en develop rompen la suite.                                                         | 3     | 3     | 9         | Se repite la regresión completa antes de cada entrega.                                         |
| RP08   | Cabecera nosniff ausente; /docs y /openapi.json públicos; sin límite de solicitudes.                | 2     | 2     | 4         | Informar a Marlin, no bloquea la entrega.                                                      |

## Referencias

* Acta de Constitución del Proyecto MammoSim, v2.0, 11/10/2026.
* Matriz de trazabilidad de requisitos, v3.0 (21 requisitos, RF-001.1 a RNF-007.1).
* Plan de Gestión de la Calidad MammoSim, v1.0, 18/10/2026.
* Software Requirements Specification (SRS) MammoSim, v1.0 (ISO/IEC/IEEE 29148).
* Plan de Gestión del Alcance, Lista de Hitos y Plan de Gestión del Cronograma de MammoSim.
* Diseño de la base de datos (Firestore) de MammoSim.
* Matriz de pruebas unitarias MammoSim (plantilla del profesor) y resultados de Unity.
* Resultados de rendimiento, carga y estrés (Locust) y de seguridad (pytest y reporte OWASP ZAP del 27/11/2026).
* ONCO-IA USC 2026B y Formato de Proyectos TI 2026.
* Plantilla PMO Informática: Plan de Pruebas de Software.

## Glosario

| **Término**             | **Definición**                                                                                 |
| ----------------------- | ---------------------------------------------------------------------------------------------- |
| API                     | Interfaz que permite que el simulador y el servidor se comuniquen.                             |
| CP###                   | Identificador de caso de prueba en la matriz (por ejemplo, CP041).                             |
| EditMode / PlayMode     | Modos de prueba de Unity: sin ejecutar la escena y ejecutándola.                               |
| FakeDb                  | Base de datos simulada en memoria para probar sin Firestore.                                   |
| Firestore               | Base de datos no relacional de MammoSim.                                                       |
| Locust                  | Herramienta para generar usuarios simulados y medir carga.                                     |
| Regresión               | Repetir pruebas para comprobar que un cambio no dañó lo existente.                             |
| Encuesta de experiencia | Formulario de Microsoft Forms donde los participantes cuentan cómo les fue al usar el sistema. |
| xfail                   | Prueba que se espera que falle por un defecto conocido y registrado.                           |
| ZAP                     | OWASP Zed Attack Proxy: escáner de seguridad de aplicaciones web.                              |
