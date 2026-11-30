namespace FlowerShopApp
{
    public class BouquetItem
    {
        private int quantity;

        public Flower Flower { get; private set; }

        public int Quantity
        {
            get => quantity;
            set
            {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException(nameof(Quantity), "Кількість має бути більшою за 0.");
                quantity = value;
            }
        }

        public BouquetItem(Flower flower, int quantity)
        {
            Flower = flower ?? throw new ArgumentNullException(nameof(flower));
            Quantity = quantity;
        }

        public decimal GetPrice()
        {
            return Flower.GetPrice() * Quantity;
        }

        public override string ToString()
        {
            return $"{Flower.Title} × {Quantity} = {GetPrice():F2} грн";
        }
    }
}