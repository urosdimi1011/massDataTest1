namespace Juicer.NewFolder
{
    public class Apple : Fruit
    {
        private bool _isRotten;

        public Apple(double volume, bool isRotten = false)
            : base(Color.Red, volume)
        {
            _isRotten = isRotten;
        }

        public bool IsRotten => _isRotten;


         public override string ToString()
        {
            string status = _isRotten ? "pokvarena" : "sveža";
            return $"Jabuka(boja={GetColorName()}, zapremina={_volume:F2}L, status={status})";
        }

        protected string GetColorName()
        {
            return _color switch
            {
                Color.Red => "crvena",
                Color.Green => "zelena",
                Color.Yellow => "žuta",
                _ => "nepoznata"
            };
        }
    }
}
