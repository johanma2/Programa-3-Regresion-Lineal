# Pseudocódigo — Programa 3: Regresión lineal y correlación

## 1. Objetivo

Definir los algoritmos necesarios para leer, almacenar y validar pares de datos, calcular los parámetros de regresión lineal y correlación, y obtener la predicción de un valor dependiente.

## 2. Convenciones

- Los valores numéricos se representarán mediante double.
- La cantidad de pares se representará mediante int.
- Los datos se almacenarán en una lista enlazada propia.
- El archivo contendrá un par de valores por línea, separados por coma.
- El punto será el separador decimal.
- Los cálculos conservarán su precisión interna.
- Los valores no definidos de correlación se representarán mediante null.

## 3. Algoritmo principal

```text
ALGORITMO ProgramaPrincipal(argumentos)

    CREAR interfaz de consola
    CREAR lector de archivos
    CREAR calculadora de regresión

    INTENTAR

        SI existen argumentos ENTONCES
            ruta ← primer argumento
        SINO
            ruta ← PedirRutaArchivo()
        FIN SI

        datos ← Leer(ruta)

        SI datos.Cantidad < 2 ENTONCES
            GENERAR error de cantidad insuficiente
        FIN SI

        xk ← PedirValorXk()

        resultado ← Calcular(datos, xk)

        MostrarResultado(resultado)

        RETORNAR 0

    CAPTURAR errores previstos

        MostrarError(mensaje del error)

        RETORNAR 1

    FIN INTENTAR

    ALGORITMO PedirRutaArchivo()

    MOSTRAR solicitud de ruta

    ruta ← leer entrada de consola

    RETORNAR ruta o cadena vacía si es null

    ALGORITMO PedirValorXk()

    MOSTRAR solicitud del valor Xk

    entrada ← leer entrada de consola

    INTENTAR convertir entrada a double
    UTILIZAR cultura invariable
    NO permitir separadores de miles

    SI la conversión falla ENTONCES
        GENERAR error de valor inválido
    FIN SI

    SI el valor no es finito ENTONCES
        GENERAR error de valor inválido
    FIN SI

    RETORNAR valor

    ALGORITMO PedirValorXk()

    MOSTRAR solicitud del valor Xk

    entrada ← leer entrada de consola

    INTENTAR convertir entrada a double
    UTILIZAR cultura invariable
    NO permitir separadores de miles

    SI la conversión falla ENTONCES
        GENERAR error de valor inválido
    FIN SI

    SI el valor no es finito ENTONCES
        GENERAR error de valor inválido
    FIN SI

    RETORNAR valor

    ALGORITMO MostrarError(mensaje)

    MOSTRAR mensaje en la salida de errores


FIN ALGORITMO
```

## 4. Lectura del archivo

```text
ALGORITMO Leer(ruta)

    SI ruta es nula, vacía o contiene solo espacios ENTONCES
        GENERAR error de ruta inválida
    FIN SI

    SI el archivo no existe ENTONCES
        GENERAR error de archivo inexistente
    FIN SI

    lista ← nueva ListaEnlazada
    numeroLinea ← 0

    PARA CADA linea DEL archivo HACER

        numeroLinea ← numeroLinea + 1

        SI linea no está vacía ni contiene solo espacios ENTONCES

            par ← ParsearPar(linea, numeroLinea)

            lista.Agregar(par)

        FIN SI

    FIN PARA

    RETORNAR lista

FIN ALGORITMO
```

## 5. Conversión de pares

```text
ALGORITMO ParsearPar(linea, numeroLinea)

    partes ← separar linea mediante coma

    SI cantidad de partes es diferente de 2 ENTONCES
        GENERAR error de formato indicando numeroLinea
    FIN SI

    x ← intentar convertir primera parte a double
    y ← intentar convertir segunda parte a double

    UTILIZAR cultura invariable
    NO permitir separadores de miles

    SI alguna conversión falla ENTONCES
        GENERAR error numérico indicando numeroLinea
    FIN SI

    SI x o y no son finitos ENTONCES
        GENERAR error indicando numeroLinea
    FIN SI

    RETORNAR nuevo ParDatos(x, y)

FIN ALGORITMO
```

## 6. Inserción en la lista enlazada

```text
ALGORITMO Agregar(valor)

    nuevo ← nuevo Nodo(valor)

    SI Cabeza es null ENTONCES

        Cabeza ← nuevo
        Cola ← nuevo

    SINO

        Cola.Siguiente ← nuevo
        Cola ← nuevo

    FIN SI

    Cantidad ← Cantidad + 1

FIN ALGORITMO
```

Este algoritmo conserva la lógica del Programa 1 y adapta el tipo de dato almacenado.

## 7. Validación de los datos estadísticos

```text
ALGORITMO ValidarDatos(datos, xk)

    SI datos es null ENTONCES
        GENERAR error de datos inexistentes
    FIN SI

    SI datos.Cantidad < 2 ENTONCES
        GENERAR error de cantidad insuficiente
    FIN SI

    SI xk no es finito ENTONCES
        GENERAR error de valor de predicción inválido
    FIN SI

FIN ALGORITMO
```

## 8. Cálculo de medias

```text
ALGORITMO CalcularMedias(datos)

    sumaX ← 0
    sumaY ← 0

    actual ← datos.Cabeza

    MIENTRAS actual sea diferente de null HACER

        sumaX ← sumaX + actual.Valor.X
        sumaY ← sumaY + actual.Valor.Y

        actual ← actual.Siguiente

    FIN MIENTRAS

    mediaX ← sumaX / datos.Cantidad
    mediaY ← sumaY / datos.Cantidad

    SI mediaX o mediaY no son finitas ENTONCES
        GENERAR error de cálculo numérico
    FIN SI

    DEVOLVER mediaX y mediaY

FIN ALGORITMO
```

## 9. Cálculo de sumatorias centradas

```text
ALGORITMO CalcularSumatorias(datos, mediaX, mediaY)

    sxx ← 0
    syy ← 0
    sxy ← 0

    actual ← datos.Cabeza

    MIENTRAS actual sea diferente de null HACER

        diferenciaX ← actual.Valor.X - mediaX
        diferenciaY ← actual.Valor.Y - mediaY

        sxx ← sxx + diferenciaX * diferenciaX
        syy ← syy + diferenciaY * diferenciaY
        sxy ← sxy + diferenciaX * diferenciaY

        actual ← actual.Siguiente

    FIN MIENTRAS

    SI sxx, syy o sxy no son finitos ENTONCES
        GENERAR error de cálculo numérico
    FIN SI

    DEVOLVER sxx, syy y sxy

FIN ALGORITMO
```

## 10. Cálculo de regresión, correlación y predicción

```text
ALGORITMO Calcular(datos, xk)

    ValidarDatos(datos, xk)

    n ← datos.Cantidad

    mediaX, mediaY ← CalcularMedias(datos)

    sxx, syy, sxy ← CalcularSumatorias(
        datos, mediaX, mediaY
    )

    SI sxx <= 0 ENTONCES
        GENERAR error de regresión no definida
    FIN SI

    beta1 ← sxy / sxx

    beta0 ← mediaY - beta1 * mediaX

    SI syy = 0 ENTONCES

        r ← null
        r2 ← null

    SINO

        denominador ← raiz(sxx) * raiz(syy)

        SI denominador no es finito o es cero ENTONCES
            GENERAR error de cálculo numérico
        FIN SI

        r ← sxy / denominador

        SI r no es finito ENTONCES
            GENERAR error de cálculo numérico
        FIN SI

        tolerancia ← 0.000000000001

    SI r < -1 - tolerancia O r > 1 + tolerancia ENTONCES
    GENERAR error de cálculo numérico
    FIN SI

    r ← limitar r al intervalo [-1, 1]

        r2 ← r * r

    FIN SI

    yk ← beta0 + beta1 * xk

    SI beta0, beta1 o yk no son finitos ENTONCES
        GENERAR error de cálculo numérico
    FIN SI

    RETORNAR nuevo ResultadoRegresion(
        n, beta0, beta1, r, r2, xk, yk
    )

FIN ALGORITMO
```

La limitación de R al intervalo [-1, 1] busca corregir pequeñas desviaciones producidas por la aritmética de punto flotante. No deberá utilizarse para ocultar errores significativos del algoritmo.

## 11. Presentación de resultados

```text
ALGORITMO MostrarResultado(resultado)

    MOSTRAR cantidad de pares

    MOSTRAR Beta0 con cuatro decimales

    MOSTRAR Beta1 con cuatro decimales

    SI resultado.R es null ENTONCES

        MOSTRAR correlación no definida

        MOSTRAR coeficiente de determinación no definido

    SINO

        MOSTRAR R con cuatro decimales

        MOSTRAR R2 con cuatro decimales

    FIN SI

    MOSTRAR Xk

    MOSTRAR Yk con dos decimales

FIN ALGORITMO
```

## 12. Complejidad

La lectura del archivo y los recorridos de la lista enlazada tienen complejidad temporal O(n).

El cálculo de los parámetros estadísticos, después de obtener las sumatorias, tiene complejidad temporal O(1).

La complejidad temporal total del programa es O(n), y la complejidad espacial es O(n) debido al almacenamiento de los pares.

## 13. Manejo de errores

| Condición | Comportamiento esperado |
|---|---|
| Ruta vacía | Informar ruta inválida. |
| Archivo inexistente | Informar que el archivo no existe. |
| Archivo inaccesible | Informar error de lectura o acceso. |
| Archivo vacío | Informar cantidad insuficiente de pares. |
| Un único par | Informar cantidad insuficiente de pares. |
| Línea con formato incorrecto | Informar número de línea. |
| Valor no numérico | Informar número de línea. |
| NaN o Infinity | Rechazar el dato. |
| Xk inválido | Informar error de predicción. |
| Todos los valores de X iguales | Informar regresión no definida. |
| Todos los valores de Y iguales | Calcular regresión y predicción; informar correlación no definida. |
| Desbordamiento numérico | Informar error de cálculo. |

Los errores que impidan completar los cálculos finalizarán la ejecución con código 1. Los resultados válidos finalizarán con código 0.