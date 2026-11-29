# Postmortem — Programa 3: Regresión lineal y correlación

## 1. Objetivo

Evaluar los resultados obtenidos durante el desarrollo del Programa 3 mediante la comparación entre los valores planificados y reales, el análisis de los defectos, la medición del tamaño y la identificación de oportunidades de mejora del proceso PSP.

## 2. Descripción del programa

El Programa 3 consiste en una aplicación de consola desarrollada en C# que permite calcular los parámetros de regresión lineal, el coeficiente de correlación, el coeficiente de determinación y la predicción de un valor dependiente a partir de un conjunto de pares de datos.

Para almacenar los datos se reutilizaron y adaptaron las clases Nodo y ListaEnlazada desarrolladas en el Programa 1.

Durante el desarrollo se aplicaron los estándares de codificación y conteo de LOC establecidos previamente, junto con el método de estimación PROBE.

## 3. Evaluación de la planificación

El esfuerzo inicialmente planificado fue de 360 minutos, mientras que el esfuerzo real fue de 345 minutos.

La diferencia fue de 15 minutos menos respecto a la estimación inicial, equivalente a un error de estimación del -4.17 %.

| Indicador | Planificado | Real |
|---|---:|---:|
| Tiempo total | 360 min | 345 min |
| Tamaño total | 149 LOC | 216 LOC |
| LOC añadidas y modificadas | 130 | 197 |
| Tiempo de Postmortem | 30 min | 31 min |

Aunque el tiempo real fue cercano al estimado, el tamaño del programa superó considerablemente la planificación inicial.

## 4. Evaluación del tamaño

La medición realizada mediante ContadorLOC permitió identificar ocho clases, 16 métodos y constructores, ocho LOC externas y un total de 216 LOC lógicas.

De acuerdo con la clasificación PSP, el programa contiene 22 LOC base, tres modificadas y 194 añadidas, obteniendo un total de 197 LOC añadidas y modificadas.

El error de estimación del tamaño total fue del 44.97 %, mientras que el error de estimación de las LOC añadidas y modificadas fue del 51.54 %.

Estos resultados indican la necesidad de mejorar la estimación de la complejidad de los componentes durante el diseño conceptual.

## 5. Evaluación de la calidad

Durante el desarrollo se registraron cinco defectos, distribuidos entre las fases de Diseño y Código.

Los cinco defectos registrados fueron removidos antes de iniciar Compilación.

El tiempo total dedicado a su reparación fue de 14 minutos, con un promedio de 2.8 minutos por defecto.

No se reportaron nuevos defectos durante Compilación ni Pruebas.

La compilación final fue reportada con cero errores y cero advertencias.

## 6. Evaluación de las pruebas

Se ejecutaron 21 casos de prueba, distribuidos de la siguiente manera:

- Cuatro casos oficiales establecidos en la guía PSP.
- Siete casos definidos durante las trazas de escritorio.
- Diez casos complementarios de validación y manejo de errores.

Los resultados reportados coincidieron con los valores esperados, obteniendo una aprobación del 100 % de los casos ejecutados.

Esto permite establecer que el programa cumple los criterios evaluados, aunque no garantiza la ausencia de defectos no detectados.

## 7. Evaluación de la productividad

La productividad calculada sobre las LOC añadidas y modificadas fue de 34.26 LOC por hora.

La densidad de defectos fue de 25.38 defectos por KLOC añadidas y modificadas, mientras que la cantidad de defectos por hora fue de 0.87.

El tiempo dedicado a la reparación de defectos representó el 4.06 % del esfuerzo total del proyecto.

## 8. Lecciones aprendidas

La utilización de una lista enlazada desarrollada previamente permitió reutilizar componentes y reducir la necesidad de implementar nuevas estructuras de almacenamiento.

La revisión de código antes de Compilación permitió identificar problemas de implementación y validación antes de ejecutar el programa.

La elaboración de trazas de escritorio facilitó la comprobación de los algoritmos estadísticos y la preparación de los casos de prueba.

El uso de PROBE permitió realizar una estimación estructurada a partir de datos históricos. Sin embargo, la diferencia entre el tamaño planificado y el real demuestra que todavía es necesario mejorar la clasificación de los componentes y la estimación de su complejidad.

El hecho de haber utilizado menos tiempo del planificado no justifica reducir automáticamente las estimaciones de los siguientes programas.

## 9. Propuestas de mejora

Como resultado del análisis del proceso se establecieron cuatro propuestas de mejora:

1. Verificar la configuración del entorno durante Planificación.
2. Comprobar la integridad de las clases durante Código.
3. Mejorar la codificación de las evidencias y completar oportunamente la documentación.
4. Actualizar los datos históricos y mejorar la precisión de las estimaciones PROBE.

Las acciones y criterios de seguimiento se encuentran documentados en el archivo pip.md.

## 10. Observaciones de cierre

El informe parcial de PSP Tracker no incluye el tiempo final de Postmortem ni el tamaño real. Estos valores se incorporaron posteriormente a partir de los registros y mediciones finales.

Se identificó una discrepancia en el cálculo automático del tamaño estimado de PSP Tracker. Para el análisis se conservaron los valores establecidos mediante las fórmulas PSP, sin modificar artificialmente la estimación inicial.

La unificación de la versión de .NET utilizada y documentada no cuenta con una confirmación independiente.

## 11. Conclusión

El desarrollo del Programa 3 permitió aplicar los conceptos de regresión lineal y correlación, reutilizar componentes de proyectos anteriores y utilizar PROBE como método de estimación.

Se consolidaron los tiempos de las siete fases del proceso, la medición del tamaño real, los defectos registrados y los resultados de las pruebas.

Aunque se obtuvo una estimación de tiempo cercana al esfuerzo real y resultados satisfactorios en las pruebas, la estimación del tamaño continúa siendo un aspecto que requiere mejora.

Los resultados obtenidos se incorporarán al historial personal PSP y servirán como referencia para la planificación y el desarrollo del Programa 4.