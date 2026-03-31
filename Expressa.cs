namespace Abstracao
{
    public class Expressa
    {
        public double Calcular(Entrega e)
        {
            return ((e.Distancia * 10) + (e.Peso / 10)) / 1;
        }
    }
}