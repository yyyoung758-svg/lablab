namespace TriangleLib
{
    public class Triangle
    {
 
        private double x1, y1, x2, y2, x3, y3;

        public double X1 => x1;
        public double Y1 => y1;

      
        public Triangle()
        {
            x1 = y1 = x2 = y2 = x3 = y3 = 0;
        }

        public Triangle(double x1, double y1, double x2, double y2, double x3, double y3)
        {
            this.x1 = x1;
            this.y1 = y1;
            this.x2 = x2;
            this.y2 = y2;
            this.x3 = x3;
            this.y3 = y3;
        }

    
        public Triangle(Triangle other)
        {
            x1 = other.x1;
            y1 = other.y1;
            x2 = other.x2;
            y2 = other.y2;
            x3 = other.x3;
            y3 = other.y3;
        }

        ~Triangle() { }

        private double Distance(double xA, double yA, double xB, double yB)
        {
            return System.Math.Sqrt(System.Math.Pow(xB - xA, 2) + System.Math.Pow(yB - yA, 2));
        }

        public double GetPerimeter()
        {
            double a = Distance(x1, y1, x2, y2);
            double b = Distance(x2, y2, x3, y3);
            double c = Distance(x3, y3, x1, y1);

            return a + b + c;
        }

        public double GetArea()
        {
            double a = Distance(x1, y1, x2, y2);
            double b = Distance(x2, y2, x3, y3);
            double c = Distance(x3, y3, x1, y1);

            double p = (a + b + c) / 2;

            return System.Math.Sqrt(p * (p - a) * (p - b) * (p - c));
        }

        public string GetInfo()
        {
            return $"A({x1},{y1}), B({x2},{y2}), C({x3},{y3})";
        }
    }
}