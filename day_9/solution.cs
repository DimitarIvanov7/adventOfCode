using System.Runtime.InteropServices;
using System.Text.Json;

namespace Solution;

// static class Extensions
// {
//     static List<List<char>>()
    
// }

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
    

    private static readonly Dictionary<(int,int), HashSet<char>> OutBoundDirectionMapping = 
    new(){
        // { (1,0) ,['-', '7', 'J']},
        { (-1,0) ,['-', '7', 'J']}, 
        // { (0,1) ,['|', 'L', 'J']},
        { (0,-1) ,['|', 'L', 'J']},
        // { (-1,0), ['-', 'F', 'L']}, 
        { (1,0), ['-', 'F', 'L']},
        // { (0,-1), ['|', '7', 'F']},
        { (0,1), ['|', '7', 'F']}, 
    };
    
    private static readonly Dictionary<(int,int), (int,int)> OppositeDirectionMapping = 
    new(){
        {(1,0), (-1,0)}, 
        {(0,1), (0,-1)},
        {(-1,0), (1,0)}, 
        {(0,-1), (0,1)},
    };

    // private static readonly Dictionary<char, HashSet<char>> SymbolConnections = 
    // new(){
    //     { '-', ['-']}, 
    //     { '|', 2},
    //     { 'F', 5}, 
    //     { '7', 7}, 
    //     { 'L', 11},
    //     { 'J', 13},
    // };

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

        var test = CheckAll(y, x);

        if(test.Count != 1) return false;
        el = test.First();
        return true;

        // if(availiableDirections.Count != 2) return false;

        // foreach(var direction in availiableDirections)
        // {
        //     (int dx, int dy) = direction;
        //     int nx = x + dx;
        //     int ny = y + dy;

        //     if(nx >= 0 && nx < W && ny >= 0 && ny < H)
        //     {

        //         if(Grid[ny][nx] == '#') continue;
        //         if(Grid[ny][nx] == '.' || DirectionMapping[direction].Contains(Grid[ny][nx])) 
        //         {
        //             var availiableTypesForTheDirection = DirectionMapping[OppositeDirectionMapping[direction]];
        //             availiable = availiable.Intersect(availiableTypesForTheDirection).ToList();
        //         }
        //     }
        // }
        

        // if(availiable?.Count == 1)
        // {
        //     el = availiable.First();
        //     return true;
        // }

        // return false;
        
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

    private static char? GetAvailiableSymbol((int,int) coord1, (int,int) direction1, (int,int) coord2, (int, int) direction2)
    {
        // (int dy1, int dx1) = direction1;
        // (int dy2, int dx2) = direction2;


        (int y1, int x1) = coord1;
        (int y2, int x2) = coord2;

        if(Grid[y1][x1] != '.' && !DirectionMapping[direction1].Contains(Grid[y1][x1])) return null;
        if(Grid[y2][x2] != '.' && !DirectionMapping[direction2].Contains(Grid[y2][x2])) return null;

        var availiableForDirection1 = DirectionMapping[OppositeDirectionMapping[direction1]];

        var availiableForDirection2 = DirectionMapping[OppositeDirectionMapping[direction2]];


        // var availiableForDirection1 = DirectionMapping[OppositeDirectionMapping[direction1]]
        // .Where(x => Grid[y1][x1] == '.' ? true :   DirectionMapping[OppositeDirectionMapping[direction2]].Contains(x));

        // var availiableForDirection2 = DirectionMapping[OppositeDirectionMapping[direction2]]
        // .Where(x => Grid[y2][x2] == '.' ? true : DirectionMapping[OppositeDirectionMapping[direction1]].Contains(x));;

        // int ny1 = y1+dy1;
        // int nx1 = x1+dx1;

        // int ny2 = y2+dy2;
        // int nx2 = x2+dx2;

        // var expectedForDirection1 = DirectionMapping[OppositeDirectionMapping[direction1]];
        // var expectedForDirection2 = DirectionMapping[OppositeDirectionMapping[direction2]];


        return availiableForDirection1.Intersect(availiableForDirection2).First();
    }


    private static List<char> CheckAll(int y, int x)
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
            (int dx1, int dy1) = availiableDirections[i];
            int nx1 = x + dx1;
            int ny1 = y + dy1;

            for(int k = i+1; k< availiableDirections.Count; k++)
            {
                var direction2 = availiableDirections[k];
                (int dx2, int dy2) = availiableDirections[k];
                int nx2 = x + dx2;
                int ny2 = y + dy2;

                var result = GetAvailiableSymbol((ny1, nx1), availiableDirections[i], (ny2, nx2), availiableDirections[k]);
                if(result is null) continue;
                
                availiableSymbols.Add(((ny1,nx1), (ny2,nx2),(char)result));
            }
        }

        //prioritise symbols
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