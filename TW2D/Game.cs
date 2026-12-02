using System;
using System.Collections.Generic;
using System.Windows.Shapes;
using System.Linq;
using System.Text;
using System.Windows.Media;
using System.Threading.Tasks;
using System.Windows;

namespace TW2D
{
    public class Game
    {
        public Tank Tank1 { get; set; }
        public Tank Tank2 { get; set; }
        public Tank CurrentTank { get; private set; }
        public Game()
        {
            Tank1 = new Tank(new Point(50, 100), 5, 100, Brushes.DodgerBlue, "Tank1");
            Tank2 = new Tank(new Point(850, 100), 5, 100, Brushes.IndianRed, "Tank2", facesLeft: true);
            CurrentTank = Tank1;
        }
        public void SetCurrentTank()
        {
            if(CurrentTank == Tank1)
            {
                CurrentTank = Tank2;
            }
            else
            {
                CurrentTank = Tank1;
            }
        }
        public Tank GetAnotherTank()
        {
            if (CurrentTank == Tank1)
                return Tank2;
            return Tank1;
        }
    }
    public class Tank
    {
        public Point Location { get; set; }
        public int HitPoints { get; set; }
        public EllipseGeometry Body { get; set; }
        public Path Model { get; set; }
        public int Fuel { get; set; }
        public Tank(Point location, int hp, int fuel, Brush brushes, string name, bool facesLeft = false)
        {
            Location = location;
            HitPoints = hp;
            Fuel = fuel;
            Body = new EllipseGeometry() { Center = location, RadiusX = 20, RadiusY = 20};
            var path = new Path();
            path.Data = Body;
            path.Fill = CreateTankFill(brushes, facesLeft);
            path.Stroke = Brushes.Black;
            path.StrokeThickness = 1;
            path.Name = name;
            Model = path;
        }

        private static DrawingBrush CreateTankFill(Brush teamColor, bool facesLeft)
        {
            var bounds = new Rect(0, 0, 40, 40);
            var drawing = new DrawingGroup();
            drawing.Children.Add(new GeometryDrawing(Brushes.DarkSlateGray, null, new RectangleGeometry(bounds)));

            var outline = new Pen(Brushes.Black, 1);
            var track = new RectangleGeometry(new Rect(6, 20, 28, 10), 5, 5);
            drawing.Children.Add(new GeometryDrawing(Brushes.DarkSlateBlue, outline, track));

            var wheels = new GeometryGroup();
            for (int x = 11; x <= 29; x += 6)
            {
                wheels.Children.Add(new EllipseGeometry(new Point(x, 25), 2.4, 2.4));
            }
            drawing.Children.Add(new GeometryDrawing(Brushes.Silver, null, wheels));

            var hull = Geometry.Parse("M 7,20 L 11,16 H 29 L 33,19 L 30,22 H 10 Z");
            drawing.Children.Add(new GeometryDrawing(teamColor, outline, hull));

            var barrel = new RectangleGeometry(new Rect(22, 12, 12, 3), 1, 1);
            drawing.Children.Add(new GeometryDrawing(Brushes.LightGray, outline, barrel));

            var turret = Geometry.Parse("M 13,16 L 15,10 H 23 L 27,13 L 25,16 Z");
            drawing.Children.Add(new GeometryDrawing(teamColor, outline, turret));

            // The ellipse uses this drawing as its fill, so the artwork follows its center and stays inside it.
            var fill = new DrawingBrush(drawing)
            {
                Viewbox = bounds,
                ViewboxUnits = BrushMappingMode.Absolute
            };
            if (facesLeft)
            {
                fill.RelativeTransform = new ScaleTransform(-1, 1, 0.5, 0.5);
            }
            return fill;
        }
    }
    public class Bullet
    {
        
        public EllipseGeometry HitBox { get; set; }
        public Bullet(Point location)
        {
            HitBox = new EllipseGeometry() { Center = location, RadiusX = 30, RadiusY = 30 };
        }
    }
    public class Trajectory
    {
        public PathFigure Figure = new PathFigure();       
        public BezierSegment Bezier = new BezierSegment();
        public PathGeometry PathGeom = new PathGeometry();       
        public Path Model = new Path();

        public Trajectory(Tank tank)
        {
            var x = tank.Body.Center.X;
            var y = tank.Body.Center.Y - 20;
            Figure.IsClosed = false;
            Figure.StartPoint = new Point(x, y);
            Bezier.Point1 = new Point(x, y);
            Bezier.Point2 = new Point(x, y);
            Bezier.Point3 = new Point(x, 450);
            Figure.Segments.Add(Bezier);
            PathGeom.Figures.Add(Figure);
            Model.Stroke = Brushes.White;
            Model.StrokeThickness = 3;
            Model.Data = PathGeom;
        }
        public void SetDefaultTrajectory(Tank tank)
        {
            var x = tank.Body.Center.X;
            var y = tank.Body.Center.Y - 20;
            Figure.StartPoint = new Point(x, y);
            Bezier.Point1 = new Point(x, y);
            Bezier.Point2 = new Point(x, y);
            Bezier.Point3 = new Point(x, 450);
        }
        public void ChangeTrajectory(Tank tank, int xAdd, int yAdd)
        {
            var x = tank.Body.Center.X;
            var y = tank.Body.Center.Y - 20;
            Figure.StartPoint = new Point(x, y);
            Bezier.Point3 = new Point(Bezier.Point3.X + xAdd, 449);
            Bezier.Point1 = new Point(Math.Abs(Bezier.Point3.X + x) / 2, Bezier.Point1.Y + yAdd);
            Bezier.Point2 = new Point(Math.Abs(Bezier.Point3.X + x) / 2, Bezier.Point2.Y + yAdd);
            
        }
    }
}
