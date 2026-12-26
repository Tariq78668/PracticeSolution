using PracticeSolution;

Console.WriteLine("Hello World!");
Console.WriteLine("First Code on this Pc");

int rows = ReadRowCount();
Print(StarPatterns.LeftTriangle(rows));
Console.WriteLine();
Print(StarPatterns.InvertedLeftTriangle(rows));
Console.WriteLine();

Print(StarPatterns.Parallelogram(ReadRowCount()));
Console.WriteLine();

Print(StarPatterns.Diamond(ReadRowCount()));

Print(StarPatterns.LeftArrow(ReadRowCount()));

Console.WriteLine("Added through Git Test");

static void Print(IEnumerable<string> lines)
{
    foreach (string line in lines)
    {
        Console.WriteLine(line);
    }
}

// Keeps asking until it gets a whole number, instead of crashing on a typo.
static int ReadRowCount()
{
    while (true)
    {
        Console.WriteLine("Enter number of rows");
        string? input = Console.ReadLine();

        if (input is null)
        {
            // Input was closed (for example a finished pipe), so asking again would loop forever.
            return 0;
        }

        if (int.TryParse(input, out int rows) && rows >= 0)
        {
            return rows;
        }

        Console.WriteLine("Please enter a whole number, 0 or higher.");
    }
}
