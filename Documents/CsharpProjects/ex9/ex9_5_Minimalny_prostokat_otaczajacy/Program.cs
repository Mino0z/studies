using System;
using System.Collections.Generic;
using System.Linq;
namespace ex9_5_Minimalny_prostokat_otaczajacy {
interface IFigura {
    Prostokat GetBoundingRectangle();
}

class Punkt : IFigura {
        public double x1Point { get; set; }
        public double y1Point { get; set; }
        public Punkt(double x1Point, double y1Point) 
        {
            this.x1Point = x1Point;
            this.y1Point = y1Point;
        }
        public Prostokat GetBoundingRectangle() {
            return new Prostokat(x1Point, y1Point, x1Point, y1Point);
        }
    }
    class Kolo : IFigura {
        public double x1Point { get; set; }
        public double y1Point { get; set; }
        public double radius { get; set; }

        public Kolo(double x1Point, double y1Point, double radius) 
        {
            this.x1Point = x1Point;
            this.y1Point = y1Point;
            this.radius = radius;
        }
        public Prostokat GetBoundingRectangle() {
            return new Prostokat(x1Point - radius, y1Point - radius, x1Point + radius, y1Point + radius);
        }
    }
    class Odcinek: IFigura {
        public double x1Point { get; set; }
        public double y1Point { get; set; }
        public double x2Point { get; set; }
        public double y2Point { get; set; }
        public Odcinek(double x1Point, double y1Point, double x2Point, double y2Point) {
            this.x1Point = x1Point;
            this.y1Point = y1Point;
            this.x2Point = x2Point;
            this.y2Point = y2Point;
        }
        public Prostokat GetBoundingRectangle() {
            return new Prostokat(Math.Min(x1Point, x2Point), Math.Min(y1Point, y2Point), Math.Max(x1Point, x2Point), Math.Max(y1Point, y2Point));
        }
    }
    class Prostokat: IFigura {
        public double x1Point { get; set; }
        public double y1Point { get; set; }
        public double x2Point { get; set; }
        public double y2Point { get; set; }
        public Prostokat(double x1Point, double y1Point, double x2Point, double y2Point) {
            this.x1Point = x1Point;
            this.y1Point = y1Point;
            this.x2Point = x2Point;
            this.y2Point = y2Point;
        }
        public Prostokat GetBoundingRectangle() {
            return this;
        }
}
class Program  {
    public static Prostokat MinimumBoundingRectangle(IList<IFigura> listaFigur) {
        double x1Point = double.MaxValue;
        double y1Point = double.MaxValue;
        double x2Point = double.MinValue;
        double y2Point = double.MinValue;
        foreach(var figura in listaFigur) {
            Prostokat mbr = figura.GetBoundingRectangle();
            x1Point = Math.Min(x1Point, mbr.x1Point);
            y1Point = Math.Min(y1Point, mbr.y1Point);
            x2Point = Math.Max(x2Point, mbr.x2Point);
            y2Point = Math.Max(y2Point, mbr.y2Point);
        }
        return new Prostokat(x1Point, y1Point, x2Point, y2Point);
    }
    public static void Main() {
        int numberOfTestCases = int.Parse(Console.ReadLine());
        
        for(int i = 0; i < numberOfTestCases; i++) {
            int numberOfFigures = int.Parse(Console.ReadLine());
            var listaFigur = new List<IFigura>();
            for(int j = 0; j < numberOfFigures; j++) {
                string[] figura = Console.ReadLine().Split(" ");
                if(figura[0] == "p") {
                    listaFigur.Add(new Punkt(double.Parse(figura[1]), double.Parse(figura[2])));
                } else if(figura[0] == "c") {
                    listaFigur.Add(new Kolo(double.Parse(figura[1]), double.Parse(figura[2]), double.Parse(figura[3])));
                } else if(figura[0] == "l") {
                    listaFigur.Add(new Odcinek(double.Parse(figura[1]), double.Parse(figura[2]), double.Parse(figura[3]), double.Parse(figura[4])));
                }
            }
            
        }
        for(int i = 0; i < numberOfTestCases - 1; i++) {
            Prostokat mbr = MinimumBoundingRectangle(listaFigur);
            Console.WriteLine($"{mbr.x1Point} {mbr.y1Point} {mbr.x2Point} {mbr.y2Point}");
        }

    }
    }
    
  

}
