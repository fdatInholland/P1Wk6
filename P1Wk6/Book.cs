namespace P1Wk6
{
    public class Book
    {
        public string ISBN { get; }
        public string Title { get; }
        public string Author { get; }

        public double Price { get; }

        public double VAT
        {
            get
            {
                const double vatPercentage = 0.21;
                return Price * vatPercentage;
            }
        }

        public double PriceIncludingVAT
        {
            get
            {
                return Price + VAT;
            }
        }
    }
}
