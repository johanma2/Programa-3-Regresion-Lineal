# Diseño conceptual — Programa 3

## Objetivo

Identificar los componentes necesarios para desarrollar el programa de regresión lineal y correlación, establecer sus responsabilidades generales y facilitar la estimación del tamaño mediante PROBE.

## Componentes

| Componente | Responsabilidad | Origen |
|---|---|---|
| Nodo | Almacenar un par de datos y la referencia al siguiente nodo. | Programa 1, modificado |
| ListaEnlazada | Almacenar y recorrer los pares de datos. | Programa 1, modificado |
| ParDatos | Representar los valores x e y. | Nuevo |
| LectorArchivoPares | Leer y validar los datos del archivo. | Nuevo |
| CalculadoraRegresion | Realizar los cálculos de regresión, correlación y predicción. | Nuevo |
| ResultadoRegresion | Almacenar los resultados estadísticos. | Nuevo |
| ConsolaUI | Gestionar la entrada y salida de información. | Nuevo |
| Program | Coordinar la ejecución del programa. | Nuevo |

## Flujo conceptual

1. Solicitar la ruta del archivo.
2. Leer y validar los pares de datos.
3. Almacenar los pares en la lista enlazada.
4. Solicitar el valor independiente para la predicción.
5. Verificar las condiciones matemáticas necesarias.
6. Calcular los parámetros estadísticos.
7. Calcular el valor predicho.
8. Presentar los resultados.

## Reutilización

Se utilizará como base la implementación de Nodo y ListaEnlazada del Programa 1, adaptando el almacenamiento de valores individuales al almacenamiento de pares de datos.

El contador de LOC del Programa 2 se utilizará como herramienta externa de medición.

## Alcance

Se mantendrá una arquitectura sencilla y modular, evitando funcionalidades que no sean necesarias para cumplir los requisitos del programa.

El diseño detallado de clases, métodos, atributos y algoritmos se realizará durante la fase de Diseño.