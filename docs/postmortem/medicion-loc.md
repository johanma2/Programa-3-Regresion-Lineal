# Medición del tamaño real — Programa 3

## 1. Objetivo

Determinar el tamaño real del Programa 3 mediante el estándar de conteo de líneas lógicas de código establecido en el Programa 2.

## 2. Método de medición

Se utilizó la herramienta ContadorLOC desarrollada en el Programa 2 para analizar el directorio RegresionLineal.

El conteo se realizó siguiendo el estándar de LOC para C#, excluyendo comentarios, líneas vacías y elementos que no representan instrucciones lógicas.

## 3. Resultados por clase

| Clase | Métodos y constructores | LOC |
|---|---:|---:|
| CalculadoraRegresion | 4 | 84 |
| ConsolaUI | 4 | 28 |
| LectorArchivoPares | 2 | 24 |
| ListaEnlazada | 2 | 16 |
| Nodo | 1 | 6 |
| ParDatos | 1 | 6 |
| Program | 1 | 28 |
| ResultadoRegresion | 1 | 16 |
| LOC externas | 0 | 8 |
| **Total** | **16** | **216** |

- Archivos analizados: 8.
- Partes identificadas: 8.
- Métodos y constructores: 16.
- LOC externas: 8.
- LOC lógicas totales: 216.

## 4. Clasificación del tamaño PSP

| Indicador | Planificado | Real |
|---|---:|---:|
| Base (B) | 22 | 22 |
| Eliminadas (D) | 0 | 0 |
| Modificadas (M) | 3 | 3 |
| Añadidas (A) | 127 | 194 |
| Reutilizadas adicionales (R) | 0 | 0 |
| Añadidas y modificadas (A&M) | 130 | 197 |
| Tamaño total (T) | 149 | 216 |

Las líneas base corresponden a las clases Nodo y ListaEnlazada reutilizadas del Programa 1. La clasificación de las tres líneas modificadas corresponde a la adaptación de estas clases para almacenar objetos ParDatos.

## 5. Verificación de resultados

Tamaño total:

T = B − D + A + R

T = 22 − 0 + 194 + 0 = 216 LOC.

Líneas añadidas y modificadas:

A&M = A + M

A&M = 194 + 3 = 197 LOC.

## 6. Comparación con la estimación

| Indicador | Resultado |
|---|---:|
| Tamaño total planificado | 149 LOC |
| Tamaño total real | 216 LOC |
| Desviación absoluta | +67 LOC |
| Error de estimación total | +44.97 % |
| A&M planificadas | 130 LOC |
| A&M reales | 197 LOC |
| Error de estimación A&M | +51.54 % |

## 7. Observación sobre PSP Tracker

El cálculo automático del tamaño estimado en PSP Tracker muestra 127 LOC, sin reflejar las 22 LOC base correspondientes a los componentes reutilizados.

Para el análisis del proyecto se conservan los valores obtenidos mediante las fórmulas PSP: 149 LOC planificadas y 216 LOC reales.

## 8. Conclusión

El Programa 3 tiene un tamaño real de 216 LOC lógicas, de las cuales 197 corresponden a líneas añadidas y modificadas según la clasificación PSP.

La implementación superó la estimación inicial, por lo que estas mediciones se incorporarán al historial utilizado para mejorar las estimaciones de los siguientes programas.