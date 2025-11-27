namespace Juicer.NewFolder
{
    public class JuicerFruit
    {
        private FruitContainer _container;
        private Strainer _strainer;
        private double _totalJuice;
        private int _actionCount;

        public JuicerFruit(double capacity)
        {
            _container = new FruitContainer(capacity);
            _strainer = new Strainer(_container);
            _totalJuice = 0.0;
            _actionCount = 0;
        }

        public void AddFruit(Fruit fruit)
        {
            try
            {
                _container.addFruit(fruit);
                Console.WriteLine($"[Akcija {_actionCount}] Dodato: {fruit}");
                Console.WriteLine($"Voća u kontejneru: {_container.GetFruitCount()}, " +
                                $"Preostalo prostora: {_container.GetRemainingSpace()}L");
            }
            catch (ContainerFullException e)
            {
                Console.WriteLine($"[Akcija {_actionCount}] GREŠKA: {e.Message}");
            }
        }

        public void SqueezeFruit()
        {
            try
            {
                var (juiceAmount, fruit) = _strainer.Squeeze();
                _totalJuice += juiceAmount;
                Console.WriteLine($"[Akcija {_actionCount}] Iscеđeno: {fruit}");
                Console.WriteLine($"Dobijeno soka: {juiceAmount}L, " +
                                $"Ukupno soka: {_totalJuice}L");
            }
            catch (EmptyContainerException e)
            {
                Console.WriteLine($"[Akcija {_actionCount}] GREŠKA: {e.Message}");
            }
            catch (RottenFruitException e)
            {
                Console.WriteLine($"[Akcija {_actionCount}] GREŠKA: {e.Message}");
                Console.WriteLine("Pokvareno voće, nema cedjenja!");
            }
        }


        public void PerformAction(string actionType)
        {
            _actionCount++;

            if (actionType == "squeeze")
            {
                SqueezeFruit();
            }
            else if (actionType == "add")
            {
                Random random = new Random();
                double volume = random.NextDouble() * 4 + 1;
                bool isRotten = random.NextDouble() < 0.2;
                Apple apple = new Apple(volume, isRotten);
                AddFruit(apple);
            }
        }

        public (double totalJuice, int fruitsInContainer, double remainingSpace) GetStatus()
        {
            return (_totalJuice, _container.GetFruitCount(), _container.GetRemainingSpace());
        }


    }
}
