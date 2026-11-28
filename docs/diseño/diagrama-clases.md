classDiagram
direction TB

class Program {
    +Main(string[] args) int
}

class ConsolaUI {
    +PedirRutaArchivo() string
    +PedirValorXk() double
    +MostrarResultado(ResultadoRegresion resultado) void
    +MostrarError(string mensaje) void
}

class LectorArchivoPares {
    +Leer(string ruta) ListaEnlazada
    -ParsearPar(string linea, int numeroLinea) ParDatos
}

class ParDatos {
    +double X
    +double Y
    +ParDatos(double x, double y)
}

class Nodo {
    +ParDatos Valor
    +Nodo Siguiente
    +Nodo(ParDatos valor)
}

class ListaEnlazada {
    +Nodo Cabeza
    +Nodo Cola
    +int Cantidad
    +ListaEnlazada()
    +Agregar(ParDatos valor) void
}

class CalculadoraRegresion {
    +Calcular(ListaEnlazada datos, double xk) ResultadoRegresion
    -ValidarDatos(datos, xk) void
    -CalcularMedias(datos, out mediaX, out mediaY) void
    -CalcularSumatorias(datos, mediaX, mediaY, out sxx, out syy, out sxy) void
}

class ResultadoRegresion {
    +int N
    +double Beta0
    +double Beta1
    +double? R
    +double? R2
    +double Xk
    +double Yk
    +ResultadoRegresion(n, beta0, beta1, r, r2, xk, yk)
}

Program ..> ConsolaUI
Program ..> LectorArchivoPares
Program ..> CalculadoraRegresion
LectorArchivoPares ..> ListaEnlazada : crea
LectorArchivoPares ..> ParDatos : crea
ListaEnlazada "1" *-- "0..*" Nodo : contiene
Nodo --> "0..1" Nodo : siguiente
Nodo --> "1" ParDatos : almacena
CalculadoraRegresion ..> ListaEnlazada : procesa
CalculadoraRegresion ..> ResultadoRegresion : crea
ConsolaUI ..> ResultadoRegresion : presenta
