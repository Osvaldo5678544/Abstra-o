namespace Abstracao
{
    public class Prioritaria
    {
        public double Calcular(Entrega e)
        {
            return ((e.Distancia * 10) + (e.Peso / 10)) / 0.5;
        }
    }
}