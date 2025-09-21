namespace Module1Review;

public class Rectangle  : Shapes
{
    public string Type { get; set; } = "Rectangle";

    public string Color { get; set; } = "Yellow";


    public int Sides { get; set; } = 4;
    
    public static Rectangle rectangle1 = new Rectangle()
    {
        Type = "Rectangle", 
        Color = "Yellow", 
        Sides = 4,
    };
    
    public override double GetArea()
    {
        Console.WriteLine("Please enter the Length of your rectangle?");
        var length = double.Parse(Console.ReadLine());
        Console.WriteLine("Thanks and now the width of your rectangle?");
        var width = double.Parse(Console.ReadLine());
        Console.WriteLine($"The area of your rectangle is {length * width}.");
        return length * width;
        
    }

    public override double GetSetArea()
    {
        var area3 = Measurement * Measurement2;
        return area3;
    }
}