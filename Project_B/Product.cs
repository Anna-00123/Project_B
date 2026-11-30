using System.Buffers;

namespace FlowerShopApp
{
    public abstract class Product : IPriceable, IPrintable, IComparable<Product>
    {
        public abstract string Title { get; }
        public abstract string Category { get; }

        public abstract decimal GetPrice();

        public virtual string PrintToDisplay()
        {
            return $"{Category}: {Title} – {GetPrice():F2} грн";
        }

        public int CompareTo(Product? other)
        {
            if (other is null) return 1;
            return GetPrice().CompareTo(other.GetPrice());
        }

        public override string ToString()
        {
            return PrintToDisplay();
        }
    }
}