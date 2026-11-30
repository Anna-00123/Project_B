using System.Collections;
using System.Data;

namespace FlowerShopApp
{
    public class Bouquet : Product, ICloneable, IEnumerable<BouquetItem>
    {
        private string name = "";

        public string Name
        {
            get => name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Назва букета не може бути порожньою.");
                name = value.Trim();
            }
        }

        public WrappingType Wrapping { get; set; }
        public List<BouquetItem> Items { get; private set; } = new List<BouquetItem>();
        public const int MaxFlowers = 101;

        public Bouquet(string name, WrappingType wrapping)
        {
            Name = name;
            Wrapping = wrapping;
        }

        public override string Title => $"«{Name}»";
        public override string Category => "Букет";

        public void AddFlower(Flower flower, int quantity)
        {
            if (flower == null)
                throw new ArgumentNullException(nameof(flower));
            if (quantity <= 0)
                throw new ArgumentOutOfRangeException(nameof(quantity), "Кількість має бути більшою за 0.");
            if (GetFlowerCount() + quantity > MaxFlowers)
                throw new InvalidOperationException($"У букеті може бути не більше {MaxFlowers} квітки.");

            BouquetItem? item = Items.Find(i => i.Flower.Id == flower.Id);
            if (item != null)
                item.Quantity += quantity;
            else
                Items.Add(new BouquetItem(flower, quantity));
        }

        public bool RemoveFlower(int flowerId)
        {
            return Items.RemoveAll(i => i.Flower.Id == flowerId) > 0;
        }

        public int GetFlowerCount()
        {
            return Items.Sum(i => i.Quantity);
        }

        public static decimal GetWrappingPrice(WrappingType wrapping)
        {
            switch (wrapping)
            {
                case WrappingType.NONE: return 0m;
                case WrappingType.FILM: return 30m;
                case WrappingType.PAPER: return 50m;
                case WrappingType.BOX: return 200m;
                case WrappingType.BASKET: return 350m;
                default: throw new ArgumentOutOfRangeException(nameof(wrapping));
            }
        }

        public override decimal GetPrice()
        {
            return Items.Sum(i => i.GetPrice()) + GetWrappingPrice(Wrapping);
        }

        public override string PrintToDisplay()
        {
            string text = base.PrintToDisplay()
                          + $" | пакування: {Wrapping} | квітів: {GetFlowerCount()} шт.";
            foreach (BouquetItem item in Items)
                text += Environment.NewLine + "      - " + item;
            return text;
        }

        public object Clone()
        {
            Bouquet copy = new Bouquet(Name + " (копія)", Wrapping);
            foreach (BouquetItem item in Items)
                copy.Items.Add(new BouquetItem(item.Flower, item.Quantity));
            return copy;
        }

        public IEnumerator<BouquetItem> GetEnumerator()
        {
            return Items.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}