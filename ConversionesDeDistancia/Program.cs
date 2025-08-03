using ConversionesDeDistancia.Class;
using System;

class Program 
{
    static void Main(string[] args) 
    {
        Console.WriteLine("Conversiones de distancias");
        Console.WriteLine("\nConvertir de kilómetros a millas");
        //Crear mi objeto Kilometro
        DistanciaKilometros diskilos = new DistanciaKilometros(1000);
        DistanciaMillas dismillas = diskilos.ConvertiraMillas();
        //Presentar resultados
        Console.WriteLine($"\n {diskilos.Distancia} kilómetros son: {dismillas.Distancia} Millas");

        
        Console.WriteLine("\nConvertir de  millas a kilómetros");
        //Crear mi objeto Milla y un Kilometro para guardar la conversion
        DistanciaMillas dismillas1 = new DistanciaMillas(600);
        DistanciaKilometros diskilos1 = dismillas1.ConvertiraKilometros();
        //Presentar los resultados
        Console.WriteLine($"\n {dismillas1.Distancia} Millas son: {diskilos1.Distancia} kilómetros");
    }
} 