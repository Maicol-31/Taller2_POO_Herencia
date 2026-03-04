using System;

namespace GeometricFigures.Backend
{
    public class Circle : GeometricFigure
    {
        private double _r;
        public double R => _r;

        public Circle(string name, double r) : base(name)
        {
            _r = ValidateR(r);
        }

        private double ValidateR(double r)
        {
            if (r <= 0) throw new ArgumentException("El radio debe ser mayor a 0");
            return r;
        }

        public override double GetArea() => Math.PI * Math.Pow(R, 2);
        public override double GetPerimiter() => 2 * Math.PI * R;
    }

    public class Square : GeometricFigure
    {
        private double _a;
        public double A => _a;

        public Square(string name, double a) : base(name)
        {
            _a = ValidateA(a);
        }

        private double ValidateA(double a)
        {
            if (a <= 0) throw new ArgumentException("El lado debe ser mayor a 0");
            return a;
        }

        public override double GetArea() => Math.Pow(A, 2);
        public override double GetPerimiter() => 4 * A;
    }

    public class Rhombus : Square
    {
        private double _d1;
        private double _d2;

        public double D1 => _d1;
        public double D2 => _d2;

        public Rhombus(string name, double a, double d1, double d2) : base(name, a)
        {
            _d1 = ValidateD1(d1);
            _d2 = ValidateD2(d2);
        }

        private double ValidateD1(double d) => d <= 0 ? throw new ArgumentException() : d;
        private double ValidateD2(double d) => d <= 0 ? throw new ArgumentException() : d;

        public override double GetArea() => (D1 * D2) / 2;
    }

    public class Kite : Rhombus
    {
        private double _b;
        public double B => _b;

        public Kite(string name, double a, double d1, double d2, double b) : base(name, a, d1, d2)
        {
            _b = ValidateB(b);
        }

        private double ValidateB(double b) => b <= 0 ? throw new ArgumentException() : b;

        public override double GetPerimiter() => 2 * (A + B);
    }

    public class Rectangle : Square
    {
        private double _b;
        public double B => _b;

        public Rectangle(string name, double a, double b) : base(name, a)
        {
            _b = ValidateB(b);
        }

        private double ValidateB(double b) => b <= 0 ? throw new ArgumentException() : b;

        public override double GetArea() => A * B;
        public override double GetPerimiter() => 2 * (A + B);
    }

    public class Parallelogram : Rectangle
    {
        private double _h;
        public double H => _h;

        public Parallelogram(string name, double a, double b, double h) : base(name, a, b)
        {
            _h = ValidateH(h);
        }

        private double ValidateH(double h) => h <= 0 ? throw new ArgumentException() : h;

        public override double GetArea() => B * H;
    }

    public class Triangle : Rectangle
    {
        private double _c;
        private double _h;

        public double C => _c;
        public double H => _h;

        public Triangle(string name, double a, double b, double c, double h) : base(name, a, b)
        {
            _c = ValidateC(c);
            _h = ValidateH(h);
        }

        private double ValidateC(double c) => c <= 0 ? throw new ArgumentException() : c;
        private double ValidateH(double h) => h <= 0 ? throw new ArgumentException() : h;

        public override double GetArea() => (B * H) / 2;
        public override double GetPerimiter() => A + B + C;
    }

    public class Trapeze : Triangle
    {
        private double _d;
        public double D => _d;

        public Trapeze(string name, double a, double b, double c, double d, double h) : base(name, a, b, c, h)
        {
            _d = ValidateD(d);
        }

        private double ValidateD(double d) => d <= 0 ? throw new ArgumentException() : d;

        public override double GetArea() => ((B + D) * H) / 2;
        public override double GetPerimiter() => A + B + C + D;
    }
}