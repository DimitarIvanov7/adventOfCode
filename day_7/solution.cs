using System.Runtime.InteropServices.Marshalling;
using System.Text.Json;

namespace Solution;

// public class ResolveFactory
// {
//     public abstract (int,int) Resolve()


// }

public class Program
{

    private static readonly Dictionary<string, List<List<string>>> Instructions = [];
    private static readonly Dictionary<string, (int,int)> Coordinates = [];

    public static async Task<int> Main()
    {
        string[] items = await JsonFileReader.ReadAsync<string[]>("input.json");

        foreach(var el in items)
        {
            string[] split = el.Split(' ');

            if(Instructions.TryGetValue(split.First(), out var instruct))
            {
                instruct.Add(split.Skip(1).ToList());
            } else Instructions[split.First()] = new List<List<string>>{ split.Skip(1).ToList() };

            
        }

    
        Solution1();
        Solution2();

        return 0;
    }

    public static void Solution1()
    {
        (int, int) result = Solve("SHOVEL");

        Console.WriteLine(result);
    }

    public static void Solution2()
    {
       
    }

    private static (int,int) Solve(string id)
    {
        var instruction = Instructions[id].Last();
        
        if(Coordinates.TryGetValue(id, out (int,int) val))
        {
            return val;
        }

        if(instruction.Contains("at")) {
            var coords = GetCoordinates(instruction);
            Coordinates[id] = coords;
            return coords;
            };

        if(instruction.Contains("from"))
        {
            string referencePoint = instruction.Last();
            var coordsDiff = GetCoordinates(instruction);
            var coords = Solve(referencePoint);
            return (coords.Item1 + coordsDiff.Item1, coords.Item2 + coordsDiff.Item2);

        }

        var referencePoint1 = instruction.Last();
        var referencePoint2 = instruction[^3];

        var coords1 = Solve(referencePoint1);
        var coords2 = Solve(referencePoint2);


        return ((coords1.Item1 + coords2.Item1) / 2, (coords1.Item2 + coords2.Item2) / 2);

    }

    private static (int,int) GetCoordinates(List<string> s)
    {
        var digits = s.Where(x => int.TryParse(x, out _)).ToList();

        if(digits.Count != 2) throw new Exception("Invalid coordinates");

        return (int.Parse(digits[0]), int.Parse(digits[1]));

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