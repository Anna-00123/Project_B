namespace FlowerShopApp
{
    public class Flower : Product
    {
        private decimal price;
        private int stemLengthCm;

        public int Id { get; set; }
        public FlowerType Type { get; set; }
        public FlowerColor Color { get; set; }

        public decimal Price
        {
            get => price;
            set
            {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException(nameof(Price), "Ціна має бути більшою за 0.");
                price = value;
            }
        }

        public int StemLengthCm
        {
            get => stemLengthCm;
            set
            {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException(nameof(StemLengthCm), "Довжина стебла має бути більшою за 0.");
                stemLengthCm = value;
            }
        }

        public DateTime ArrivalDate { get; set; }

        public const int FreshDays = 7;
        public const int MaxDiscountPercent = 90;

        public Flower(int id, FlowerType type, FlowerColor color, decimal price,
                      int stemLengthCm, DateTime arrivalDate)
        {
            if (id <= 0)
                throw new ArgumentOutOfRangeException(nameof(id), "Ідентифікатор має бути більшим за 0.");
            Id = id;
            Type = type;
            Color = color;
            Price = price;
            StemLengthCm = stemLengthCm;
            ArrivalDate = arrivalDate.Date;
        }

        public override string Title => $"{Type} {Color}";
        public override string Category => "Квітка";

        public override decimal GetPrice()
        {
            return Price;
        }

        public bool IsFresh(DateTime today)
        {
            if (ArrivalDate.Date > today.Date)
                throw new ArgumentException("Дата надходження квітки пізніша за поточну дату.");
            int days = (today.Date - ArrivalDate.Date).Days;
            return days <= FreshDays;
        }

        public void ApplyDiscount(int percent)
        {
            if (percent <= 0 || percent > MaxDiscountPercent)
                throw new ArgumentOutOfRangeException(nameof(percent),
                    $"Знижка має бути від 1 до {MaxDiscountPercent}%.");
            Price = Math.Round(Price * (100 - percent) / 100m, 2);
        }

        public override string PrintToDisplay()
        {
            return $"#{Id} " + base.PrintToDisplay()
                   + $" | стебло {StemLengthCm} см | надійшла {ArrivalDate:dd.MM.yyyy}";
        }
    }
}