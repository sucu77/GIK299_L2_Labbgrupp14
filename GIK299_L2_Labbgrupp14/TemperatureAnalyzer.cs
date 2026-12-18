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




        // US6: Sorts the temperatures in ascending or descending order. 
        public void SortTemperatures(bool ascending)
        {
            // Create a new array with the same size as the original temperature array.
            int[] sortedTemperatures = new int[temperatures.Length];

            // Copy all temperatures into the new array so the original array stays unchanged.
            Array.Copy(temperatures, sortedTemperatures, temperatures.Length);

            // Loop through the array, one position at a time.
            for (int i = 0; i < sortedTemperatures.Length - 1; i++)
            {
                // Compare the current temperature with the temperatures after it.
                for (int j = i + 1; j < sortedTemperatures.Length; j++)
                {
                    // Create a Boolean variable to decide whether two temperatures should switch places.
                    bool Swap;

                    // Check if the user wants ascending order (lowest to highest).
                    if (ascending)
                    {
                        // Swap if the current temperature is greater than the next temperature.
                        Swap = sortedTemperatures[i] > sortedTemperatures[j];
                    }
                    else
                    {
                        // Otherwise, swap if the current temperature is smaller than the next temperature.
                        Swap = sortedTemperatures[i] < sortedTemperatures[j];
                    }

                    // Check if the two temperatures need to change places.
                    if (shouldSwap)
                    {
                        // Temporarily save the current temperature.
                        int temp = sortedTemperatures[i];

                        // Move the other temperature into the current position.
                        sortedTemperatures[i] = sortedTemperatures[j];

                        // Put the saved temperature into the other position.
                        sortedTemperatures[j] = temp;
                    }
                }
            }

            // Loop through the sorted array to display all temperatures.
            for (int i = 0; i < sortedTemperatures.Length; i++)
            {
                // Print each temperature.
                Console.WriteLine($"{sortedTemperatures[i]}°C");
            }

        }


        // US8: Displays the temperature for the selected day and the days before and after it.
        public void ShowTemperaturesAroundDay(int day)
        {
            // Check whether the selected day is within the valid range (1–31).
            if (day < 1 || day > temperatures.Length)
            {
                // Display an error message if the day is invalid.
                Console.WriteLine("Invalid day!");

                // Stop the method because the selected day is invalid.
                return;
            }

            // Check if the selected day is the first day of May.
            if (day == 1)
            {
                // Display a message because there is no previous day.
                Console.WriteLine("There is no day before May 1.");
            }
            else
            {
                // Display the previous day's number and temperature.
                Console.WriteLine($"May {day - 1}: {temperatures[day - 2]}°C");
            }

            // Display the selected day's number and temperature.
            Console.WriteLine($"May {day}: {temperatures[day - 1]}°C");

            // Check if the selected day is the last day of May.
            if (day == 31)
            {
                // Display a message because there is no following day.
                Console.WriteLine("There is no day after May 31.");
            }
            else
            {
                // Display the following day's number and temperature.
                Console.WriteLine($"May {day + 1}: {temperatures[day]}°C");
            }
        }


        // US9: Finds the most common temperature and displays how many times it occurs.
        public void FindMostCommonTemperature()
        {
            // Store the highest number of occurrences found.
            int maxCount = 0;

            // Loop through every temperature in the array.
            for (int i = 0; i < temperatures.Length; i++)
            {
                // Reset the counter for the current temperature.
                int count = 0;

                // Compare the current temperature with every temperature in the array.
                for (int j = 0; j < temperatures.Length; j++)
                {
                    // Check if the two temperatures are equal.
                    if (temperatures[j] == temperatures[i])
                    {
                        // Increase the counter if the temperatures match.
                        count++;
                    }
                }

                // Check if this temperature occurs more often than the previous maximum.
                if (count > maxCount)
                {
                    // Update the highest frequency.
                    maxCount = count;
                }
            }

            // Check if every temperature appears only once.
            if (maxCount == 1)
            {
                // Display a message because no temperature occurs more than once.
                Console.WriteLine("No temperature occurs more than once.");

                // Stop the method.
                return;
            }

            // Display how many times the most common temperature occurs.
            Console.WriteLine($"The most common temperature occurs {maxCount} times:");

            // Loop through the temperatures again to find all the most common values.
            for (int i = 0; i < temperatures.Length; i++)
            {
                // Reset the counter for the current temperature.
                int count = 0;

                // Compare the current temperature with every temperature in the array.
                for (int j = 0; j < temperatures.Length; j++)
                {
                    // Check if the temperatures are equal.
                    if (temperatures[j] == temperatures[i])
                    {
                        // Increase the counter when they match.
                        count++;
                    }
                }

                // Assume that this temperature has not already been displayed.
                bool alreadyDisplayed = false;

                // Check all positions before the current position.
                for (int k = 0; k < i; k++)
                {
                    // Check if this temperature appeared earlier in the array.
                    if (temperatures[k] == temperatures[i])
                    {
                        // Mark the temperature as already displayed.
                        alreadyDisplayed = true;
                    }
                }

                // Check if this temperature has the highest frequency and has not been displayed before.
                if (count == maxCount && !alreadyDisplayed)
                {
                    // Display the temperature.
                    Console.WriteLine($"{temperatures[i]}°C");
                }
            }
        }
    }
}