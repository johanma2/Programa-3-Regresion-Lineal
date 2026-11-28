# Trazas de escritorio — Programa 3: Regresión lineal y correlación

## 1. Objetivo

Verificar el comportamiento del algoritmo diseñado mediante la simulación manual de los cálculos estadísticos, las validaciones y el manejo de errores antes de iniciar la implementación.

## 2. Caso 1 — Correlación positiva perfecta

### Datos de entrada

```text
1,3
2,5
3,7
4,9
```

Valor de predicción: Xk = 5.

### Primer recorrido: cálculo de medias

| Iteración | X | Y | Suma X | Suma Y |
|---|---:|---:|---:|---:|
| Inicial | — | — | 0 | 0 |
| 1 | 1 | 3 | 1 | 3 |
| 2 | 2 | 5 | 3 | 8 |
| 3 | 3 | 7 | 6 | 15 |
| 4 | 4 | 9 | 10 | 24 |

- N = 4.
- Media X = 10 / 4 = 2,5.
- Media Y = 24 / 4 = 6.

### Segundo recorrido: sumatorias centradas

| Iteración | X − media X | Y − media Y | Sxx acumulado | Syy acumulado | Sxy acumulado |
|---|---:|---:|---:|---:|---:|
| Inicial | — | — | 0 | 0 | 0 |
| 1 | −1,5 | −3 | 2,25 | 9 | 4,5 |
| 2 | −0,5 | −1 | 2,50 | 10 | 5 |
| 3 | 0,5 | 1 | 2,75 | 11 | 5,5 |
| 4 | 1,5 | 3 | 5 | 20 | 10 |

### Cálculos finales

- Beta1 = 10 / 5 = 2.
- Beta0 = 6 − 2 × 2,5 = 1.
- R = 10 / √(5 × 20) = 1.
- R2 = 1² = 1.
- Yk = 1 + 2 × 5 = 11.

### Salida esperada

```text
Cantidad de pares: 4
Beta0: 1.0000
Beta1: 2.0000
R: 1.0000
R2: 1.0000
Xk: 5
Yk: 11.00
```

Código de salida esperado: 0.

## 3. Caso 2 — Correlación negativa perfecta

### Datos de entrada

```text
1,8
2,6
3,4
```

Valor de predicción: Xk = 4.

### Primer recorrido

| Iteración | X | Y | Suma X | Suma Y |
|---|---:|---:|---:|---:|
| 1 | 1 | 8 | 1 | 8 |
| 2 | 2 | 6 | 3 | 14 |
| 3 | 3 | 4 | 6 | 18 |

- N = 3.
- Media X = 2.
- Media Y = 6.

### Segundo recorrido

| Iteración | X − media X | Y − media Y | Sxx acumulado | Syy acumulado | Sxy acumulado |
|---|---:|---:|---:|---:|---:|
| 1 | −1 | 2 | 1 | 4 | −2 |
| 2 | 0 | 0 | 1 | 4 | −2 |
| 3 | 1 | −2 | 2 | 8 | −4 |

### Cálculos finales

- Beta1 = −4 / 2 = −2.
- Beta0 = 6 − (−2 × 2) = 10.
- R = −4 / √(2 × 8) = −1.
- R2 = (−1)² = 1.
- Yk = 10 − 2 × 4 = 2.

### Salida esperada

```text
Cantidad de pares: 3
Beta0: 10.0000
Beta1: -2.0000
R: -1.0000
R2: 1.0000
Xk: 4
Yk: 2.00
```

Código de salida esperado: 0.

## 4. Caso 3 — Correlación imperfecta

### Datos de entrada

```text
1,2
2,4
3,3
```

Valor de predicción: Xk = 4.

### Primer recorrido

| Iteración | X | Y | Suma X | Suma Y |
|---|---:|---:|---:|---:|
| 1 | 1 | 2 | 1 | 2 |
| 2 | 2 | 4 | 3 | 6 |
| 3 | 3 | 3 | 6 | 9 |

- N = 3.
- Media X = 2.
- Media Y = 3.

### Segundo recorrido

| Iteración | X − media X | Y − media Y | Sxx acumulado | Syy acumulado | Sxy acumulado |
|---|---:|---:|---:|---:|---:|
| 1 | −1 | −1 | 1 | 1 | 1 |
| 2 | 0 | 1 | 1 | 2 | 1 |
| 3 | 1 | 0 | 2 | 2 | 1 |

### Cálculos finales

- Beta1 = 1 / 2 = 0,5.
- Beta0 = 3 − 0,5 × 2 = 2.
- R = 1 / √(2 × 2) = 0,5.
- R2 = 0,5² = 0,25.
- Yk = 2 + 0,5 × 4 = 4.

### Salida esperada

```text
Cantidad de pares: 3
Beta0: 2.0000
Beta1: 0.5000
R: 0.5000
R2: 0.2500
Xk: 4
Yk: 4.00
```

Código de salida esperado: 0.

## 5. Caso 4 — Varianza de X igual a cero

### Datos de entrada

```text
2,3
2,5
2,7
```

Valor de predicción: Xk = 4.

### Primer recorrido

- N = 3.
- Suma X = 6.
- Suma Y = 15.
- Media X = 2.
- Media Y = 5.

### Segundo recorrido

| Iteración | X − media X | Y − media Y | Sxx acumulado | Syy acumulado | Sxy acumulado |
|---|---:|---:|---:|---:|---:|
| 1 | 0 | −2 | 0 | 4 | 0 |
| 2 | 0 | 0 | 0 | 4 | 0 |
| 3 | 0 | 2 | 0 | 8 | 0 |

### Validación

Sxx = 0.

No es posible calcular Beta1 mediante la fórmula Sxy / Sxx, debido a que el denominador es cero.

### Salida esperada

```text
Error: no se puede calcular la regresión porque todos los valores de X son iguales.
```

Código de salida esperado: 1.

## 6. Caso 5 — Varianza de Y igual a cero

### Datos de entrada

```text
1,5
2,5
3,5
```

Valor de predicción: Xk = 4.

### Primer recorrido

- N = 3.
- Suma X = 6.
- Suma Y = 15.
- Media X = 2.
- Media Y = 5.

### Segundo recorrido

| Iteración | X − media X | Y − media Y | Sxx acumulado | Syy acumulado | Sxy acumulado |
|---|---:|---:|---:|---:|---:|
| 1 | −1 | 0 | 1 | 0 | 0 |
| 2 | 0 | 0 | 1 | 0 | 0 |
| 3 | 1 | 0 | 2 | 0 | 0 |

### Cálculos finales

- Beta1 = 0 / 2 = 0.
- Beta0 = 5 − 0 × 2 = 5.
- R = null.
- R2 = null.
- Yk = 5 + 0 × 4 = 5.

La regresión es válida, pero la correlación de Pearson no está definida porque Syy es cero.

### Salida esperada

```text
Cantidad de pares: 3
Beta0: 5.0000
Beta1: 0.0000
R: No definido
R2: No definido
Xk: 4
Yk: 5.00
```

Código de salida esperado: 0.

## 7. Caso 6 — Cantidad insuficiente de pares

### Datos de entrada

```text
1,3
```

### Traza de ejecución

| Paso | Operación | Resultado |
|---|---|---|
| 1 | Leer archivo | Correcto |
| 2 | Convertir línea | Par válido (1,3) |
| 3 | Agregar a la lista | Cantidad = 1 |
| 4 | Validar cantidad mínima | No cumple |
| 5 | Informar error | Finalizar ejecución |

No se solicitará Xk ni se realizarán cálculos estadísticos.

### Salida esperada

```text
Error: se requieren al menos dos pares de datos.
```

Código de salida esperado: 1.

## 8. Caso 7 — Línea con valor inválido

### Datos de entrada

```text
1,3
2,5
abc,7
4,9
```

### Traza de ejecución

| Línea | Valor X | Valor Y | Resultado | Cantidad acumulada |
|---|---|---|---|---:|
| 1 | 1 | 3 | Válido | 1 |
| 2 | 2 | 5 | Válido | 2 |
| 3 | abc | 7 | Inválido | 2 |
| 4 | 4 | 9 | No procesado | — |

Al detectar el valor inválido de la tercera línea, el lector generará un error y finalizará el procesamiento.

No se devolverán resultados estadísticos parciales.

### Salida esperada

```text
Error: valor numérico inválido en la línea 3.
```

Código de salida esperado: 1.

## 9. Resumen de las trazas

| Caso | Condición | Resultado esperado |
|---|---|---|
| 1 | Correlación positiva perfecta | R = 1; Yk = 11 |
| 2 | Correlación negativa perfecta | R = −1; Yk = 2 |
| 3 | Correlación imperfecta | R = 0,5; Yk = 4 |
| 4 | Varianza de X igual a cero | Error controlado |
| 5 | Varianza de Y igual a cero | Regresión válida; correlación no definida |
| 6 | Cantidad insuficiente | Error controlado |
| 7 | Valor no numérico | Error controlado con número de línea |

## 10. Conclusión

Las trazas de escritorio permiten verificar el comportamiento esperado de los algoritmos definidos durante Diseño.

Se contemplaron relaciones lineales positivas y negativas, correlaciones imperfectas, condiciones matemáticas especiales y errores de entrada.

Los resultados obtenidos corresponden a simulaciones manuales y se utilizarán como referencia durante la implementación y las pruebas.

Estas verificaciones no sustituyen los cuatro casos oficiales establecidos para el Programa 3.