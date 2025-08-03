namespace ConversionesDeDistancia.Class
{
    public class DistanciaKilometros
    {

        //crear atributo 
        public double Distancia { get; set; }
        //iniciar contador
        public DistanciaKilometros(double distancia)
        {
            Distancia = distancia;
        }

        //convertir de kilometros a millas
        public DistanciaMillas ConvertiraMillas()
        {
            double kilos = Distancia * 0.621371;
            return new DistanciaMillas(kilos);

        }
    }
}
