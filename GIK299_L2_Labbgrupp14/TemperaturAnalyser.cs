namespace GIK299_L2_Labbgrupp14
{
    public class TemperaturAnalyser
    {
        // Vektor som sparar alla 31 temperaturer
        private double[] temperaturer;

        // Konstruktor
        public TemperaturAnalyser(double[] temperaturer)
        {
            this.temperaturer = temperaturer;
        } 
        
        // US7: Metod som visar alla dagar med temperatur över ett angivet tröskelvärde
        public void FiltreraTemperaturerOver(double troskel)
        {
            Console.WriteLine($"Dagar med temperatur över {troskel}°C:");

            bool hittad = false;

            for (int i = 0; i < temperaturer.Length; i++)
            {
                if (temperaturer[i] > troskel)
                {
                    Console.WriteLine($"Maj {i + 1}: {temperaturer[i]} °C");
                    hittad = true;
                }
            }

            if (hittad == false)
            {
                Console.WriteLine($"Inga dagar var varmare än {troskel}°C.");
            }
        }

        // US5: Metod som beräknar och visar median-temperaturen för maj
        public void BeraknaOchVisaMedian()
        {
            double[] kopia = new double[temperaturer.Length];
            Array.Copy(temperaturer, kopia, temperaturer.Length);

            Array.Sort(kopia);

            int mittenIndex = kopia.Length / 2;
            double median = kopia[mittenIndex];

            Console.WriteLine($"Mediantemperaturen för maj är: {median} °C");
        }
    }
}