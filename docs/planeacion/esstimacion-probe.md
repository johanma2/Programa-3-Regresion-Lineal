# Estimación PROBE — Programa 3

## 1. Objetivo

Estimar el tamaño y esfuerzo del Programa 3, correspondiente al cálculo de regresión lineal y correlación, utilizando el método PROBE y los datos históricos de los programas anteriores.

## 2. Datos históricos

| Indicador | Programa 1 | Programa 2 |
|---|---:|---:|
| LOC planificadas | No aplica | 190 |
| LOC reales registradas | 128 | 838 |
| LOC medidas con el estándar v1.1 | 120 | 838 |
| Tiempo real en minutos | 336 | 494 |
| Productividad recalculada (LOC/h) | 21,43 | 101,78 |

El Programa 1 fue desarrollado bajo PSP0, por lo que no se realizó una estimación inicial de tamaño.

## 3. Tabla de tamaños relativos

La tabla se construyó mediante el análisis de los programas anteriores con el contador de LOC del Programa 2 y la verificación de la media y desviación estándar mediante el Programa 1.

| Categoría | LOC por elemento |
|---|---:|
| Muy pequeño | 2,97 |
| Pequeño | 5,46 |
| Mediano | 10,02 |
| Grande | 18,39 |
| Muy grande | 33,76 |

## 4. Estimación de partes nuevas

| Componente | Elementos | Tamaño relativo | LOC estimadas |
|---|---:|---|---:|
| ParDatos | 1 | P | 5,46 |
| LectorArchivoPares | 2 | G | 36,78 |
| CalculadoraRegresion | 4 | M | 40,08 |
| ResultadoRegresion | 1 | M | 10,02 |
| ConsolaUI | 3 | P | 16,38 |
| Program | 1 | G | 18,39 |
| Total | 12 | | 127,11 |

Se redondea el tamaño añadido a 127 LOC.

## 5. Código base

| Componente | LOC base | LOC modificadas estimadas |
|---|---:|---:|
| Nodo | 6 | 2 |
| ListaEnlazada | 16 | 1 |
| Total | 22 | 3 |

No se prevé eliminar código ni incorporar componentes adicionales sin modificaciones.

## 6. Selección del método

Se selecciona el método D de PROBE para la estimación del tamaño, debido a la disponibilidad limitada de datos históricos comparables.

Los métodos A y B no son aplicables porque no se dispone de suficientes observaciones para realizar una regresión confiable.

El método C para tamaño no se considera adecuado porque solamente el Programa 2 dispone de una estimación inicial de LOC y presenta una diferencia considerable entre el tamaño planificado y el real.

La estimación se fundamenta en el diseño conceptual, los tamaños relativos calculados y el juicio sobre la complejidad de cada componente.

## 7. Tamaño proyectado

| Categoría | Símbolo | LOC |
|---|---|---:|
| Base | B | 22 |
| Eliminadas | D | 0 |
| Modificadas | M | 3 |
| Añadidas | A | 127 |
| Reutilizadas | R | 0 |
| Proxies estimados | E | 130 |
| Añadidas y modificadas proyectadas | P | 130 |
| Tamaño total | T | 149 |

T = P + B − D − M + R

T = 130 + 22 − 0 − 3 + 0 = 149 LOC.

## 8. Estimación del esfuerzo

Se utiliza como referencia principal la productividad del Programa 1, debido a su similitud con el Programa 3.

Productividad = 120 / (336 / 60) = 21,43 LOC/h.

Tiempo estimado = 130 / 21,43 = 6,07 horas.

Se establece un tiempo planificado de 360 minutos, equivalente a seis horas.

## 9. Rango de esfuerzo

A partir de las productividades históricas mínima y máxima se obtiene un rango orientativo de aproximadamente 77 a 364 minutos.

Este rango no constituye un intervalo estadístico de predicción del 70 %, debido a que no se dispone de suficientes datos para aplicar los métodos de regresión.

## 10. Limitaciones

La estimación se basa en dos proyectos históricos, con diferencias de complejidad y productividad.

La cantidad de métodos, los tamaños relativos y las modificaciones previstas corresponden al diseño conceptual y podrán diferir de los resultados reales.

Las mediciones originales de los programas anteriores se conservarán sin modificaciones.

Durante el Postmortem se compararán las estimaciones con los resultados reales y se incorporarán los nuevos datos al historial PSP.