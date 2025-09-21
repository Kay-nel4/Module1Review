namespace Module1Review;

public class Triangle : Shapes
{
    public string Type { get; set; } = "Triangle";

    public string Color { get; set; } = "Blue";

    public int Sides { get; set; } = 3;
    
    public static Triangle triangle1 = new Triangle()
    {
        Type = "Triangle", 
        Color = "Blue", 
        Sides = 3
    };
    
    
    public override double GetArea()
    {
       Console.WriteLine("Please enter the base of your triangle.");
       var measure1 = double.Parse(Console.ReadLine());
       Console.WriteLine("Please enter the height of your triangle.");
       var measure2 = double.Parse(Console.ReadLine());
       Console.WriteLine($"The area of your Triangle is {(measure1 * measure2)/ 2}.");
       return (measure1 * measure2) / 2;
    }

    public override double GetSetArea()
    {
        var area = Measurement * Measurement2 / 2;
        return area;
    }
}