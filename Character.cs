using System; 

namespace Aquarium{
    public class Character{
        private List<string> Shapes{set; get;}
        private int ShapeIndex{set; get;}
        public string CurrentShape{ 
            get{
                return Shapes[ShapeIndex];
            }
        }
        public int X {get; set;}
        public int Y {get; set;}

        public Character(List<string> shapes, int x, int y = 0){
            Shapes = shapes;
            X = x;
            Y = y;
            var rnd = new Random();
            ShapeIndex = rnd.Next(ShapeIndex + 1);
        }

        public void switchShape(){
            ShapeIndex = (ShapeIndex + 1) % Shapes.Count();
        }
    }
}