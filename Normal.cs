namespace Abstracao
{
    public class Normal
    {
        public double Calcular(Entrega e)
        {
            return ((e.Distancia * 10) + (e.Peso / 10)) / 2;
        }
    }
}