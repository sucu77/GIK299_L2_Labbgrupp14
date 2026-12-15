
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

            // Keep the console window open.
            Console.ReadKey();
        }
    }
}
