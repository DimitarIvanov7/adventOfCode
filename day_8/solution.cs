using System.Text;

namespace Solution;

public class Program
{
    private static readonly string seed = "mqgvswdt";
    private static readonly double start = 100000000000000 + 1243;
    private static readonly double length = 16;

    public static async Task<int> Main()
    {
        Solution();

        return 0;
    }

    public static void Solution()
    {
        double stringLength = seed.Length;
        double pageSize = 1;

        while(stringLength < start + length)
        {
            stringLength+=pageSize;
            pageSize++;
        }

        List<double> mappedIndexes = [];

        for(double k = start-1; k < start + length -1; k++)
        {
            mappedIndexes.Add(MapPasswordIndexToSeedIndex(k, pageSize-1, stringLength-1));
        }

        StringBuilder result = new StringBuilder("");

        foreach(double index in mappedIndexes)
        {
            result.Append(seed[(int)index]);
        }

        Console.WriteLine(result.ToString());
       
    }
    

    public static double MapPasswordIndexToSeedIndex(double currentIndex, double pageSize, double endOfPageIndex)
    {
        while(currentIndex >= seed.Length)
        {
            (pageSize, endOfPageIndex) = FindPageForIndex(currentIndex, pageSize, endOfPageIndex);
            currentIndex = GetSourceIndex(currentIndex, endOfPageIndex-pageSize+1, pageSize-1, pageSize);
        }

        return currentIndex;
    }

    public static (double, double) FindPageForIndex(double currentIndex, double pageSize, double endOfPageIndex)
    {
        while(endOfPageIndex - pageSize >= currentIndex)
        {
            endOfPageIndex-=pageSize;
            pageSize-=1;
        }

        return (pageSize, endOfPageIndex);
    }

    public static double GetSourceIndex(double currentIndex, double currentPageStartIndex, double sourcePageStartIndex, double pageSize)
    {
        double offset = currentIndex - currentPageStartIndex;
        return sourcePageStartIndex + pageSize - offset -1;
    }
}
