using System.Diagnostics.Metrics;

namespace Module1Review;

class Program
{
    static void Main(string[] args)
    {
        //Circle.AreaOfACircle(34);
       /* double parsedDiameter;
        while (!Circle.AreaOfACircle(out parsedDiameter))
        {
            if (parsedDiameter < 0)
            {
                Console.WriteLine("Diameter must be greater than or equal to 0");
            }

        }
        Console.WriteLine($"You entered a diameter of: {parsedDiameter}.");*/
       Console.WriteLine($"Thanks for using the Area Calculator, which shape would you like to calculate?\nPlease choose one Circle, Triangle, Square, Rectangle.\nIf you would like to see standard shape sizes\nfor all of these shapes just type All.");
       var answer = Console.ReadLine();

       if (answer == "Circle")
       {
                Circle circle1 = new Circle();
                Console.WriteLine($"This is a {circle1.Color} {circle1.Type} with {circle1.Sides} sides!");
                Circle.circle1.GetArea();  
       }
       else if (answer == "Triangle")
       {
           Triangle triangle1 = new Triangle();
           Console.WriteLine($"This is a {triangle1.Color} {triangle1.Type} with {triangle1.Sides} sides!"); 
           Triangle.triangle1.GetArea();
       }
       else if (answer == "Square")
       {
           Square square1 = new Square();
           Console.WriteLine($"This is a {square1.Color} {square1.Type} with {square1.Sides} sides!");
           Square.square1.GetArea();
       }
       else if (answer == "Rectangle")
       {
           Rectangle rectangle1 = new Rectangle();
           Console.WriteLine($"This is a {rectangle1.Color} {rectangle1.Type} with {rectangle1.Sides} sides!");
           Rectangle.rectangle1.GetArea();
       }
       else if (answer == "All")
       {
           Shapes circle2 = new Circle()
           {
               Type = "Circle",
               Sides = 0,
               Color = "Red",
               Measurement = 5,
           };
           double radius = circle2.GetSetArea();
           Console.WriteLine($"The area of the standard circle is {radius}");

           Shapes triangle2 = new Triangle()
           {
               Type = "Triangle",
               Sides = 3,
               Color = "Green",
               Measurement = 4,
               Measurement2 = 7,
           };
           double area = triangle2.GetSetArea();
           Console.WriteLine($"The area of the standard triangle is {area}");

           Shapes square2 = new Square()
           {
               Type = "Square",
               Sides = 2,
               Color = "Blue",
               Measurement = 5,
           };
           double area2 = square2.GetSetArea();
           Console.WriteLine($"The area of the standard square is {area2}");

           Shapes rectangle2 = new Rectangle()
           {
               Type = "Rectangle",
               Sides = 4,
               Color = "Green",
               Measurement = 7,
               Measurement2 = 9,
           };
           double area3 = rectangle2.GetSetArea();
           Console.WriteLine($"The area of the standard rectangle is {area3}");

           var shapes = new List<Shapes>() { circle2, triangle2, square2, rectangle2 };
       }










    }
}
//Create  classes for each shape that will inherit color, type, and amount of sides