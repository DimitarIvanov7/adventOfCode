
using System.Text.Json;

namespace Solution
{
    public class Program
    {
        private static readonly Dictionary<char, int> distances = new Dictionary<char, int>()
            {
                { 'r', 1 },
                { 'o', 2 },
                { 'y', 3 },
                { 'g', 4 },
                { 'b', 5 },
                { 'v', 6 }
            };

        public static async Task<int> Main()
        {
            char[] items = await JsonFileReader.ReadAsync<char[]>("input.json");

            Dictionary<char, int> freqCounter = new();

            foreach(char i in items)
            {
                if (freqCounter.ContainsKey(i))
                {
                    freqCounter[i]++;
                } else freqCounter.Add(i,1);
            }

            int result = 0;

            char current = 'r';

            KeyValuePair<char, int> maxDistanceElement = GetMaxDistanceElement(current, freqCounter);

            while(maxDistanceElement.Value != 0)
            {
                result+=maxDistanceElement.Value;
                freqCounter[maxDistanceElement.Key]--;
                maxDistanceElement = GetMaxDistanceElement(current, freqCounter);
                current = maxDistanceElement.Key;
            }

            Console.WriteLine(result);

            return result;
        }

        private static KeyValuePair<char, int> GetMaxDistanceElement(char i, Dictionary<char, int> freqCounter)
        {
            char maxElement = 'x';
            int maxDistance = 0;

            foreach(var (el, count) in freqCounter)
            {
                if (count == 0)
                {
                    continue;
                } 
                if(i == el)  { 
                    maxDistance = 6;
                    maxElement = el;
                    break;
                }
                if(distances[i] > distances[el] && 6 - distances[i] + distances[el] > maxDistance)
                {
                    maxDistance = 6 - distances[i] + distances[el];
                    maxElement = el;
                }
                else if(distances[el] - distances[i] > maxDistance)
                {
                    maxDistance = distances[el] - distances[i];
                    maxElement = el;
                }
                
            }

            return new (maxElement, maxDistance);
        }

        
        public static async Task<int> Main1()
        {
            char[] items = await JsonFileReader.ReadAsync<char[]>("input.json");

            int result = 0;

            int currentPosition = 1;
            int index = 0;
            foreach (char i in items)
            {
                if(index > 0 && items[index] == items[index-1]) {
                    result+=6;
                }
                else if(currentPosition > distances[i])
                {
                    result+= 6 - currentPosition + distances[i];
                } else result+= distances[i] - currentPosition;

                currentPosition = distances[i];

                index++;
                
            }

            Console.WriteLine(result);

            return result;
        }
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
