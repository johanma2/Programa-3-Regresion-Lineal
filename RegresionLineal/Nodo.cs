public class Nodo
{
    public ParDatos Valor { get; }
    public Nodo? Siguiente { get; set; }

    public Nodo(ParDatos valor)
    {
        Valor = valor;
        Siguiente = null;
    }
}