namespace Circle;

public class Circle : Base2DObjects
{
    private double _radius;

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

    public double Diameter => 2 * Radius;
}