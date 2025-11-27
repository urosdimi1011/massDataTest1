namespace Juicer.NewFolder
{
    public class JuicerException : Exception
    {
        public JuicerException(string message) : base(message) { }
    }

    public class ContainerFullException : JuicerException
    {
        public ContainerFullException(string message) : base(message) { }
    }

    public class EmptyContainerException : JuicerException
    {
        public EmptyContainerException(string message) : base(message) { }
    }
    public class RottenFruitException : Exception
    {
        public RottenFruitException(string message) : base(message) { }
    }

    public interface IFruitContainer
    {
        void addFruit(Fruit fruit);
        int GetFruitCount();
        double GetRemainingSpace();
    }

    public class FruitContainer : IFruitContainer
    {
        private double _capacity;
        private List<Fruit> _fruits;
        private double _currentVolume;

        public FruitContainer(double capacity)
        {
            _capacity = capacity;
            _fruits = new List<Fruit>();
            _currentVolume = 0.0;
        }

        public void addFruit(Fruit fruit)
        {

            if(_currentVolume + fruit.Volume > _capacity)
            {
                throw new ContainerFullException(
                           $"Kontejner za voće je pun! Preostalo: {GetRemainingSpace():F2}L, " +
                           $"potrebno: {fruit.Volume:F2}L"
                       );
            }

            _fruits.Add(fruit);
            _currentVolume += fruit.Volume;
        }

        public int GetFruitCount()
        {
            return _fruits.Count;
        }
        public double GetRemainingSpace()
        {
            return _capacity - _currentVolume;
        }
        public int getNumOfFruit()
        {
            return _fruits.Count;
        }

        public Fruit RemoveFruit()
        {
            if (_fruits.Count == 0)
            {
                throw new EmptyContainerException("Kontejner je prazan!");
            }

            Fruit fruit = _fruits[0];
            _fruits.RemoveAt(0);
            _currentVolume -= fruit.Volume;
            return fruit;
        }

    }
}
