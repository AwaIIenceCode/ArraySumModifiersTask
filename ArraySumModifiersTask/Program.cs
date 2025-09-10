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
    
    static long SumRef(ref int[] mainArray, byte measurementСycles, uint totalTime, Stopwatch sw)
    {
        Console.WriteLine();
        long sum = 0;
        
        sw.Start();
        
        for (int i = 0; i < measurementСycles; i++)
        {
            sum = 0;
            for (int j = 0; j < mainArray.Length; j++)
            {
                sum += mainArray[j];
            }
            Console.WriteLine($"Cycle {i + 1}: {sw.ElapsedMilliseconds} ms, sum: {sum}");
            totalTime += (uint)sw.ElapsedMilliseconds;
            sw.Restart();
        }
        Console.WriteLine($"\nWith method \"ref\" Total time working cycles -> {totalTime} ms\tAverage execution time -> {(float)totalTime / measurementСycles} ms");
        sw.Stop();

        return sum;
    }
    
    static long SumOut(int[] mainArray, byte measurementСycles, out uint totalTime, Stopwatch sw)
    {
        Console.WriteLine();
        totalTime = 0;
        long sum = 0;
        
        sw.Start();
        
        for (int i = 0; i < measurementСycles; i++)
        {
            sum = 0;
            for (int j = 0; j < mainArray.Length; j++)
            {
                sum += mainArray[j];
            }
            Console.WriteLine($"Cycle {i + 1}: {sw.ElapsedMilliseconds} ms, sum: {sum}");
            totalTime += (uint)sw.ElapsedMilliseconds;
            sw.Restart();
            sum = 0;
        }
        Console.WriteLine($"\nWith method \"out\" Total time working cycles -> {totalTime} ms\tAverage execution time -> {(float)totalTime / measurementСycles} ms");
        sw.Stop();
        
        return sum;
    }
    
    static long SumIn(in int[] mainArray, byte measurementСycles, uint totalTime, Stopwatch sw)
    {
        Console.WriteLine();
        
        long sum = 0;
        sw.Start();
        
        for (int i = 0; i < measurementСycles; i++)
        {
            sum = 0;
            for (int j = 0; j < mainArray.Length; j++)
            {
                sum += mainArray[j];
            }
            Console.WriteLine($"Cycle {i + 1}: {sw.ElapsedMilliseconds} ms, sum: {sum}");
            totalTime += (uint)sw.ElapsedMilliseconds;
            sw.Restart();
            sum = 0;
        }
        Console.WriteLine($"\nWith method \"in\" Total time working cycles -> {totalTime} ms\tAverage execution time -> {(float)totalTime / measurementСycles} ms");
        sw.Stop();
        
        return sum;
    }
    
    static long SumParams(int[] mainArray, byte measurementСycles, uint totalTime, Stopwatch sw)
    {
        Console.WriteLine();
        
        long sum = 0;
        sw.Start();
        
        for (int i = 0; i < measurementСycles; i++)
        {
            sum = 0;
            for (int j = 0; j < mainArray.Length; j++)
            {
                sum += mainArray[j];
            }
            Console.WriteLine($"Cycle {i + 1}: {sw.ElapsedMilliseconds} ms, sum: {sum}");
            totalTime += (uint)sw.ElapsedMilliseconds;
            sw.Restart();
        }
        Console.WriteLine($"\nWith method \"Params\" Total time working cycles -> {totalTime} ms\tAverage execution time -> {(float)totalTime / measurementСycles} ms");
        sw.Stop();
        
        return sum;
    }
    
    static void Main()
    {
        const uint arraySize = 100000000;
        int[] mainArray = new int[arraySize];

        var sw = new Stopwatch();
        
        long sumResult = 0;
        const byte measurementСycles = 5;
        uint totalTime = 0;
        
        GenerateArray(mainArray);

        SumRef(ref mainArray, measurementСycles, totalTime, sw);
        SumIn(in mainArray, measurementСycles, totalTime, sw);
        SumOut(mainArray, measurementСycles, out totalTime, sw);
        SumParams(mainArray, measurementСycles, totalTime, sw);
    }
}