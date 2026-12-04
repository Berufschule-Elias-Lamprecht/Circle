namespace Circle;

public class Circle : Base2DObjects
{
    public double Radius 
    { 
        get => _radius;
        set
        {
            Circumference = 2 * Math.PI * value;
            Area = Math.Pow(value, 2) * Math.PI;
            _radius = value;
        }
    }
    private double _radius;
    public double Diameter { get => 2 * Radius; }
}