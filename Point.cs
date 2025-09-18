using System;

namespace ExamTasks
{
    public struct Point
    {
        int X;
        int Y;

       public Point(int x, int y)
        {
            X = x;
            Y = y;
        }

        public double DistanceTo( Point p)
        {
            return Math.Sqrt(p.X * p.X + p.Y * p.Y);
        }
    }
}