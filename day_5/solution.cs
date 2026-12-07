using System.Dynamic;
using System.Text.Json;

namespace Solution;

public enum ValidationStates  { 
    Invalid,
    Valid,
    Indeterminate
}
public class Program
{
    private static string [] Commands = [];
    public static async Task<int> Main()
    {
        string[] items = await JsonFileReader.ReadAsync<string[]>("input.json");
        Commands = items;

        HashSet<int> seen =[];

        bruteforce2(0, seen);

        int result = seen.Aggregate(0, (total, next) => total+next);

        Console.WriteLine(result);

        return result;
    }

    private static void bruteforce2(int input, HashSet<int> seen)
    {
        if(seen.Contains(input)) return;
        if(Math.Log10(input) >= 4) return;

        seen.Add(input);

        foreach(string command in Commands)
        {
            bruteforce2(Sanitize(Transform(input, command)), seen);
        }

        return;
    }

    private static HashSet<int> bruteforce1(int input=0, int level = 0)
    {
        HashSet<int> values = [input];

        if(level == 3) return values;

        foreach(string command in Commands)
        {
            values.UnionWith(bruteforce1(Sanitize(Transform(input, command)), level+1));
        }
    
        return values;
    }

    private static int Sanitize(string input)
    {
        if(String.IsNullOrEmpty(input)) return 0;
        if(input.StartsWith('0') && input.Length < 1) return int.Parse(input.Remove(0,1));
        return int.Parse(input);

    }

    private static string Transform(int inputInt, string command)
    {
        string input = inputInt.ToString();
        if(command.Length == 1) return input+command;
        if(command == "bksp") return input.Remove(input.Length-1);
        if(command.Contains('>')) return input.Replace(command[0],command[^1]);
        if(command.StartsWith('*'))
        {
            int result = int.Parse(input) * int.Parse(command[^1].ToString());
            return result.ToString();
        } 
        if(command.StartsWith('/'))
        {
            int result = int.Parse(input) / int.Parse(command[^1].ToString());
            return result.ToString();
        }
        return Convert.ToString(int.Parse(input), 8);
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


