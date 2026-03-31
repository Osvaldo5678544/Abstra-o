namespace Abstracao
{
    public class ECO
    {
        public double Calcular(Entrega e)
        {
            return ((e.Distancia * 10) + (e.Peso / 10)) / 3;
        }
    }
}