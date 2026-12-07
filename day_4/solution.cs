using System.Text.Json;

namespace Solution;

public enum ValidationStates  { 
    Invalid,
    Valid,
    Indeterminate
}
public class Program
{
    public static async Task<int> Main1()
    {
        string[] items = await JsonFileReader.ReadAsync<string[]>("input.json");

        int result = 0;
        
        for(int i = 0; i < items.Length; i++)
        {
            result+=bruteforce("", items[i]);
        }

        Console.WriteLine(result);

        return result;
    }

    private static int bruteforce(string pattern, string expected)
    {
        ValidationStates validation = IsValid(pattern,expected);

        if(validation == ValidationStates.Invalid)  { 
            return int.MaxValue;
        }

        if(validation == ValidationStates.Valid)   {
                return pattern.Length;
        }

        return 
            new [] { bruteforce(pattern+'r', expected),
            bruteforce(pattern+'o', expected),
            bruteforce(pattern+'y', expected),
            bruteforce(pattern+'g', expected),
            bruteforce(pattern+'b', expected),
            bruteforce(pattern+'v', expected)}.Min();
    }

    private static ValidationStates IsValid(string pattern, string expected)
    {   
        if(pattern.Length == 0) return ValidationStates.Indeterminate;
        if(pattern.Length > expected.Length) return ValidationStates.Invalid;

        string test = "";

        while(test.Length < expected.Length)
        {
            test+=pattern;
        }

        for(int i = 0; i< expected.Length; i++)
        {
            if(expected[i] != '?' && test[i] != expected[i])  { 
                return i < pattern.Length ? ValidationStates.Invalid : ValidationStates.Indeterminate;
            }
        }

        return ValidationStates.Valid;
    }

    public static async Task<int> Main2()
    {
        char[] items = await JsonFileReader.ReadAsync<char[]>("input.json");

        int result = 0;
        
        for(int i = 1; i < items.Length; i++)
        {
            if(isValid(items, i)) { 
                result = i;
                break;
            }
        }

        Console.WriteLine(result);

        return result;
    }

    private static bool isValid(char[] data, int pageSize)
    {
        for(int i = pageSize; i < data.Length ; i+=pageSize)
        {
            for(int j = i-pageSize; j < i; j++)
            {
                int nextPageIndex = j+pageSize;

                if(nextPageIndex >= data.Length) break;

                if(data[j] != '?' && data[nextPageIndex] != '?' && data[j] != data[nextPageIndex]) return false;
            }
        }

        return true; 
    }


    public static class JsonFileReader
    {
        public static async Task<T> ReadAsync<T>(string filePath)
        {
            using FileStream stream = File.OpenRead(filePath);

            var options = new JsonSerializerOptions
            {
                TypeInfoResolver = new System.Text.Json.Serialization.Metadata.DefaultJsonTypeInfoResolver()
            };

            return await JsonSerializer.DeserializeAsync<T>(stream, options)
                ?? throw new InvalidOperationException("JSON deserialization returned null.");
        }
    }
}


