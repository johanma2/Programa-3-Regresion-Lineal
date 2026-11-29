using System;
using System.Globalization;

public class ConsolaUI
{
    public string PedirRutaArchivo()
    {
        Console.Write("Ingrese la ruta del archivo: ");

        return Console.ReadLine() ?? string.Empty;
    }

    public double PedirValorXk()
    {
        Console.Write("Ingrese el valor de Xk: ");

        string? entrada = Console.ReadLine();

        bool valido = double.TryParse(
            entrada,
            NumberStyles.Float,
            CultureInfo.InvariantCulture,
            out double xk);

        if (!valido || !double.IsFinite(xk))
        {
            throw new FormatException(
                "El valor de predicción Xk es inválido.");
        }

        return xk;
    }

    public void MostrarResultado(ResultadoRegresion resultado)
    {
        CultureInfo cultura = CultureInfo.InvariantCulture;

        Console.WriteLine();
        Console.WriteLine("RESULTADOS DE REGRESIÓN LINEAL");
        Console.WriteLine("------------------------------");

        Console.WriteLine(
            $"Cantidad de pares: {resultado.N}");

        Console.WriteLine(
            $"Beta0: {resultado.Beta0.ToString("F4", cultura)}");

        Console.WriteLine(
            $"Beta1: {resultado.Beta1.ToString("F4", cultura)}");

        if (resultado.R.HasValue && resultado.R2.HasValue)
        {
            Console.WriteLine(
                $"R: {resultado.R.Value.ToString("F4", cultura)}");

            Console.WriteLine(
                $"R2: {resultado.R2.Value.ToString("F4", cultura)}");
        }
        else
        {
            Console.WriteLine("R: No definido");
            Console.WriteLine("R2: No definido");
        }

        Console.WriteLine(
            $"Xk: {resultado.Xk.ToString("G", cultura)}");

        Console.WriteLine(
            $"Yk: {resultado.Yk.ToString("F2", cultura)}");
    }

    public void MostrarError(string mensaje)
    {
        Console.Error.WriteLine($"Error: {mensaje}");
    }
}