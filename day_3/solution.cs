
using System.Collections;
using System.Text.Json;

namespace Solution
{
    public class Program
    {

        public static async Task<int> Main()
        {
            char[][] items = await JsonFileReader.ReadAsync<char[][]>("input.json");

            int result = 0;

            HashSet<Tuple<Tuple<int,int>,Tuple<int,int>,Tuple<int,int>,Tuple<int,int>>> visited = new();

            for(int i =0; i<items.Length; i++)
            {
                for(int j =0; j<items.Length; j++)
                {
                    if(items[i][j] == '#')
                    {
                        for(int down = i+1; down<items.Length; down++)
                        {
                            for(int m = 0; m < items.Length; m++)
                            {
                                if(items[down][m] == '#')
                                {
                                    int side = down - i;
                                    int rotation = j - m;

                                    if(down+rotation >=0 && down+rotation <items.Length && 
                                    i+rotation >=0 && i+rotation <items.Length && 
                                    m+side >=0 && m+side<items.Length && 
                                    j+side >=0 && j+side<items.Length)
                                    {
                                        if(items[down+rotation][m+side] == '#' && items[i+rotation][j+side] == '#') {
                                            List<Tuple<int,int>> pointsList = new()
                                            {
                                                Tuple.Create(i, j),
                                                Tuple.Create(i+rotation, j+side),
                                                Tuple.Create(down, m),
                                                Tuple.Create(down+rotation, m+side),
                                            };

                                            pointsList.Sort((x,y) => { 
                                                if(x.Item1 != y.Item1) return x.Item1.CompareTo(y.Item1);
                                                return x.Item2.CompareTo(y.Item2);
                                            });
                                            
                                            Tuple<Tuple<int,int>,Tuple<int,int>,Tuple<int,int>,Tuple<int,int>> pointsTuple = 
                                            Tuple.Create(pointsList[0], pointsList[1], pointsList[2], pointsList[3]);

                                            if(!visited.Contains(pointsTuple))
                                            {
                                                visited.Add(pointsTuple);
                                                result++;
                                            }
                                        }
                                    }

                                   
                                }
                            }

                        }
                    }
                }
            }
            

            Console.WriteLine(result);

            return result;
        }

        public static async Task<int> Main1()
        {
            char[][] items = await JsonFileReader.ReadAsync<char[][]>("input.json");

            int result = 0;

            for(int i =0; i<items.Length; i++)
            {
                for(int j =0; j<items.Length; j++)
                {
                    if(items[i][j] == '#')
                    {
                        int y = i+1;
                        int x = j+1;

                        while(y < items.Length && x < items.Length)
                        {
                            if(items[y][x] == '#' && items[i][x] == '#' && items[y][j] == '#') result++;
                            y++;
                            x++;

                        }
                    }
                }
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
