namespace Circle;

public class Rectangle : Base2DObjects
{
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
    private double _length;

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
    private double _width;
    
    private void UpdateArea()
    {
        Area = Length * Width;
    }
    
    private void UpdateCircumference()
    {
        Circumference = 2 * (Length + Width);
    }
}