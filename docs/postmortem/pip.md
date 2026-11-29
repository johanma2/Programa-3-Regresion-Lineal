# Propuestas de mejora del proceso (PIP) — Programa 3

## 1. Objetivo

Identificar oportunidades de mejora a partir de los problemas y resultados observados durante el desarrollo del Programa 3, estableciendo acciones aplicables a los siguientes proyectos PSP.

## 2. Propuestas de mejora

### PIP-01 — Verificación del entorno de desarrollo

**Prioridad:** Alta.

**Problema:** Se identificó una diferencia entre la plataforma documentada y la versión utilizada para compilar el programa.

**Propuesta de mejora:** Verificar la versión del SDK y el TargetFramework durante la fase de Planificación.

**Acciones:**

- Consultar la versión del SDK instalado.
- Revisar la configuración del archivo del proyecto.
- Registrar la plataforma utilizada en los requisitos.
- Comprobar la coherencia entre el entorno y la documentación.

**Criterio de seguimiento:** Verificar que la plataforma documentada coincida con la utilizada antes de comenzar la implementación del siguiente programa.

### PIP-02 — Verificación de la integridad de las clases

**Prioridad:** Media.

**Problema:** Durante Código se presentó una duplicación de la clase ParDatos y la ausencia de la implementación de Nodo.

**Propuesta de mejora:** Verificar cada clase inmediatamente después de implementarla.

**Acciones:**

- Comparar los archivos creados con el diseño detallado.
- Comprobar los nombres de las clases y sus archivos.
- Revisar las dependencias entre componentes.
- Identificar clases duplicadas o faltantes antes de continuar.

**Criterio de seguimiento:** Comprobar que todas las clases definidas en el diseño estén implementadas correctamente antes de finalizar Código.

### PIP-03 — Calidad de las evidencias y documentación

**Prioridad:** Media.

**Problema:** Las evidencias presentaron caracteres mal codificados y algunos documentos conservaron campos pendientes después de finalizar sus respectivas fases.

**Propuesta de mejora:** Estandarizar la codificación UTF-8 y completar los registros documentales al finalizar cada fase.

**Acciones:**

- Configurar la terminal para utilizar UTF-8.
- Revisar la legibilidad de las evidencias.
- Actualizar los documentos con resultados reales.
- Verificar la documentación antes de realizar cada commit.

**Criterio de seguimiento:** Comprobar que las evidencias sean legibles y que los documentos no contengan campos pendientes injustificados.

### PIP-04 — Precisión de las estimaciones PROBE

**Prioridad:** Alta.

**Problema:** La estimación mediante PROBE subestimó el tamaño añadido y modificado del programa en un 51.54 %.

**Propuesta de mejora:** Actualizar el historial de tamaños relativos y considerar la complejidad de las validaciones, excepciones y operaciones matemáticas durante la estimación.

**Acciones:**

- Incorporar las mediciones reales del Programa 3 al historial.
- Actualizar la tabla de tamaños relativos.
- Evaluar la complejidad de cada componente durante el diseño conceptual.
- Considerar las validaciones y el manejo de errores dentro del tamaño estimado.
- Comparar las estimaciones con los resultados reales al finalizar cada proyecto.

**Criterio de seguimiento:** Comparar el error de estimación A&M del Programa 4 con el 51.54 % obtenido en el Programa 3.

## 3. Resumen de propuestas

| ID | Propuesta | Prioridad |
|---|---|---|
| PIP-01 | Verificación del entorno de desarrollo | Alta |
| PIP-02 | Verificación de la integridad de las clases | Media |
| PIP-03 | Calidad de las evidencias y documentación | Media |
| PIP-04 | Precisión de las estimaciones PROBE | Alta |

## 4. Seguimiento

Las primeras tres propuestas se encuentran registradas en el informe parcial de PSP Tracker. La cuarta se incorpora a partir del análisis final del tamaño real del programa.

Las cuatro propuestas deberán considerarse durante la planificación y ejecución del Programa 4.