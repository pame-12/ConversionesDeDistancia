namespace ConversionesDeDistancia.Class
{
    public class DistanciaMillas
    {
        //Crear mi atributo
        public double Distancia { get; set; }
        //iniciar contador
        public DistanciaMillas(double distancia)
        {
            Distancia = distancia;
        }

        //metodo para convertir de millas a kilos
        public DistanciaKilometros ConvertiraKilometros()
        {
            double millas = Distancia * 1.60934;
            return new DistanciaKilometros(millas);

        }
    }
}
