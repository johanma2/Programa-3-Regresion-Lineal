# Revisión final del diseño — Programa 3

## 1. Objetivo

Verificar la coherencia, integridad y corrección del diseño del Programa 3 antes de iniciar la implementación.

## 2. Documentos objeto de revisión

- Requisitos funcionales y no funcionales.
- Diseño conceptual.
- Arquitectura.
- Diseño detallado de clases.
- Diagrama de clases UML.
- Diagrama de flujo.
- Pseudocódigo.
- Trazas de escritorio.
- Estándares de codificación y conteo de LOC.
- Estimación PROBE.

## 3. Criterios de revisión

| Criterio | Estado |
|---|---|
| Correspondencia entre requisitos y diseño | Por verificar |
| Distribución de responsabilidades | Por verificar |
| Reutilización de componentes del Programa 1 | Por verificar |
| Coherencia de atributos y métodos | Por verificar |
| Relaciones entre clases | Por verificar |
| Corrección de las fórmulas matemáticas | Por verificar |
| Validaciones de entrada | Por verificar |
| Manejo de condiciones matemáticas especiales | Por verificar |
| Coherencia del pseudocódigo | Por verificar |
| Trazas de escritorio | Por verificar |
| Cumplimiento de estándares | Por verificar |

## 4. Hallazgos

| ID | Hallazgo | Acción correctiva | Estado |
|---|---|---|---|
| H-01 | Ajuste del coeficiente R sin tolerancia numérica. | Incorporar validación previa al ajuste. | Pendiente |
| H-02 | Pseudocódigo incompleto de ConsolaUI. | Documentar los algoritmos faltantes. | Pendiente |
| H-03 | Validación duplicada de cantidad mínima. | Justificar su conservación por separación de responsabilidades. | Justificado |
| H-04 | Un método adicional respecto a PROBE. | Conservar la estimación original y evaluar en Postmortem. | Informativo |

## 5. Control de alcance

El diseño contempla ocho clases y dieciséis métodos y constructores.

La estimación inicial contemplaba quince métodos y constructores, incluyendo los componentes reutilizados.

Esta diferencia no modifica el alcance funcional del programa y se conservará como información para evaluar la precisión de la estimación.

## 6. Control de defectos

Los defectos identificados durante la revisión deberán registrarse en PSP Tracker, indicando su tipo, fase de inyección, fase de eliminación, descripción y tiempo real de reparación.

## 7. Limitaciones

Las trazas de escritorio corresponden a simulaciones manuales. No constituyen pruebas de ejecución del software.

La compilación, el conteo definitivo de LOC, los cuatro casos oficiales y las pruebas complementarias se realizarán en sus respectivas fases.

## 8. Resultado de la revisión

- Tiempo real de revisión: pendiente de registrar.
- Defectos corregidos: pendiente de confirmar.
- Hallazgos pendientes: pendiente de confirmar.
- Estado final del diseño: pendiente de aprobación.

El diseño podrá aprobarse cuando se hayan verificado los criterios de revisión y resuelto los hallazgos que afecten la implementación.