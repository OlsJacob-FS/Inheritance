namespace Inheritance;

public class AreaCalculator : Circle
{
    protected double area;

    public void CalculateArea()
    {
        area = Math.PI * radius * radius;
    }

    public double GetArea()
    {
        return area;
    }
}
