namespace Module1Review;

public abstract class Shapes
{
    public string Type {get; set;}
    public string Color {get; set;}
    public int Sides {get; set;}
    public int Measurement {get; set;}
    public int Measurement2 {get; set;}

    public abstract double GetArea();
    
    public abstract double GetSetArea();


}