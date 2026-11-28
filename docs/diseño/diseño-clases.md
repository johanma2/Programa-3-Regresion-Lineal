# Diseño de clases — Programa 3: Regresión lineal y correlación

## 1. Objetivo

Definir la estructura interna de las clases, sus responsabilidades, propiedades, métodos y relaciones antes de iniciar la implementación del Programa 3.

## 2. Especificación de clases

### 2.1. ParDatos

**Responsabilidad:** representar un par de valores numéricos correspondientes a las variables independiente y dependiente.

| Propiedad | Tipo | Acceso |
|---|---|---|
| X | double | Público, solo lectura |
| Y | double | Público, solo lectura |

**Constructor:**

`public ParDatos(double x, double y)`

**Comportamiento:**

- Almacenar los valores X e Y.
- Mantener los valores sin modificaciones posteriores a su creación.

### 2.2. Nodo

**Responsabilidad:** representar un elemento de la lista enlazada.

| Propiedad | Tipo | Acceso |
|---|---|---|
| Valor | ParDatos | Público, solo lectura |
| Siguiente | Nodo? | Público, lectura y escritura |

**Constructor:**

`public Nodo(ParDatos valor)`

**Comportamiento:**

- Almacenar un objeto ParDatos.
- Inicializar la referencia Siguiente en null.

Esta clase se reutiliza del Programa 1, modificando el tipo de dato almacenado.

### 2.3. ListaEnlazada

**Responsabilidad:** almacenar los pares de datos mediante una estructura enlazada propia.

| Propiedad | Tipo | Acceso |
|---|---|---|
| Cabeza | Nodo? | Público, escritura privada |
| Cola | Nodo? | Público, escritura privada |
| Cantidad | int | Público, escritura privada |

**Métodos:**

| Firma | Responsabilidad |
|---|---|
| public ListaEnlazada() | Inicializar la lista vacía. |
| public void Agregar(ParDatos valor) | Insertar un nuevo nodo al final de la lista. |

**Condiciones:**

- Una lista vacía tendrá Cabeza y Cola iguales a null.
- Cantidad se inicializará en cero.
- Cada inserción incrementará Cantidad.
- La inserción tendrá complejidad temporal O(1).

Se reutiliza la estructura del Programa 1, adaptando el parámetro del método Agregar.

### 2.4. LectorArchivoPares

**Responsabilidad:** leer un archivo de texto, validar su contenido y almacenar los pares en una lista enlazada.

| Firma | Responsabilidad |
|---|---|
| public ListaEnlazada Leer(string ruta) | Leer el archivo y construir la lista. |
| private ParDatos ParsearPar(string linea, int numeroLinea) | Validar y convertir una línea en un par de datos. |

**Reglas:**

- Validar que la ruta no esté vacía.
- Verificar la existencia del archivo.
- Ignorar líneas vacías o compuestas únicamente por espacios.
- Exigir exactamente dos valores separados por una coma.
- Utilizar CultureInfo.InvariantCulture para la conversión.
- Rechazar valores no numéricos, NaN e Infinity.
- Informar el número de línea cuando exista un dato inválido.
- No devolver resultados parciales cuando el archivo contenga errores.

### 2.5. CalculadoraRegresion

**Responsabilidad:** calcular los parámetros de regresión lineal, correlación, determinación y predicción.

| Firma | Responsabilidad |
|---|---|
| public ResultadoRegresion Calcular(ListaEnlazada datos, double xk) | Coordinar los cálculos y devolver el resultado. |
| private void ValidarDatos(ListaEnlazada datos, double xk) | Validar la cantidad de pares y el valor de predicción. |
| private void CalcularMedias(ListaEnlazada datos, out double mediaX, out double mediaY) | Calcular las medias aritméticas. |
| private void CalcularSumatorias(ListaEnlazada datos, double mediaX, double mediaY, out double sxx, out double syy, out double sxy) | Calcular las sumatorias centradas. |

**Sumatorias utilizadas:**

- Sxx = Σ(xi − mediaX)².
- Syy = Σ(yi − mediaY)².
- Sxy = Σ(xi − mediaX)(yi − mediaY).

**Cálculos:**

- Beta1 = Sxy / Sxx.
- Beta0 = mediaY − Beta1 × mediaX.
- R = Sxy / (√Sxx × √Syy).
- R2 = R × R.
- Yk = Beta0 + Beta1 × Xk.

**Validaciones:**

- Deben existir al menos dos pares de datos.
- Xk debe ser un número finito.
- Si Sxx es cero, la regresión no está definida.
- Si Syy es cero y Sxx es mayor que cero, la regresión se calculará, pero R y R2 se representarán mediante null.
- Los resultados numéricos calculados deberán ser finitos.
- No se redondearán los resultados intermedios.

Las sumatorias centradas son algebraicamente equivalentes a las fórmulas tradicionales de regresión lineal y correlación.

### 2.6. ResultadoRegresion

**Responsabilidad:** almacenar los resultados obtenidos por la calculadora.

| Propiedad | Tipo | Acceso |
|---|---|---|
| N | int | Público, solo lectura |
| Beta0 | double | Público, solo lectura |
| Beta1 | double | Público, solo lectura |
| R | double? | Público, solo lectura |
| R2 | double? | Público, solo lectura |
| Xk | double | Público, solo lectura |
| Yk | double | Público, solo lectura |

**Constructor:**

`public ResultadoRegresion(int n, double beta0, double beta1, double? r, double? r2, double xk, double yk)`

La clase almacenará los resultados sin realizar cálculos estadísticos adicionales.

### 2.7. ConsolaUI

**Responsabilidad:** gestionar la interacción con el usuario mediante la consola.

| Firma | Responsabilidad |
|---|---|
| public string PedirRutaArchivo() | Solicitar la ruta del archivo. |
| public double PedirValorXk() | Solicitar y validar el valor independiente de predicción. |
| public void MostrarResultado(ResultadoRegresion resultado) | Presentar los resultados estadísticos. |
| public void MostrarError(string mensaje) | Informar errores al usuario. |

**Formato de presentación:**

- N: número entero.
- Beta0: cuatro decimales.
- Beta1: cuatro decimales.
- R: cuatro decimales o mensaje de valor no definido.
- R2: cuatro decimales o mensaje de valor no definido.
- Xk: representación numérica sin redondeo fijo.
- Yk: dos decimales.

Se utilizará un formato numérico independiente de la configuración regional.

### 2.8. Program

**Responsabilidad:** coordinar la ejecución general del programa.

**Método:**

`public static int Main(string[] args)`

**Comportamiento:**

1. Obtener la ruta del archivo mediante argumentos o solicitarla por consola.
2. Leer los pares mediante LectorArchivoPares.
3. Solicitar el valor Xk.
4. Ejecutar los cálculos mediante CalculadoraRegresion.
5. Presentar los resultados mediante ConsolaUI.
6. Capturar los errores previstos e informar al usuario.
7. Retornar 0 si la ejecución es exitosa o 1 si ocurre un error.

## 3. Relaciones entre clases

| Clase de origen | Clase relacionada | Relación |
|---|---|---|
| Program | ConsolaUI | Dependencia |
| Program | LectorArchivoPares | Dependencia |
| Program | CalculadoraRegresion | Dependencia |
| LectorArchivoPares | ListaEnlazada | Dependencia de creación |
| LectorArchivoPares | ParDatos | Dependencia de creación |
| ListaEnlazada | Nodo | Composición |
| Nodo | Nodo | Asociación reflexiva |
| Nodo | ParDatos | Asociación |
| CalculadoraRegresion | ListaEnlazada | Dependencia |
| CalculadoraRegresion | ResultadoRegresion | Dependencia de creación |
| ConsolaUI | ResultadoRegresion | Dependencia |

## 4. Complejidad

| Operación | Complejidad temporal |
|---|---|
| Agregar un nodo | O(1) |
| Leer y almacenar n pares | O(n) |
| Calcular medias | O(n) |
| Calcular sumatorias | O(n) |
| Calcular parámetros y predicción | O(1), después de obtener las sumatorias |
| Ejecución completa | O(n) |

La complejidad espacial será O(n), debido al almacenamiento de los pares mediante la lista enlazada.

## 5. Control de cambios respecto a Planificación

El diseño detallado identifica cuatro métodos en ConsolaUI, mientras que la estimación PROBE contemplaba tres.

Esta diferencia se conservará como evidencia de la evolución del diseño y no modificará retroactivamente la estimación inicial.

## 6. Restricciones de implementación

- Aplicar los estándares de codificación y conteo de LOC establecidos.
- Mantener una clase por archivo.
- No utilizar colecciones predefinidas para sustituir la lista enlazada.
- No utilizar bibliotecas externas para los cálculos estadísticos.
- No modificar el código fuente original de los programas anteriores.
- Registrar los defectos identificados durante el proceso PSP.