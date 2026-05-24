using System;

namespace FiguresOperators
{
    class Square
    {
        public int A { get; set; }

        public Square()
        {
            A = 0;
        }

        public Square(int a)
        {
            A = a >= 0 ? a : 0;
        }

        public override string ToString()
        {
            return $"Square: A = {A}";
        }

        public static Square operator ++(Square s)
        {
            return new Square(s.A + 1);
        }

        public static Square operator --(Square s)
        {
            return new Square(s.A > 0 ? s.A - 1 : 0);
        }

        public static Square operator +(Square s1, Square s2)
        {
            return new Square(s1.A + s2.A);
        }

        public static Square operator -(Square s1, Square s2)
        {
            return new Square(Math.Max(0, s1.A - s2.A));
        }

        public static Square operator *(Square s1, Square s2)
        {
            return new Square(s1.A * s2.A);
        }

        public static Square operator /(Square s1, Square s2)
        {
            if (s2.A == 0)
                throw new DivideByZeroException();

            return new Square(s1.A / s2.A);
        }

        public static bool operator >(Square s1, Square s2)
        {
            return s1.A > s2.A;
        }

        public static bool operator <(Square s1, Square s2)
        {
            return s1.A < s2.A;
        }

        public static bool operator >=(Square s1, Square s2)
        {
            return s1.A >= s2.A;
        }

        public static bool operator <=(Square s1, Square s2)
        {
            return s1.A <= s2.A;
        }

        public static bool operator ==(Square s1, Square s2)
        {
            return s1.A == s2.A;
        }

        public static bool operator !=(Square s1, Square s2)
        {
            return s1.A != s2.A;
        }

        public override bool Equals(object obj)
        {
            if (obj is Square s)
                return A == s.A;

            return false;
        }

        public override int GetHashCode()
        {
            return A.GetHashCode();
        }

        public static bool operator true(Square s)
        {
            return s.A != 0;
        }

        public static bool operator false(Square s)
        {
            return s.A == 0;
        }

        public static implicit operator Rectangle(Square s)
        {
            return new Rectangle(s.A, s.A);
        }

        public static implicit operator int(Square s)
        {
            return s.A;
        }
    }

    class Rectangle
    {
        public int A { get; set; }
        public int B { get; set; }

        public Rectangle()
        {
            A = 0;
            B = 0;
        }

        public Rectangle(int a, int b)
        {
            A = a >= 0 ? a : 0;
            B = b >= 0 ? b : 0;
        }

        public override string ToString()
        {
            return $"Rectangle: A = {A}, B = {B}";
        }

        public static Rectangle operator ++(Rectangle r)
        {
            return new Rectangle(r.A + 1, r.B + 1);
        }

        public static Rectangle operator --(Rectangle r)
        {
            return new Rectangle(
                r.A > 0 ? r.A - 1 : 0,
                r.B > 0 ? r.B - 1 : 0
            );
        }

        public static Rectangle operator +(Rectangle r1, Rectangle r2)
        {
            return new Rectangle(r1.A + r2.A, r1.B + r2.B);
        }

        public static Rectangle operator -(Rectangle r1, Rectangle r2)
        {
            return new Rectangle(
                Math.Max(0, r1.A - r2.A),
                Math.Max(0, r1.B - r2.B)
            );
        }

        public static Rectangle operator *(Rectangle r1, Rectangle r2)
        {
            return new Rectangle(r1.A * r2.A, r1.B * r2.B);
        }

        public static Rectangle operator /(Rectangle r1, Rectangle r2)
        {
            if (r2.A == 0 || r2.B == 0)
                throw new DivideByZeroException();

            return new Rectangle(r1.A / r2.A, r1.B / r2.B);
        }

        public static bool operator >(Rectangle r1, Rectangle r2)
        {
            return r1.A > r2.A && r1.B > r2.B;
        }

        public static bool operator <(Rectangle r1, Rectangle r2)
        {
            return r1.A < r2.A && r1.B < r2.B;
        }

        public static bool operator >=(Rectangle r1, Rectangle r2)
        {
            return r1.A >= r2.A && r1.B >= r2.B;
        }

        public static bool operator <=(Rectangle r1, Rectangle r2)
        {
            return r1.A <= r2.A && r1.B <= r2.B;
        }

        public static bool operator ==(Rectangle r1, Rectangle r2)
        {
            return r1.A == r2.A && r1.B == r2.B;
        }

        public static bool operator !=(Rectangle r1, Rectangle r2)
        {
            return !(r1 == r2);
        }

        public override bool Equals(object obj)
        {
            if (obj is Rectangle r)
                return A == r.A && B == r.B;

            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(A, B);
        }

        public static bool operator true(Rectangle r)
        {
            return r.A != 0 && r.B != 0;
        }

        public static bool operator false(Rectangle r)
        {
            return r.A == 0 || r.B == 0;
        }

        public static explicit operator Square(Rectangle r)
        {
            return new Square(Math.Min(r.A, r.B));
        }

        public static explicit operator int(Rectangle r)
        {
            return r.A * r.B;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Square s1 = new Square(5);
            Square s2 = new Square(3);

            Console.WriteLine(s1);
            Console.WriteLine(s2);

            Square s3 = s1 + s2;
            Console.WriteLine("s1 + s2 = " + s3);

            s1++;
            Console.WriteLine("s1++ = " + s1);

            Console.WriteLine($"s1 > s2 : {s1 > s2}");

            if (s1)
                Console.WriteLine("s1 існує");

            Rectangle r1 = new Rectangle(4, 6);
            Rectangle r2 = new Rectangle(2, 3);

            Console.WriteLine(r1);
            Console.WriteLine(r2);

            Rectangle r3 = r1 * r2;
            Console.WriteLine("r1 * r2 = " + r3);

            Rectangle rect = s1;
            Console.WriteLine("Square -> Rectangle: " + rect);

            Square sq = (Square)r1;
            Console.WriteLine("Rectangle -> Square: " + sq);

            int side = s1;
            Console.WriteLine("Square -> int: " + side);

            int area = (int)r1;
            Console.WriteLine("Rectangle -> int площа: " + area);
        }
    }
}