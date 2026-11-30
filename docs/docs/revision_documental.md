# Revisión documental y pendientes de entrega

Revisión de archivos Markdown, estructura y destinos de enlaces locales. No incluye nueva ejecución de pruebas, verificación clínica, comprobación de enlaces externos privados ni auditoría de producción.

## Pendientes para la entrega

| Hallazgo                                                                                                                          | Acción requerida                                                                                                                                                           |
| --------------------------------------------------------------------------------------------------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| 01-gestion enumera acta y planes como realizados, pero solo contiene README.md y no ofrece enlaces a esos entregables.            | Incorporar versiones aprobadas o enlaces accesibles, fecha, responsable y ubicación. No se presume que los documentos no existan fuera del repositorio.                    |
| La matriz de trazabilidad v3.0 y el SRS se mencionan, pero no están anexos ni enlazados en 02-requisitos.                         | Identificar las fuentes aprobadas y revisar la correspondencia de identificadores, criterios y casos de prueba.                                                            |
| Los resultados tabulan 327 aprobadas de backend y 144 de seguridad, pero luego indican un combinado de 459 aprobadas y 2 xfailed. | Confirmar con el tester el conjunto, commit y comando de cada ejecución. No sumar suites sin descartar solapamientos ni sustituir los resultados originales sin evidencia. |
| Se mencionan resultados\_seguridad.md, reporte\_zap\_2026-11-27.html y CSV que no están en evidencias.                            | Recuperar los originales del tester o limitar explícitamente el alcance de la entrega a las capturas disponibles.                                                          |
| Unos documentos enumeran 23 endpoints y el escaneo cita 24.                                                                       | Aclarar versión y criterio de conteo (por ejemplo, salud y rutas auxiliares) con el contrato OpenAPI probado.                                                              |
| Las pruebas conservan referencias a commits y ramas anteriores, defectos abiertos y casos ignorados.                              | Reejecutar sobre el candidato de entrega y agregar un nuevo ciclo; no convertir resultados históricos en aprobaciones actuales.                                            |
| Se conserva código/proyectos Unity bajo rutas distintas.                                                                          | Confirmar cuál genera el build publicado y registrar versión de Unity, escena y commit.                                                                                    |
| Falta evidencia de aceptación, compatibilidad y usabilidad final según los reportes.                                              | Mantener estado planificado hasta registrar resultados reales y aprobación correspondiente.                                                                                |

## Cambios documentales de esta revisión

* Arquitectura diferenciada entre React, Unity, API, tutor basado en reglas, Authentication y Firestore.
* Guía backend actualizada para retirar el inventario obsoleto de endpoints 501 y referencias de rutas anteriores.
* Sección de operación con ejecución local, variables, exportación Unity y publicación.
* Inventario de evidencias disponibles y referencias ausentes explícitas.
* Índices con rutas locales verificables.

## Cierre de revisión

* [ ] Gestión y requisitos enlazan sus fuentes aprobadas.
* [ ] Tester aclara totales y entrega evidencias originales faltantes.
* [ ] Se registra el ciclo de pruebas del candidato a main y sus limitaciones.
* [ ] Se identifica el build Unity publicado y se verifica el flujo con curso.
* [ ] Se revisan rutas, atribución de modelos y ausencia de secretos en los archivos a integrar.
* [ ] El equipo revisa el PR develop → main y documenta pendientes aceptados.
