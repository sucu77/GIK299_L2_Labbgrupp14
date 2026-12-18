using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace GIK299_L2_Labbgrupp14
{
    internal class TemperatureAnalyzer
    {
        //Stores one temperature for each day in May. 
        //Index 0 represents May 1, and index 30 thatr represents till May 31. 
        private int[] temperatures = new int[31];
        //int[] array of intergers. temperature = array name
        //new int[31]: creates space for all 31 temperature
        //private means that other classes can't change the array directly.

        //Generates random temoperature for each day in May. 
        // Fills the array with test temperatures for May.
        // Predictable values make it easier to check our calculations.
        public void GenerateTemperatures()
        {
            // Loop through all 31 positions in the array.
            for (int i = 0; i < temperatures.Length; i++)
            {
                // Store temperatures from 10°C to 40°C.
                temperatures[i] = 10 + i;
            }
            temperatures[1] = 10;  // May 2: repeat the lowest temperature.
            temperatures[29] = 40; // May 30: repeat the highest temperature.
        }

        //Displays the temperature for each day in May month.
        public void DisplayTemperatures()
        {
            // Loop through all elements in the temperature array.
            for (int i = 0; i < temperatures.Length; i++)
            {
                // Add 1 because array indexes start at 0.
                int day = i + 1;

                // Display the day and its temperature.
                Console.WriteLine($"May {day}: {temperatures[i]}°C");
            }
        }

        // Calculate and return the average temperature for May month.
        public double CalculateAverage()
        {
            // Stores the total of all temperatures.
            int sum = 0;

            // Loop through all temperatures in the array.
            for (int i = 0; i < temperatures.Length; i++)
            {
                // Add the current temperature to the total.
                sum += temperatures[i];
            }

            // Divide the total by the number of days.
            // Convert to double to get a decimal result.
            double average = (double)sum / temperatures.Length;

            // Return the calculated average.
            return average;
        }

        // Finds the highest temperature and displays all matching days.
        public void DisplayHighestTemperatures()
        {
            // Assume the first temperature is the highest.
            int highest = temperatures[0];

            // Check all remaining temperatures.
            for (int i = 1; i < temperatures.Length; i++)
            {
                // Check whether the current temperature is higher.
                if (temperatures[i] > highest)
                {
                    // Update the highest temperature.
                    highest = temperatures[i];
                }
            }

            // Display the highest temperature.
            Console.WriteLine($"Highest temperature: {highest}°C");

            // Find every day that had the highest temperature.
            for (int i = 0; i < temperatures.Length; i++)
            {
                if (temperatures[i] == highest)
                {
                    // Add 1 because array indexes start at 0.
                    Console.WriteLine($"May {i + 1}");
                }
            }
        }

        public void DisplayLowestTemperatures()
        {
            // Assume the first temperature is the lowest.
            int lowest = temperatures[0];

            // Check all remaining temperatures.
            for (int i = 1; i < temperatures.Length; i++)
            {
                // Check whether the current temperature is lowest.
                if (temperatures[i] < lowest)
                {
                    // Update the lowest temperature.
                    lowest = temperatures[i];
                }
            }

            // Display the lowest  temperature.
            Console.WriteLine($"Lowest temperature: {lowest}°C");

            // Find every day that had the lowest temperature.
            for (int i = 0; i < temperatures.Length; i++)
            {
                if (temperatures[i] == lowest)
                {
                    // Add 1 because array indexes start at 0.
                    Console.WriteLine($"May {i + 1}");
                }


            }
        }

    }
}
