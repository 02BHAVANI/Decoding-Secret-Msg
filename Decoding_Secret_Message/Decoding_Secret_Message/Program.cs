using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

public class SecretMessageDecoder
{
    public static async Task DecodeSecretMessage(string url)
    {
        Console.OutputEncoding = Encoding.UTF8;

        using var client = new HttpClient();
        string htmlContent;
        try
        {
            htmlContent = await client.GetStringAsync(url);
        }
        catch (HttpRequestException e)
        {
            Console.WriteLine($"Error fetching URL: {e.Message}");
            return;
        }

        string cleanText = Regex.Replace(htmlContent, "<[^>]+>", "\n");
        cleanText = System.Net.WebUtility.HtmlDecode(cleanText);

        var allLines = cleanText.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                                .Select(line => line.Trim())
                                .Where(line => !string.IsNullOrEmpty(line))
                                .ToList();

        var positions = new List<(char character, int x, int y)>();
        for (int i = 0; i <= allLines.Count - 3; i++)
        {
            string line1 = allLines[i];
            string line2 = allLines[i + 1];
            string line3 = allLines[i + 2];

            if (int.TryParse(line1, out int x) && (line2 == "█" || line2 == "░") && int.TryParse(line3, out int y))
            {
                char ch = line2[0];
                positions.Add((ch, x, y));
                i += 2;
            }
        }

        if (positions.Count == 0)
        {
            Console.WriteLine("No valid grid data was found. The document format might be different than expected.");
            return;
        }

        int maxX = positions.Max(p => p.x);
        int maxY = positions.Max(p => p.y);
        char[,] grid = new char[maxY + 1, maxX + 1];

        for (int row = 0; row <= maxY; row++)
            for (int col = 0; col <= maxX; col++)
                grid[row, col] = ' ';

        foreach (var (ch, x, y) in positions)
        {
            grid[y, x] = ch;
        }

        Console.WriteLine("--- Secret Message ---");
        for (int row = 0; row <= maxY; row++)
        {
            var lineBuilder = new StringBuilder();
            for (int col = 0; col <= maxX; col++)
            {
                lineBuilder.Append(grid[row, col]);
            }
            Console.WriteLine(lineBuilder.ToString().TrimEnd());
        }
        Console.WriteLine("----------------------");
    }

    public static async Task Main(string[] args)
    {
        string testUrl = "https://docs.google.com/document/d/e/2PACX-1vTER-wL5E8YC9pxDx43gk8eIds59GtUUk4nJo_ZWagbnrH0NFvMXIw6VWFLpf5tWTZIT9P9oLIoFJ6A/pub";
        await DecodeSecretMessage(testUrl);
    }
}
