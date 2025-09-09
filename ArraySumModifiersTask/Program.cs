using System;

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
    
    static void SumRef()
    {
        
    }
    
    static void SumOut()
    {
        
    }
    
    static void SumIn()
    {
        
    }
    
    static void SumParams()
    {
        
    }
    
    static void Main()
    {
        const int arraySize = 1000000;
        int[] mainArray = new int[arraySize];
        
        GenerateArray(mainArray);
    }
}