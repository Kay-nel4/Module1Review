namespace Module1Review;

public class Square : Shapes
{
    public string Type { get; set; } = "Square";
    public string Color { get; set; } = "Green";
    
    public int Sides { get; set; } = 4;
    
    
    public static Square square1 = new Square()
    {
        Type = "Square", 
        Color = "Green", 
        Sides = 4,
    };
    
    public override double GetArea()
    {
        Console.WriteLine("Please enter the length of one side of the square.");
        var side = double.Parse(Console.ReadLine());
        Console.WriteLine($"The area of your square is { side * side}.");
        return side * side;
    }

    public override double GetSetArea()
    {
        var side2 = Measurement;
        return side2 * side2;
    }
}