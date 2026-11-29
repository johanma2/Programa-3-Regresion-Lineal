# Revisión de código — Programa 3

## 4. Lista de chequeo de revisión

Puedes utilizar esta lista para revisar directamente el código en VS Code y copiar posteriormente los resultados al documento.

**0%**

**0 de 38 criterios**

### ParDatos, Nodo y ListaEnlazada

- [ ] No existen clases duplicadas.
- [ ] Cada clase se encuentra en su archivo correspondiente.
- [ ] Nodo almacena un objeto ParDatos.
- [ ] La lista conserva Cabeza, Cola y Cantidad.
- [ ] La inserción conserva el orden de los datos.
- [ ] Se mantiene la lógica reutilizada del Programa 1.

### LectorArchivoPares

- [ ] Valida rutas vacías y archivos inexistentes.
- [ ] Ignora líneas vacías.
- [ ] Exige exactamente dos valores por línea.
- [ ] Utiliza cultura invariable.
- [ ] Rechaza valores no numéricos, NaN e Infinity.
- [ ] Identifica el número de línea cuando ocurre un error.

### CalculadoraRegresion

- [ ] Valida la cantidad mínima de pares.
- [ ] Valida que Xk sea finito.
- [ ] Calcula correctamente las medias.
- [ ] Calcula correctamente Sxx, Syy y Sxy.
- [ ] Calcula Beta0 y Beta1 correctamente.
- [ ] Calcula R y R2 correctamente.
- [ ] Calcula correctamente la predicción Yk.
- [ ] Controla la varianza nula de X.
- [ ] Controla la varianza nula de Y.
- [ ] Detecta valores constantes directamente.
- [ ] Verifica resultados numéricos no finitos.
- [ ] Aplica la tolerancia del coeficiente R.
- [ ] No redondea los resultados intermedios.

### ResultadoRegresion, ConsolaUI y Program

- [ ] Los atributos del resultado son coherentes con el diseño.
- [ ] R y R2 admiten valores nulos.
- [ ] La ruta puede recibirse por argumento o consola.
- [ ] Se valida el valor de Xk.
- [ ] Se presentan los resultados con el formato establecido.
- [ ] Se manejan las excepciones previstas.
- [ ] Se utilizan códigos de salida 0 y 1.

### Estándares y documentación

- [ ] Se respetan las convenciones de nombres.
- [ ] Se mantiene una indentación de cuatro espacios.
- [ ] Se conserva una clase por archivo.
- [ ] No existe código innecesario o duplicado injustificadamente.
- [ ] El código corresponde al pseudocódigo actualizado.
- [ ] Se registraron los defectos reales y sus reparaciones.

## 5. Hallazgos de mi revisión preliminar

He revisado nuevamente el código que me compartiste y encuentro los siguientes aspectos.

| ID | Hallazgo | Clasificación |
|---|---|---|
| RC-01 | Duplicación de ParDatos y ausencia de Nodo. | Corregido según tu confirmación en Código. |
| RC-02 | `File.Exists()` puede devolver falso cuando no se puede acceder al archivo, generando un mensaje impreciso. | Por corregir |
| RC-03 | La calculadora puede recibir pares no finitos si se utiliza directamente sin pasar por el lector. | Mejora de robustez |
| RC-04 | Una variación de X extremadamente pequeña puede producir Sxx igual a cero aunque los valores sean diferentes. | Por corregir |
| RC-05 | La detección de valores constantes debe estar documentada en el pseudocódigo. | Por verificar |

### Corrección RC-02 — LectorArchivoPares.cs

Elimina este bloque:

```csharp
if (!File.Exists(ruta))
{
    throw new FileNotFoundException(
        $"El archivo no existe: {ruta}");
}
```

`File.ReadLines(ruta)` ya genera las excepciones correspondientes cuando el archivo no existe o no puede abrirse.

Program.cs captura `IOException` y `UnauthorizedAccessException`, por lo que se mantiene el manejo de estos errores.

La desventaja es que el mensaje dependerá de la excepción del sistema, pero será más preciso respecto a la causa del problema.

### Mejora RC-03 — CalculadoraRegresion.cs

Dentro de `CalcularMedias()`, sustituye el ciclo `while` por:

```csharp
while (actual != null)
{
    if (!double.IsFinite(actual.Valor.X) ||
        !double.IsFinite(actual.Valor.Y))
    {
        throw new ArgumentException(
            "Los pares deben contener valores finitos.");
    }

    sumaX += actual.Valor.X;
    sumaY += actual.Valor.Y;

    actual = actual.Siguiente;
}
```

Esto protege la calculadora cuando se utiliza independientemente del lector. No cambia su firma ni añade otro recorrido de la lista.

### Corrección RC-04 — CalculadoraRegresion.cs

Dentro de `CalcularSumatorias()`, después del bloque que comprueba `yConstante`, agrega:

```csharp
if (!xConstante && sxx == 0)
{
    throw new ArithmeticException(
        "La variación de X es demasiado pequeña " +
        "para representarse numéricamente.");
}
```

Así diferenciamos dos condiciones:

- Todos los valores de X son iguales.
- Los valores de X son diferentes, pero su variación no puede representarse correctamente mediante `double`.

No es necesario reescribir las demás clases.
