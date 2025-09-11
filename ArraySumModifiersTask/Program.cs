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
    
    static long SumRef(ref int[] mainArray, byte measurementCycles, uint totalTime, Stopwatch sw)
    {
        Console.WriteLine();
        long sum = 0;
        
        sw.Start();
        
        for (int i = 0; i < measurementCycles; i++)
        {
            sum = 0;
            for (int j = 0; j < mainArray.Length; j++)
            {
                sum += mainArray[j];
            }
            if (i == 0) mainArray[0] = -mainArray[0];
            Console.WriteLine($"Cycle {i + 1}: {sw.ElapsedMilliseconds} ms, sum: {sum}");
            totalTime += (uint)sw.ElapsedMilliseconds;
            sw.Restart();
        }
        Console.WriteLine($"\nWith method \"ref\" Total time working cycles -> {totalTime} ms\nAverage execution time -> {(float)totalTime / measurementCycles} ms");
        sw.Stop();

        return sum;
    }
    
    static void SumOut(int[] mainArray, byte measurementCycles, out long sum, out uint totalTime, Stopwatch sw)
    {
        Console.WriteLine();
        sum = 0;
        totalTime = 0;
    
        sw.Start();
    
        for (int i = 0; i < measurementCycles; i++)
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
        Console.WriteLine($"\nWith method \"out\" Total time working cycles -> {totalTime} ms\nAverage execution time -> {(float)totalTime / measurementCycles} ms");
        sw.Stop();
    }
    
    static long SumIn(in int[] mainArray, byte measurementCycles, uint totalTime, Stopwatch sw)
    {
        Console.WriteLine();
        
        long sum = 0;
        sw.Start();
        
        for (int i = 0; i < measurementCycles; i++)
        {
            for (int j = 0; j < mainArray.Length; j++)
            {
                sum += mainArray[j];
            }
            Console.WriteLine($"Cycle {i + 1}: {sw.ElapsedMilliseconds} ms, sum: {sum}");
            totalTime += (uint)sw.ElapsedMilliseconds;
            sw.Restart();
        }
        Console.WriteLine($"\nWith method \"in\" Total time working cycles -> {totalTime} ms\nAverage execution time -> {(float)totalTime / measurementCycles} ms");
        sw.Stop();
        
        return sum;
    }
    
    static long SumParams(byte measurementCycles, uint totalTime, Stopwatch sw, params int[] arr)
    {
        Console.WriteLine();
        
        long sum = 0;
        sw.Start();
        
        for (int i = 0; i < measurementCycles; i++)
        {
            sum = 0;
            for (int j = 0; j < arr.Length; j++)
            {
                sum += arr[j];
            }
            Console.WriteLine($"Cycle {i + 1}: {sw.ElapsedMilliseconds} ms, sum: {sum}");
            totalTime += (uint)sw.ElapsedMilliseconds;
            sw.Restart();
        }
        Console.WriteLine($"\nWith method \"params\" Total time working cycles -> {totalTime} ms\nAverage execution time -> {(float)totalTime / measurementCycles} ms");
        sw.Stop();
        
        return sum;
    }
    
    static void Main()
    {
        const uint arraySize = 10000000;
        int[] mainArray = new int[arraySize];
        GenerateArray(mainArray);

        var sw = new Stopwatch();
        const byte measurementCycles = 5;
        uint totalTime = 0;

        sw.Reset();
        long sumRef = SumRef(ref mainArray, measurementCycles, totalTime, sw);
        Console.WriteLine($"\nFirst element after ref: {mainArray[0]}");
        Console.WriteLine($"Final sum with ref: {sumRef}");

        sw.Reset();
        long sumIn = SumIn(in mainArray, measurementCycles, totalTime, sw);
        Console.WriteLine($"Final sum with in: {sumIn}");

        sw.Reset();
        SumOut(mainArray, measurementCycles, out long sumOut, out totalTime, sw);
        Console.WriteLine($"Final sum with out: {sumOut}");

        sw.Reset();
        long sumParamsArray = SumParams(measurementCycles, totalTime, sw, mainArray);
        Console.WriteLine($"Final sum with params (array): {sumParamsArray}");

        sw.Reset();
        long sumParamsSmall = SumParams(measurementCycles, totalTime, sw, 1, 2, 3, 4, 5);
        Console.WriteLine($"Final sum with params (small): {sumParamsSmall}");
    }
}