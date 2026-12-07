
using System.Text.Json;

namespace Solution
{
    public class Program
    {
        public static async Task<int> Main()
        {
            int[] items = await JsonFileReader.ReadAsync<int[]>("input.json");

            Dictionary<int, int> itemCounts = new Dictionary<int, int>();

            foreach (int i in items)
            {
                if(itemCounts.TryGetValue(i, out var existing))
                {
                    itemCounts[i]++;
                } else
                {
                    itemCounts.Add(i, 1);
                }

            }

            PriorityQueue<int, int> pq = new();

            foreach((int el ,int count) in itemCounts)
            {
                pq.Enqueue(el, -count);
            }

            int result = 1;

            for(int i = 0; i< 3; i++)
            {   
                var curr = pq.Dequeue();
                Console.WriteLine(curr);
                result*= curr;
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
