using System;
using System.Collections.Generic;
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
        public void GenerateTemperature()
        {
            // Create a random number generator
            Random random = new Random();

            //Loops it through all 31 position in an array.
            for (int i = 0; i < temperatures.Length; i++)
            {
                //Gaenerates a temeperature from -5 upto 30 degress.
                temperatures[i] = random.Next(-5, 31);

            }
        }
    }
}