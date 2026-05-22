using SkiaSharp;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            if (args.Length != 1)
            {
                Console.WriteLine("Invalid number of arguments. Usage: dotnet run -- <path-to-image>");
                return;
            }

            string imagePath = args[0];

            Console.WriteLine(CountVerticalLines(imagePath));
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    static int CountVerticalLines(string imagePath)
    {
        using var bitmap = SKBitmap.Decode(imagePath);

        int width = bitmap.Width;
        int height = bitmap.Height;

        // Each index represents whether that image column contains black pixels
        bool[] blackColumns = new bool[width];

        // Detect columns that contain black pixels
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                SKColor pixel = bitmap.GetPixel(x, y);

                int brightness = (pixel.Red + pixel.Green + pixel.Blue) / 3;

                // Use a threshold instead of exact black to handle JPG compression artifacts
                if (brightness < 50)
                {
                    blackColumns[x] = true;
                    break;
                }
            }
        }

        int lineCount = 0;
        bool inLine = false;

        // Consecutive black columns are treated as a single vertical line
        for (int x = 0; x < width; x++)
        {
            if (blackColumns[x])
            {
                if (!inLine)
                {
                    lineCount++;
                    inLine = true;
                }
            }
            else
            {
                inLine = false;
            }
        }
        return lineCount;
    }
}