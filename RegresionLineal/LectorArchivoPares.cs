using System;
using System.Globalization;
using System.IO;

public class LectorArchivoPares
{
    public ListaEnlazada Leer(string ruta)
    {
        if (string.IsNullOrWhiteSpace(ruta))
        {
            throw new ArgumentException(
                "No se indicó ninguna ruta.");
        }

        ListaEnlazada lista = new ListaEnlazada();
        int numeroLinea = 0;

        foreach (string linea in File.ReadLines(ruta))
        {
            numeroLinea++;

            if (string.IsNullOrWhiteSpace(linea))
            {
                continue;
            }

            ParDatos par = ParsearPar(linea, numeroLinea);
            lista.Agregar(par);
        }

        return lista;
    }

    private ParDatos ParsearPar(string linea, int numeroLinea)
    {
        string[] partes = linea.Split(',');

        if (partes.Length != 2)
        {
            throw new FormatException(
                $"Formato incorrecto en la línea {numeroLinea}. " +
                "Se requieren dos valores separados por coma.");
        }

        bool xValido = double.TryParse(
            partes[0],
            NumberStyles.Float,
            CultureInfo.InvariantCulture,
            out double x);

        bool yValido = double.TryParse(
            partes[1],
            NumberStyles.Float,
            CultureInfo.InvariantCulture,
            out double y);

        if (!xValido || !yValido)
        {
            throw new FormatException(
                $"Valor numérico inválido en la línea {numeroLinea}.");
        }

        if (!double.IsFinite(x) || !double.IsFinite(y))
        {
            throw new FormatException(
                $"Valor no finito en la línea {numeroLinea}.");
        }

        return new ParDatos(x, y);
    }
}