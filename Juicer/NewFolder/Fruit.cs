namespace Juicer.NewFolder
{
    public enum Color
    {
        Red,
        Green,
        Yellow
    }
    public class Fruit
    {
        protected Color _color;
        protected double _volume;


        public Fruit(Color color, double volume)
        {
            _color = color;
            _volume = volume;
        }

        public Color Color => _color;
        public double Volume => _volume;
    }
}
