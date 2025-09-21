using System.Reflection.Metadata.Ecma335;

namespace Module1Review;

public class Circle : Shapes
{
    /*public static double AreaOfACircle(double radius)
    {
        
        /*Console.WriteLine("Please type the diameter of your circle.");
        var answer = Console.ReadLine();
        if (double.TryParse(answer, out double diameter))
        {
            return true;
        }
                
        Console.WriteLine("Invalid input, please enter a number."); 
        return false;*/
    public string Type { get; set; } = "Circle";
    public string Color { get; set; } = "Red";
    public int Sides { get; set; } = 0;
    
    public double Measurement {get; set;} 
    
    public static Circle circle1 = new Circle()
    {
        Type = "Circle", 
        Color = "Red", 
        Sides = 0,
    };
    
    
    
    public override double GetArea()
    {
        Console.WriteLine("Please enter the radius of your circle.");
        var radius = double.Parse(Console.ReadLine());
        Console.WriteLine($"Your area is {Math.PI * Math.Pow(radius, 2)}.");
        return Math.PI * Math.Pow(radius, 2);
    }

    public override double GetSetArea()
    {
        var radius = Measurement;
        return Math.PI * Math.Pow(radius, 2);
    }
}

