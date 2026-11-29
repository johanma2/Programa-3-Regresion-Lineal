using System;
using System.IO;

public class Program
{
    public static int Main(string[] args)
    {
        ConsolaUI consola = new ConsolaUI();

        LectorArchivoPares lector =
            new LectorArchivoPares();

        CalculadoraRegresion calculadora =
            new CalculadoraRegresion();

        try
        {
            string ruta;

            if (args.Length > 0)
            {
                ruta = args[0];
            }
            else
            {
                ruta = consola.PedirRutaArchivo();
            }

            ListaEnlazada datos = lector.Leer(ruta);

            if (datos.Cantidad < 2)
            {
                throw new InvalidOperationException(
                    "Se requieren al menos dos pares de datos.");
            }

            double xk = consola.PedirValorXk();

            ResultadoRegresion resultado =
                calculadora.Calcular(datos, xk);

            consola.MostrarResultado(resultado);

            return 0;
        }
        catch (ArgumentException ex)
        {
            consola.MostrarError(ex.Message);
            return 1;
        }
        catch (FormatException ex)
        {
            consola.MostrarError(ex.Message);
            return 1;
        }
        catch (UnauthorizedAccessException ex)
        {
            consola.MostrarError(ex.Message);
            return 1;
        }
        catch (IOException ex)
        {
            consola.MostrarError(ex.Message);
            return 1;
        }
        catch (InvalidOperationException ex)
        {
            consola.MostrarError(ex.Message);
            return 1;
        }
        catch (ArithmeticException ex)
        {
            consola.MostrarError(ex.Message);
            return 1;
        }
    }
}