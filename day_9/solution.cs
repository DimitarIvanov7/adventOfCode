using System.Text.Json;

namespace Solution;

public class Program
{
    private static readonly List<List<char>> Grid = [];
    private static readonly List<(int,int)> Directions = [(1,0), (0,1), (-1,0) , (0,-1)];

    private static readonly Dictionary<(int,int), HashSet<char>> DirectionToSymbolsMapping = 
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

        return 0;
    }

    public static void Solution1()
    {
        for(int i = 0; i < H; i++)
        {
           for(int j = 0; j < W; j++)
            {
                if(Grid[i][j] == '.')
                {
                    Bfs((i,j));
                }
            } 
        }

        double result = CalculatePrice();

        PrintGrid();

        Console.WriteLine(result);
    }


    private static void Bfs((int, int) coords)
    {
        Queue<(int, int)> q = new Queue<(int, int)>();

        q.Enqueue(coords);

        while(q.Count > 0)
        {
            (int y, int x) = q.Dequeue();
            
            if(TryGetSymbolToAdd((y,x), out char symbol))
            {
                Grid[y][x] = symbol;

            } else continue;

            foreach(var direction in Directions)
            {
                
                (int dx, int dy) = direction;
                int nx = x + dx;
                int ny = y + dy;

                if(nx >= 0 && nx < W && ny >= 0 && ny < H && Grid[ny][nx] == '.')
                {
                    q.Enqueue((ny,nx));
                }
            }
        }
    }

    private static bool TryGetSymbolToAdd((int, int) coords, out char symbol)
    {
        symbol = ' ';

        (int y, int x) = coords;

        var availiableSymbols = FindAvaliableSymbols(y, x);

        if(availiableSymbols.Count != 1) return false;

        symbol = availiableSymbols.First();

        return true;
    }
    
    private static List<char> FindAvaliableSymbols(int y, int x)
    {
        HashSet<((int,int), (int, int), char)> availiableSymbols = [];

        List<(int,int)> availiableDirections  = [];
        
        foreach(var direction in Directions)
        {
            (int dx, int dy) = direction;
            int nx = x + dx;
            int ny = y + dy;

            if(nx >= 0 && nx < W && ny >= 0 && ny < H)
            {
                availiableDirections.Add(direction);
            }
        }

        for(int i = 0; i< availiableDirections.Count; i++)
        {
            var direction1 = availiableDirections[i];
            (int dx1, int dy1) = direction1;
            int nx1 = x + dx1;
            int ny1 = y + dy1;

            for(int k = i+1; k< availiableDirections.Count; k++)
            {
                var direction2 = availiableDirections[k];
                (int dx2, int dy2) = direction2;
                int nx2 = x + dx2;
                int ny2 = y + dy2;

                if(TryGetConnectingSymbol((ny1, nx1), direction1, (ny2, nx2), direction2, out char symbol))
                {
                    availiableSymbols.Add(((ny1,nx1), (ny2,nx2), symbol));
                }
            }
        }

        //prioritise neighbours that aren't empty
        if(availiableSymbols.Count() > 1)
        {
            availiableSymbols = availiableSymbols.Where(x =>
            {
                (int y1, int x1) = x.Item1;
                (int y2, int x2) = x.Item2;
                return Grid[y1][x1] !='.' && Grid[y2][x2] !='.';
            }).ToHashSet();
        }

        return availiableSymbols.Select(x => x.Item3).ToList();
    }

    private static bool TryGetConnectingSymbol((int,int) coord1, (int,int) direction1, (int,int) coord2, (int, int) direction2, out char symbol)
    {
        symbol = ' ';

        var intersection = GetAvailiableSymbol(coord1, direction1).Intersect(GetAvailiableSymbol(coord2, direction2));

        if(!intersection.Any()) return false;
        
        symbol = intersection.First();

        return true;
    }

    private static HashSet<char> GetAvailiableSymbol((int,int) coord, (int,int) direction)
    {
        (int y, int x) = coord;

        if(Grid[y][x] != '.' && !DirectionToSymbolsMapping[direction].Contains(Grid[y][x])) return [];

        return DirectionToSymbolsMapping[OppositeDirectionMapping[direction]];
    }

    private static double CalculatePrice() {

        double result = 0;

        for(int i = 0; i < H; i++)
        {
           for(int j = 0; j < W; j++)
            {
                result+=CalculatePrice(i,j);
            } 
        }

        return result;
    }

    private static int CalculatePrice(int y, int x) {
        
        int initialPrice = Prices.GetValueOrDefault(Grid[y][x], 0);

        int factor = 1 + y + 1000 * x;

        return factor * initialPrice;
    }

    private static void PrintGrid()
    {
        foreach(var el in Grid)
        {
            Console.WriteLine(string.Concat(el));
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