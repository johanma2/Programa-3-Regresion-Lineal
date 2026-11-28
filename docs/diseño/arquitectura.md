# Arquitectura — Programa 3: Regresión lineal y correlación

## 1. Objetivo

Definir la organización del programa y la distribución de responsabilidades entre sus componentes, garantizando una implementación modular, comprensible y verificable.

## 2. Arquitectura

Se utilizará una arquitectura modular orientada a objetos, desarrollada en C# como aplicación de consola sobre .NET 10.

## 3. Componentes

| Componente | Responsabilidad |
|---|---|
| Program | Coordinar el flujo de ejecución. |
| ConsolaUI | Gestionar las entradas y salidas por consola. |
| LectorArchivoPares | Leer y validar los pares de datos del archivo. |
| ParDatos | Representar un par de valores independientes y dependientes. |
| Nodo | Almacenar un par de datos y la referencia al siguiente nodo. |
| ListaEnlazada | Almacenar los pares de datos en el orden de lectura. |
| CalculadoraRegresion | Realizar los cálculos estadísticos y la predicción. |
| ResultadoRegresion | Almacenar los resultados de los cálculos. |

## 4. Flujo de ejecución

1. Obtener la ruta del archivo.
2. Leer y validar los pares de datos.
3. Almacenar los datos en la lista enlazada.
4. Obtener el valor independiente para la predicción.
5. Validar las condiciones necesarias para los cálculos.
6. Calcular los parámetros de regresión y correlación.
7. Calcular el valor predicho.
8. Presentar los resultados mediante la interfaz de consola.

## 5. Reutilización

Se adaptarán las clases Nodo y ListaEnlazada del Programa 1 para almacenar objetos de tipo ParDatos.

Se conservará la lógica de inserción mediante referencias a la cabeza y cola de la lista, manteniendo una complejidad temporal O(1) por inserción.

## 6. Decisiones arquitectónicas

- Separar la lectura de archivos, los cálculos y la presentación de resultados.
- Utilizar una lista enlazada propia para almacenar los datos.
- No utilizar bibliotecas externas para realizar los cálculos estadísticos.
- Mantener la precisión durante los cálculos y redondear únicamente al presentar los resultados.
- Aplicar los estándares de codificación y conteo de LOC establecidos durante Planificación.
- Evitar funcionalidades adicionales que no correspondan a los requisitos.

## 7. Dependencias

Program coordinará ConsolaUI, LectorArchivoPares y CalculadoraRegresion.

LectorArchivoPares construirá la ListaEnlazada.

ListaEnlazada utilizará objetos Nodo, los cuales almacenarán objetos ParDatos.

CalculadoraRegresion procesará la ListaEnlazada y devolverá un objeto ResultadoRegresion.