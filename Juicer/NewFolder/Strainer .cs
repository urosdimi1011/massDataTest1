namespace Juicer.NewFolder
{



    public interface IStrainer
    {
        (double juiceAmount, Fruit fruit) Squeeze();
    }
    public class Strainer : IStrainer
    {
        private FruitContainer _container;
        private double _juiceYield;

        public Strainer(FruitContainer container)
        {
            _container = container;
            _juiceYield = 0.5;
        }

        public (double juiceAmount, Fruit fruit) Squeeze()
        {
            Fruit fruit = _container.RemoveFruit();

            if (fruit is Apple apple && apple.IsRotten)
            {
                throw new RottenFruitException(
                    $"Pokvarena jabuka ne može biti iscеđena! {fruit}"
                );
            }

            double juiceAmount = fruit.Volume * _juiceYield;
            return (juiceAmount, fruit);
        }
    }
}
