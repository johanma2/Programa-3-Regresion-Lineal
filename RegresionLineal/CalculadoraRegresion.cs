using System;

public class CalculadoraRegresion
{
    public ResultadoRegresion Calcular(
        ListaEnlazada datos,
        double xk)
    {
        ValidarDatos(datos, xk);

        int n = datos.Cantidad;

        CalcularMedias(
            datos,
            out double mediaX,
            out double mediaY);

        CalcularSumatorias(
            datos,
            mediaX,
            mediaY,
            out double sxx,
            out double syy,
            out double sxy);

        if (sxx <= 0)
        {
            throw new InvalidOperationException(
                "No se puede calcular la regresión porque " +
                "la variación de X es cero.");
        }

        double beta1 = sxy / sxx;
        double beta0 = mediaY - beta1 * mediaX;

        double? r = null;
        double? r2 = null;

        if (syy > 0)
        {
            double denominador =
                Math.Sqrt(sxx) * Math.Sqrt(syy);

            if (!double.IsFinite(denominador) ||
                denominador <= 0)
            {
                throw new ArithmeticException(
                    "Error numérico en el cálculo de correlación.");
            }

            double correlacion = sxy / denominador;

            if (!double.IsFinite(correlacion))
            {
                throw new ArithmeticException(
                    "El coeficiente de correlación no es finito.");
            }

            const double tolerancia = 1e-12;

            if (correlacion < -1 - tolerancia ||
                correlacion > 1 + tolerancia)
            {
                throw new ArithmeticException(
                    "El coeficiente de correlación está " +
                    "fuera del intervalo permitido.");
            }

            correlacion = Math.Clamp(correlacion, -1.0, 1.0);

            r = correlacion;
            r2 = correlacion * correlacion;
        }

        double yk = beta0 + beta1 * xk;

        if (!double.IsFinite(beta0) ||
            !double.IsFinite(beta1) ||
            !double.IsFinite(yk))
        {
            throw new ArithmeticException(
                "Los resultados de la regresión no son finitos.");
        }

        return new ResultadoRegresion(
            n,
            beta0,
            beta1,
            r,
            r2,
            xk,
            yk);
    }

    private void ValidarDatos(
        ListaEnlazada datos,
        double xk)
    {
        if (datos == null)
        {
            throw new ArgumentNullException(nameof(datos));
        }

        if (datos.Cantidad < 2)
        {
            throw new InvalidOperationException(
                "Se requieren al menos dos pares de datos.");
        }

        if (!double.IsFinite(xk))
        {
            throw new ArgumentException(
                "El valor de predicción Xk debe ser finito.");
        }
    }

    private void CalcularMedias(
        ListaEnlazada datos,
        out double mediaX,
        out double mediaY)
    {
        double sumaX = 0;
        double sumaY = 0;

        Nodo? actual = datos.Cabeza;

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

        mediaX = sumaX / datos.Cantidad;
        mediaY = sumaY / datos.Cantidad;

        if (!double.IsFinite(mediaX) ||
            !double.IsFinite(mediaY))
        {
            throw new ArithmeticException(
                "Error numérico en el cálculo de las medias.");
        }
    }

    private void CalcularSumatorias(
        ListaEnlazada datos,
        double mediaX,
        double mediaY,
        out double sxx,
        out double syy,
        out double sxy)
    {
        sxx = 0;
        syy = 0;
        sxy = 0;

        Nodo? actual = datos.Cabeza;

        double primerX = datos.Cabeza!.Valor.X;
        double primerY = datos.Cabeza!.Valor.Y;

        bool xConstante = true;
        bool yConstante = true;

        while (actual != null)
        {
            double x = actual.Valor.X;
            double y = actual.Valor.Y;

            if (x != primerX)
            {
                xConstante = false;
            }

            if (y != primerY)
            {
                yConstante = false;
            }

            double diferenciaX = x - mediaX;
            double diferenciaY = y - mediaY;

            sxx += diferenciaX * diferenciaX;
            syy += diferenciaY * diferenciaY;
            sxy += diferenciaX * diferenciaY;

            actual = actual.Siguiente;
        }

        if (!double.IsFinite(sxx) ||
            !double.IsFinite(syy) ||
            !double.IsFinite(sxy))
        {
            throw new ArithmeticException(
                "Error numérico en el cálculo de las sumatorias.");
        }

        if (xConstante)
        {
            sxx = 0;
            sxy = 0;
        }

        if (yConstante)
        {
            syy = 0;
            sxy = 0;
        }

        if (!yConstante && syy == 0)
        {
            throw new ArithmeticException(
                "La variación de Y es demasiado pequeña " +
                "para representarse numéricamente.");
        }

        if (!xConstante && sxx == 0)
        {
            throw new ArithmeticException(
                "La variación de X es demasiado pequeña " +
                "para representarse numéricamente.");
        }
    }
}