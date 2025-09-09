using System;
using System.Diagnostics;

class MyClass
{
    static void GenerateArray(int[] mainArray)
    {
        Random rnd = new Random();

        for (int i = 0; i < mainArray.Length; i++)
        {
            mainArray[i] = rnd.Next(-1, 101);
        }
    }
    
    static void SumRef(ref int[] mainArray, long sumResult, byte measurementСycles, uint totalTime, Stopwatch sw)
    {
        Console.WriteLine();
        
        sw.Start();
        
        for (int i = 0; i < measurementСycles; i++)
        {
            for (int j = 0; j < mainArray.Length; j++)
            {
                sumResult += mainArray[j];
            }
            Console.WriteLine($"Cycle {i + 1}: {sw.ElapsedMilliseconds} ms, sum: {sumResult}");
            totalTime += (uint)sw.ElapsedMilliseconds;
            sw.Restart();
            sumResult = 0;
        }
        Console.WriteLine($"\nWith method \"ref\" Total time working cycles -> {totalTime} ms\tAverage execution time -> {(float)totalTime / measurementСycles} ms");
        sw.Stop();
    }
    
    static void SumOut(int[] mainArray, long sumResult, byte measurementСycles, out uint totalTime, Stopwatch sw)
    {
        Console.WriteLine();
        totalTime = 0;
        
        sw.Start();
        
        for (int i = 0; i < measurementСycles; i++)
        {
            for (int j = 0; j < mainArray.Length; j++)
            {
                sumResult += mainArray[j];
            }
            Console.WriteLine($"Cycle {i + 1}: {sw.ElapsedMilliseconds} ms, sum: {sumResult}");
            totalTime += (uint)sw.ElapsedMilliseconds;
            sw.Restart();
            sumResult = 0;
        }
        Console.WriteLine($"\nWith method \"out\" Total time working cycles -> {totalTime} ms\tAverage execution time -> {(float)totalTime / measurementСycles} ms");
        sw.Stop();
    }
    
    static void SumIn(in int[] mainArray, long sumResult, byte measurementСycles, uint totalTime, Stopwatch sw)
    {
        Console.WriteLine();
        
        sw.Start();
        
        for (int i = 0; i < measurementСycles; i++)
        {
            for (int j = 0; j < mainArray.Length; j++)
            {
                sumResult += mainArray[j];
            }
            Console.WriteLine($"Cycle {i + 1}: {sw.ElapsedMilliseconds} ms, sum: {sumResult}");
            totalTime += (uint)sw.ElapsedMilliseconds;
            sw.Restart();
            sumResult = 0;
        }
        Console.WriteLine($"\nWith method \"in\" Total time working cycles -> {totalTime} ms\tAverage execution time -> {(float)totalTime / measurementСycles} ms");
        sw.Stop();
    }
    
    static void SumParams(in int[] mainArray, long sumResult, byte measurementСycles, uint totalTime, Stopwatch sw)
    {
        Console.WriteLine();
        
        sw.Start();
        
        for (int i = 0; i < measurementСycles; i++)
        {
            for (int j = 0; j < mainArray.Length; j++)
            {
                sumResult += mainArray[j];
            }
            Console.WriteLine($"Cycle {i + 1}: {sw.ElapsedMilliseconds} ms, sum: {sumResult}");
            totalTime += (uint)sw.ElapsedMilliseconds;
            sw.Restart();
            sumResult = 0;
        }
        Console.WriteLine($"\nWith method \"Params\" Total time working cycles -> {totalTime} ms\tAverage execution time -> {(float)totalTime / measurementСycles} ms");
        sw.Stop();
    }
    
    static void Main()
    {
        const uint arraySize = 1000000000;
        int[] mainArray = new int[arraySize];

        var sw = new Stopwatch();
        
        long sumResult = 0;
        const byte measurementСycles = 5;
        uint totalTime = 0;
        
        GenerateArray(mainArray);

        SumRef(ref mainArray, sumResult,  measurementСycles, totalTime, sw);
        SumIn(in mainArray, sumResult, measurementСycles, totalTime, sw);
        SumOut(mainArray, sumResult, measurementСycles, out totalTime, sw);
        SumParams(in mainArray, sumResult, measurementСycles, totalTime, sw);
    }
}