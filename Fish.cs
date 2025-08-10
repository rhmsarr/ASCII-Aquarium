namespace Aquarium{
    class Fish:Character{
        public int Speed { get; set; }

        public Fish(List<string> shapes, int x, int y, int speed)
            : base(shapes, x, y)
        {
            Speed = speed;
        }
    }

}