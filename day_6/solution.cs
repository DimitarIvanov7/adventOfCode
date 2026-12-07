using System.Text.Json;

namespace Solution;

public class Program
{
    private static Dictionary<string, List<string>> AdjList = [];

    private static Dictionary<string, (int,int)> Coordinates = [];

    private static readonly List<(int,int)> Directions = [(1,0), (0,1), (-1,0) , (0,-1)];

    public static async Task<int> Main()
    {
        string[] items = await JsonFileReader.ReadAsync<string[]>("input.json");

        foreach(var el in items)
        {
            string[] connections = el.Split(',');

            IEnumerable<(string,string)> neighbours = connections.Skip(1).Select(x => (connections[0], x));
            
            foreach(var neighbour in neighbours)
            {
                if(AdjList.TryGetValue(neighbour.Item1, out var existing1))
                {
                    existing1.Add(neighbour.Item2);
                } else AdjList[neighbour.Item1] = [neighbour.Item2];

                if(AdjList.TryGetValue(neighbour.Item2, out var existing2))
                {
                    existing2.Add(neighbour.Item1);
                } else AdjList[neighbour.Item2] = [neighbour.Item1];
            }
            
        }

        Solution1();
        Solution2();

        return 0;
    }

    public static void Solution1()
    {
         List<string> edges = AdjList.Where(x => x.Value.Count == 2).Select(x => x.Key).ToList();

        string result = "none";

        foreach(var node in AdjList.Keys)
        {
            int distanceToEdge = getPathLength(node, edges[0]);
            if(edges.Skip(1).All(edge => getPathLength(node, edge) == distanceToEdge)) {
                result = node;
                break;
            }
        }

        Console.WriteLine(result);
    }

    public static void Solution2()
    {
        Coordinates["1"] = (47,30);
        Coordinates["2"] = (29,59);
        Coordinates["3"] = (56,35);

        IEnumerable<(int,int)>? answer = null;

        foreach(var coordinate in Coordinates)
        {
            int distance = getPathLength(coordinate.Key, "2026");
            var pointsAtDistance = GetpointsAtDistance(coordinate.Value, distance);

            if(answer is null) answer = pointsAtDistance;
            else answer = answer.Intersect(pointsAtDistance);
            
        }

        foreach(var el in answer)
        {
            Console.WriteLine(el);
        }

    }


    public static List<(int,int)> GetpointsAtDistance((int,int) start, int requiredDistance)
    {
        HashSet<(int,int)> seen = [];

        Queue<(int,int)> q = [];

        List<(int,int)> points = [];

        q.Enqueue(start);

        seen.Add(start);

        int distance = 0;

        while(distance <= requiredDistance)
        {
            var current = q.Dequeue();

            (int y, int x) = current;

            foreach(var direction in Directions)
            {
                (int dy, int dx) = direction;

                int ny = y + dy;
                int nx = x + dx;

                distance = CalculateDistanceBetweenPoints((ny,nx), (start.Item1, start.Item2));

                if(distance == requiredDistance)
                {
                    points.Add((ny,nx));
                }

                if(distance > requiredDistance) break;

                if(!seen.Contains((ny,nx)))
                {
                    q.Enqueue((ny,nx));
                    seen.Add((ny,nx));
                }
            }
        } 

        return points;
    }

    public static int CalculateDistanceBetweenPoints((int,int) a, (int,int) b) => Math.Abs(a.Item1 - b.Item1) + Math.Abs(a.Item2 - b.Item2);

    public static int getPathLength(string start, string end)
    {
        Queue<string?> q = [];

        q.Enqueue(start);
        q.Enqueue(null);

        HashSet<string> seen = [];
        seen.Add(start);

        int path = 0;

        while(q.Count > 1)
        {
            var current = q.Dequeue();

            if(current == end) return path; 

            if(current is null)
            {
                path++;
                q.Enqueue(null);
                continue;
            }

            var neighbours = AdjList[current];
            
            foreach(var element in neighbours)
            {
                if(!seen.Contains(element)) { 
                    q.Enqueue(element);
                    seen.Add(element);
                }
            }
        }

        return -1;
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