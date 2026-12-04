namespace Circle;

public abstract class Base3DObjects
{
    public double Volume => CalculateVolume();

    public double SurfaceArea => CalculateSurfaceArea();

    public double Height { get; set; }

    protected abstract double CalculateVolume();
    protected abstract double CalculateSurfaceArea();
}