namespace Circle;

public class Cylinder : Base3DObjects
{
    public double Radius { get; set; }

    public double Diameter => 2 * Radius;

    protected override double CalculateVolume()
    {
        return Math.PI * Radius * Radius * Height;
    }

    protected override double CalculateSurfaceArea()
    {
        return 2 * Math.PI * Radius * (Radius + Height);
    }
}