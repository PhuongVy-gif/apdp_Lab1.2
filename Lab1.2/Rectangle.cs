namespace Lab1._2
{
    public class Rectangle : Figure
    {
        public double Width { get; }
        public double Height { get; }

        public Rectangle(double width, double height)
        {
            Width = width;
            Height = height;
        }

        // The area of a rectangle: width * height
        public override double Area()
        {
            return Width * Height;
        }
    }
}