# Pruebas de software – MammoSim

## Propósito

Esta carpeta reúne la documentación y las evidencias de las pruebas de MammoSim, el simulador web académico y experimental (Universidad Santiago de Cali, ONCO-IA 2026B) en el que estudiantes de Medicina analizan casos clínicos de cáncer de mama con un agente tutor de IA. Sirve para comprobar que el sistema cumple los requisitos de la matriz de trazabilidad v3.0 y los criterios de calidad del proyecto.

## Alcance

- **Se prueba:** la API backend (FastAPI, 23 endpoints), el simulador Unity (`SimulacionUnity`), los datos de los casos y, en la fase pendiente, el sistema desplegado en https://mammosim.web.app.
- **No se prueba:** la exactitud clínica de los casos, la precisión del modelo de IA, cargas sobre producción ni auditorías formales de accesibilidad. Detalle en el plan de pruebas.

## Tipos de pruebas

| Tipo | Herramienta | Estado |
|---|---|---|
| Unitarias y de API (funcionales) | pytest, NUnit | Ejecutadas: 393 pruebas |
| Integración | pytest (FakeDb) y sistema real | Parcial / planificada |
| Sistema, aceptación, compatibilidad y usabilidad | Participantes + Microsoft Forms | Planificadas |
| Regresión | pytest + NUnit | Continua |
| Rendimiento, carga y estrés | Locust | Ejecutadas, 0 fallos |
| Seguridad | pytest + OWASP ZAP | Ejecutadas, 1 hallazgo bajo |

## Índice

| Archivo | Contenido |
|---|---|
| [plan-pruebas.md](plan-pruebas.md) | Estrategia, alcance, herramientas, ambiente, responsables, criterios de aceptación y suspensión. |
| [casos-prueba.md](casos-prueba.md) | 68 casos de prueba vinculados a los requisitos. |
| [resultados-pruebas.md](resultados-pruebas.md) | Resultados reales, métricas y estados. |
| [registro-defectos.md](registro-defectos.md) | Defectos con severidad, prioridad, responsable y estado. |
| [evidencias/](evidencias/) | Reporte y capturas de OWASP ZAP, CSV y capturas de Locust, cobertura, capturas del Test Runner de Unity, `locustfile.py` y resúmenes de seguridad y rendimiento. |

## Cómo ejecutar las pruebas

Desde la raíz del repositorio:

```
pip install pytest pytest-cov locust uvicorn
python -m pytest backend/tests tests                 # backend y seguridad
python -m pytest backend/tests tests --cov=backend/app --cov-report=term-missing   # cobertura
```

- **Unity:** abrir `SimulacionUnity` en Unity 6000.6.2f1 y usar Window > General > Test Runner (EditMode y PlayMode).
- **Rendimiento:** levantar la API de prueba (`python -m uvicorn servidor_prueba:app --port 8000` dentro de `tests/rendimiento`) y ejecutar `python -m locust -f tests/rendimiento/locustfile.py --host http://127.0.0.1:8000`.

## Equipo

Esteban Negret Zúñiga (Tester, líder de pruebas), Marlin Pérez Huertas (Desarrolladora), Luigi Cubillos Riascos (Diseñador), Alejandro Aguirre Quezada (Analista), Zaira Ramírez Mejía (Directora del Proyecto) y Jair Sanclemente Castro (Propietario del Proyecto).
