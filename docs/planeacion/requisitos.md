# Requisitos — Programa 3: Regresión lineal y correlación

## 1. Objetivo

Desarrollar una aplicación de consola en C# que permita calcular los parámetros de regresión lineal, correlación y predicción a partir de un conjunto de pares de datos numéricos, aplicando las prácticas del proceso PSP1.

## 2. Requisitos funcionales

| ID | Descripción |
|---|---|
| RF-01 | Permitir seleccionar un archivo de texto que contenga pares de valores numéricos (x, y). |
| RF-02 | Leer y almacenar los pares mediante una lista enlazada propia, adaptada del Programa 1. |
| RF-03 | Calcular la cantidad de pares y las medias de las variables x e y. |
| RF-04 | Calcular la pendiente de regresión β1. |
| RF-05 | Calcular el intercepto de regresión β0. |
| RF-06 | Calcular el coeficiente de correlación r. |
| RF-07 | Calcular el coeficiente de determinación r². |
| RF-08 | Solicitar un valor independiente xk y calcular la predicción yk. |
| RF-09 | Mostrar los resultados de los cálculos mediante la consola. |
| RF-10 | Informar los errores de lectura, formato o condiciones que impidan realizar los cálculos estadísticos. |

## 3. Requisitos no funcionales

| ID | Descripción |
|---|---|
| RNF-01 | Utilizar C# y .NET 10. |
| RNF-02 | Aplicar el estándar de codificación establecido en los programas anteriores. |
| RNF-03 | Aplicar el estándar de conteo de LOC versión 1.1. |
| RNF-04 | Utilizar una arquitectura modular con responsabilidades claramente definidas. |
| RNF-05 | Utilizar el punto como separador decimal, independientemente de la configuración regional. |
| RNF-06 | Mantener la precisión durante los cálculos y redondear únicamente los resultados presentados. |
| RNF-07 | Compilar sin errores ni advertencias. |
| RNF-08 | Verificar los cuatro casos oficiales de prueba y documentar sus resultados. |
| RNF-09 | Registrar los tiempos, defectos, estimaciones y propuestas de mejora siguiendo PSP1. |

## 4. Restricciones

- Reutilizar y adaptar la lista enlazada del Programa 1.
- No utilizar bibliotecas externas para realizar los cálculos estadísticos.
- Validar que existan al menos dos pares de datos.
- Rechazar valores no numéricos, infinitos o NaN.
- Detectar condiciones de varianza nula que impidan calcular la regresión o correlación.
- Evitar modificaciones en los proyectos originales de los programas anteriores.

## 5. Alcance

El programa incluirá la lectura de archivos, almacenamiento de pares, validación de datos, cálculos estadísticos y presentación de resultados.

No incluirá interfaces gráficas, bases de datos, servicios web, regresión múltiple ni funcionalidades adicionales que no estén contempladas en los requisitos.