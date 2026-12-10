using System.Text.Json;

namespace Solution;

public class Program
{

    private static readonly List<List<char>> Grid = [];
    private static readonly List<(int,int)> Directions = [(1,0), (0,1), (-1,0) , (0,-1)];

    private static readonly Dictionary<(int,int), HashSet<char>> DirectionMapping = 
    new(){
        { (1,0) ,['-', '7', 'J']}, 
        { (0,1) ,['|', 'L', 'J']},
        { (-1,0), ['-', 'F', 'L']}, 
        { (0,-1), ['|', '7', 'F']}, 
    };
    
    private static readonly Dictionary<(int,int), (int,int)> OppositeDirectionMapping = 
    new(){
        {(1,0), (-1,0)}, 
        {(0,1), (0,-1)},
        {(-1,0), (1,0)}, 
        {(0,-1), (0,1)},
    };

    private static readonly Dictionary<char, int> Prices = 
    new(){
        { '-', 3}, 
        { '|', 2},
        { 'F', 5}, 
        { '7', 7}, 
        { 'L', 11},
        { 'J', 13},
    };

    private static int H = 0;
    private static int W = 0;


    public static async Task<int> Main()
    {
        string[] items = await JsonFileReader.ReadAsync<string[]>("input.json");

        H = items.Count();
        W = items[0].Length;

        foreach(var el in items)
        {
            Grid.Add(el.ToCharArray().ToList());
        }

    
        Solution1();
        foreach(var el in Grid)
        {
            Console.WriteLine(string.Concat(el));
        }

        return 0;
    }

    public static void Solution1()
    {
        int result = 0;

        for(int i = 0; i < H; i++)
        {
           for(int j = 0; j < W; j++)
            {
                if(Grid[i][j] == '.')
                {
                    Bfs((i,j));
                    result+=CalculatePrice(i,j);
                }
            } 
        }

        Console.WriteLine(result);
    }


    private static void Bfs((int, int) coords)
    {
        Queue<(int, int)> q = new Queue<(int, int)>();
        HashSet<(int, int)> seen = [];

        q.Enqueue(coords);

        while(q.Count > 0)
        {
            (int y, int x) = q.Dequeue();
            
            if(TryGetElement((y,x), out char element))
            {
                Grid[y][x] = element;
            } else continue;

            foreach(var direction in Directions)
            {
                
                (int dx, int dy) = direction;
                int nx = x + dx;
                int ny = y + dy;

                if(nx >= 0 && nx < W && ny >= 0 && ny < H && Grid[ny][nx] == '.' && !seen.Contains((ny,nx)))
                {
                    q.Enqueue((ny,nx));
                    seen.Add((ny,nx));
                }
            }
                
        }

    }

    private static bool TryGetElement((int, int) coords, out char el)
    {
        el = ' ';

        (int y, int x) = coords;

        // HashSet<char> possibleConnections = null;

        List<char> availiable = ['-', '|','F','7','L','J'];
        
        List<(int, int)> availiableDirections = GetAvailiableDirections(y,x);

        if(availiableDirections.Count != 2) return false;

        foreach(var direction in availiableDirections)
        {
            (int dx, int dy) = direction;
            int nx = x + dx;
            int ny = y + dy;

            if(nx >= 0 && nx < W && ny >= 0 && ny < H)
            {
                if(Grid[ny][nx] == '#') continue;
                if(Grid[ny][nx] == '.' || DirectionMapping[direction].Contains(Grid[ny][nx])) 
                {
                    var availiableTypesForTheDirection = DirectionMapping[OppositeDirectionMapping[direction]];
                    availiable = availiable.Intersect(availiableTypesForTheDirection).ToList();
                }
            }
        }
        

        if(availiable?.Count == 1)
        {
            el = availiable.First();
            return true;
        }

        return false;
        
        // if(possibleConnections?.Count != 1) return false;
        // el = possibleConnections.First().Item2;
        // return true;
    }

    private static List<(int,int)> GetAvailiableDirections(int y, int x)
    {
        List<(int, (int, int))> prioritisedDirections = [];

        foreach(var direction in Directions)
        {
            (int dx, int dy) = direction;
            int nx = x + dx;
            int ny = y + dy;

            if(nx >= 0 && nx < W && ny >= 0 && ny < H)
            {
                if(Grid[ny][nx] == '#') continue;

                if(Grid[ny][nx] == '.') prioritisedDirections.Add((2, direction));
                else prioritisedDirections.Add((1, direction));
            }
        }

        var hightPriority = prioritisedDirections.Where(x => x.Item1 == 1).Select(x => x.Item2).ToList();
        var lowPriority = prioritisedDirections.Where(x => x.Item1 == 2).Select(x => x.Item2).ToList();


        if(hightPriority.Count == 2)
        {
            return hightPriority;

        } else if(hightPriority.Count == 1)
        {
            if(lowPriority.Count == 1)
            {
                return prioritisedDirections.Select(x => x.Item2).ToList();
            }
            return []; 
        }

        return prioritisedDirections.Where(x => x.Item1 == 2).Select(x => x.Item2).ToList();


        // IEnumerable<IGrouping<int, (int, (int, int))>> group = prioritisedDirections.GroupBy(x => x.Item1);

        // return group.OrderBy(a => a.Key).Where(x => x.Count() == 2).SelectMany(x => x.Select(y => y.Item2)).ToList();
    }

    private static int CalculatePrice(int y, int x) {
        int initialPrice = Prices.GetValueOrDefault(Grid[y][x], 0);

        int factor = 1 + y + 1000 * x;

        return factor * initialPrice;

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