
namespace GIK299_L2_Labbgrupp14
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // Create an object of TemperatureAnalyzer.
            TemperatureAnalyzer analyzer = new TemperatureAnalyzer();

            // Generate temperature data.
            analyzer.GenerateTemperatures();

            // Display all temperatures.
            analyzer.DisplayTemperatures();

            // Calculate and display the average.
            double average = analyzer.CalculateAverage();
            Console.WriteLine($"Average temperature: {average:F2}°C");

            // Display the highest temperature and all matching days.
            analyzer.DisplayHighestTemperatures();

            // US4: Display the lowest temperature and all matching days.
            analyzer.DisplayLowestTemperatures();

            // === TEMPERATURANALYS (US7 & US5) ===
            Console.WriteLine("\n=== TEMPERATURANALYS (US7 & US5) ===");

            // 1. Skapar testdata för maj månad
            double[] majTemperaturer = new double[]
            {
                12.5, 14.0, 15.2, 11.8, 16.5, 18.0, 19.2, 21.0, 22.5, 20.1,
                17.8, 15.0, 14.2, 16.0, 18.5, 20.0, 23.1, 25.0, 22.0, 19.5,
                17.0, 16.2, 18.0, 21.5, 24.0, 22.8, 20.5, 18.9, 17.5, 16.0, 19.0
            };

            // 2. Skapar ett objekt av klassen TemperaturAnalyser
            TemperaturAnalyser analyser = new TemperaturAnalyser(majTemperaturer);

            // 3. Anropar US7 (Filtrera temperaturer över 20 grader)
            analyser.FiltreraTemperaturerOver(20.0);

            Console.WriteLine();

            // 4. Anropar US5 (Beräkna och visa medianen)
            analyser.BeraknaOchVisaMedian();

            // Keep the console window open.
            Console.ReadKey();
        }
    }
}
