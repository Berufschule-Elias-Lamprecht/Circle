namespace Circle;

public class Rectangle : Base2DObjects
{
    private double _length;
    private double _width;

    public double Length
    {
        get => _length;
        set
        {
            UpdateArea();
            UpdateCircumference();
            _length = value;
        }
    }

    public double Width
    {
        get => _width;
        set
        {
            UpdateArea();
            UpdateCircumference();
            _width = value;
        }
    }

    private void UpdateArea()
    {
        Area = Length * Width;
    }

    private void UpdateCircumference()
    {
        Circumference = 2 * (Length + Width);
    }
}