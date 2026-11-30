# Pruebas y calidad

## Propósito

Esta carpeta reúne la documentación y las evidencias de las pruebas de MammoSim, el simulador web académico y experimental de la Universidad Santiago de Cali, proyecto ONCO-IA 2026B, en el que estudiantes de Medicina analizan casos clínicos de cáncer de mama con un agente tutor de IA.

Su propósito es verificar el cumplimiento de los requisitos de la matriz de trazabilidad v3.0 y los criterios de calidad del proyecto.

## Alcance

Se incluyen pruebas de:

* La API backend desarrollada en FastAPI.
* El simulador Unity, ubicado en `SimulacionUnity`.
* Los datos y el formato de los casos clínicos.
* El registro y la consulta de respuestas, decisiones y resultados.
* El sistema desplegado en [MammoSim](https://mammosim.web.app), según las actividades pendientes del plan de pruebas.

Quedan fuera del alcance la validación de la exactitud clínica de los casos, la precisión clínica del agente tutor, las pruebas de carga sobre producción y las auditorías formales de accesibilidad.

El alcance detallado se encuentra en el [plan de pruebas](plan-pruebas.md).

## Tipos de pruebas

| Tipo                        | Qué se verifica                                                                                | Herramientas                     | Estado reportado                                                           |
| --------------------------- | ---------------------------------------------------------------------------------------------- | -------------------------------- | -------------------------------------------------------------------------- |
| Unitarias y de API          | Comportamiento de funciones, validaciones y endpoints.                                         | pytest y NUnit                   | 393 pruebas reportadas; desglose en resultados.                            |
| Integración                 | Intercambio de información entre componentes y registro y consulta de decisiones y resultados. | pytest con FakeDb y sistema real | Parcial / planificada.                                                     |
| Sistema y aceptación        | Recorrido completo del usuario y cumplimiento de los requisitos.                               | Casos de prueba y participantes  | Planificadas.                                                              |
| Compatibilidad y usabilidad | Funcionamiento en los entornos previstos y comprensión del flujo y la retroalimentación.       | Participantes y Microsoft Forms  | Planificadas.                                                              |
| Regresión                   | Que los cambios no afecten funcionalidades existentes.                                         | pytest y NUnit                   | Recurrente; consultar las ejecuciones registradas.                         |
| Rendimiento, carga y estrés | Respuesta de la API de prueba bajo distintos niveles de carga.                                 | Locust                           | Ejecuciones reportadas sin fallos de solicitudes en el ambiente de prueba. |
| Seguridad                   | Validaciones de acceso y hallazgos del análisis de seguridad.                                  | pytest y OWASP ZAP               | Ejecuciones reportadas con un hallazgo de severidad baja.                  |

El total de pruebas reportadas no equivale al total de pruebas aprobadas. Los fallos, las pruebas ignoradas y los resultados `xfail` se detallan en [resultados-pruebas.md](resultados-pruebas.md).

Los resultados de rendimiento corresponden al ambiente documentado y no demuestran por sí solos el rendimiento del sistema en producción.

## Índice

| Archivo o carpeta                                                                                               | Contenido                                                                                          |
| --------------------------------------------------------------------------------------------------------------- | -------------------------------------------------------------------------------------------------- |
| [plan-pruebas.md](plan-pruebas.md)                                                                              | Estrategia, alcance, herramientas, ambientes, responsables y criterios de aceptación y suspensión. |
| [casos-prueba.md](casos-prueba.md)                                                                              | Casos de prueba vinculados a los requisitos, con precondiciones, pasos y resultados esperados.     |
| [resultados-pruebas.md](resultados-pruebas.md)                                                                  | Ejecuciones, resultados observados, métricas y estados.                                            |
| [registro-defectos.md](registro-defectos.md)                                                                    | Defectos identificados, severidad, prioridad, responsables y estado.                               |
| [Inventario de evidencias](https://github.com/MammoSim/MammoSim/tree/main/docs/04-pruebas/evidencias/README.md) | Capturas disponibles y originales pendientes de incorporar.                                        |

## Cómo ejecutar las pruebas

### Backend y seguridad

Desde la raíz del repositorio, con el entorno virtual activado, instala las dependencias:

```powershell
python -m pip install -r backend/requirements.txt
python -m pip install pytest pytest-cov locust uvicorn
```

Ejecuta las pruebas:

```powershell
python -m pytest backend/tests tests
```

Para obtener el reporte de cobertura:

```powershell
python -m pytest backend/tests tests --cov=backend/app --cov-report=term-missing
```

### Unity

1. Abre el proyecto `SimulacionUnity` con la versión de Unity indicada en su configuración. El plan de pruebas referencia Unity `6000.6.2f1`.
2. Abre **Window > General > Test Runner**.
3. Ejecuta las pruebas de **EditMode** y **PlayMode**.
4. Registra los resultados y conserva las evidencias correspondientes.

### Rendimiento, carga y estrés

Desde `tests/rendimiento`, inicia la API de prueba:

```powershell
python -m uvicorn servidor_prueba:app --port 8000
```

En otra terminal, desde la raíz del repositorio, ejecuta:

```powershell
python -m locust -f tests/rendimiento/locustfile.py --host http://127.0.0.1:8000
```

Utiliza el ambiente de prueba documentado. Estos comandos no deben dirigirse al servicio de producción para ejecutar cargas sin coordinación previa.

## Registro de resultados y evidencias

Cada caso de prueba debe incluir:

* Identificador y requisito asociado.
* Precondiciones y datos de prueba.
* Pasos de ejecución.
* Resultado esperado.

Por cada ejecución se registrarán:

* Fecha y versión o commit probado.
* Ambiente y herramienta utilizada.
* Resultado observado.
* Estado: **Pendiente**, **Aprobada**, **Fallida** o **Bloqueada**.
* Enlace a la evidencia y al defecto o issue asociado, cuando corresponda.

Las pruebas ignoradas y los resultados `xfail` deben registrarse explícitamente, sin contabilizarlos como pruebas aprobadas.

Las evidencias se almacenan en [evidencias/](https://github.com/MammoSim/MammoSim/tree/main/docs/04-pruebas/evidencias/README.md) y deben poder relacionarse con la ejecución o el caso de prueba correspondiente.

## Equipo

| Integrante                | Rol                       |
| ------------------------- | ------------------------- |
| Esteban Negret Zúñiga     | Tester y líder de pruebas |
| Marlin Pérez Huertas      | Desarrolladora            |
| Luigi Cubillos Riascos    | Diseñador                 |
| Alejandro Aguirre Quezada | Analista                  |
| Zaira Ramírez Mejía       | Directora del proyecto    |
| Jair Sanclemente Castro   | Propietario del proyecto  |
