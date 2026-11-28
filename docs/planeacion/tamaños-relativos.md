# Tabla de tamaños relativos — Programa 3

## 1. Objetivo

Establecer una tabla de tamaños relativos basada en los datos históricos de los programas anteriores para utilizarla en la estimación PROBE del Programa 3.

## 2. Método

Se utilizó el contador de LOC desarrollado en el Programa 2 para analizar el código fuente de los programas 1 y 2 bajo el estándar de conteo v1.1.

Para cada clase con al menos un método o constructor, se dividieron sus LOC lógicas entre el número de métodos y constructores. Posteriormente, se calculó el logaritmo natural de cada resultado.

Se excluyeron las partes que no contienen métodos y las LOC externas a las clases.

## 3. Mediciones históricas

| Indicador | Programa 1 | Programa 2 |
|---|---:|---:|
| LOC registradas originalmente | 128 | 838 |
| LOC medidas actualmente | 120 | 838 |
| Métodos y constructores | 11 | 54 |
| Partes | 7 | 11 |
| Archivos analizados | 7 | 9 |
| Observaciones válidas | 7 | 8 |

## 4. Datos estadísticos calculados

- Cantidad de observaciones: 15.
- Media logarítmica: 2,3041968184.
- Desviación estándar muestral: 0,6075860595.

Los datos de entrada se almacenan en datos-tamanos-relativos.txt.

## 5. Tabla de tamaños relativos

| Categoría | Abreviatura | LOC estimadas por elemento |
|---|---|---:|
| Muy pequeño | MP | 2,97 |
| Pequeño | P | 5,46 |
| Mediano | M | 10,02 |
| Grande | G | 18,39 |
| Muy grande | MG | 33,76 |

Las categorías se calcularon mediante la exponencial de la media logarítmica, desplazada entre cero y dos desviaciones estándar.

## 6. Limitaciones

El Programa 1 presenta una diferencia de ocho LOC respecto a su medición histórica original. Se conservará el registro original y se utilizará la nueva medición para construir la tabla bajo el estándar vigente.

Los tamaños utilizados corresponden a promedios por clase y no a mediciones individuales de cada método.

La cantidad de proyectos históricos es reducida y existen diferencias de complejidad entre ambos programas. Por lo tanto, la tabla constituye una referencia inicial para estimar el tamaño y deberá actualizarse conforme se obtengan nuevos datos.

## 7. Aplicación

La tabla se utilizará para clasificar los componentes del diseño conceptual del Programa 3 y estimar su tamaño mediante PROBE.