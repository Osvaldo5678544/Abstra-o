using System;

namespace Abstracao
{
    public class Entrega
    {
        public string Codigo;
        public string Remetente;
        public double Peso;
        public double Distancia;
        public DateTime DataEnvio;

        public void GerarCodigo()
        {
            string iniciais = Remetente.Substring(0, 2).ToUpper();
            string data = DataEnvio.ToString("yyyyMMddHHmmss");

            int pesoAjustado = (int)(Peso / 10);

            Codigo = $"{iniciais}{data}{pesoAjustado}";
        }
    }
}