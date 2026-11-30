using System.Buffers;

namespace FlowerShopApp
{
    public abstract class Person : IPerson, IPrintable, IComparable<Person>
    {
        private string name = "";
        private string phone = "";

        public string Name
        {
            get => name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Ім'я не може бути порожнім.");
                name = value.Trim();
            }
        }

        public string Phone
        {
            get => phone;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Телефон не може бути порожнім.");
                phone = value.Trim();
            }
        }

        public abstract string Role { get; }

        protected Person(string name, string phone)
        {
            Name = name;
            Phone = phone;
        }

        public abstract bool CanEarnBonus();

        public string GetContactInfo()
        {
            return $"{Name} ({Phone})";
        }

        public virtual string PrintToDisplay()
        {
            return $"[{Role}] {GetContactInfo()}";
        }

        public int CompareTo(Person? other)
        {
            if (other is null) return 1;
            return string.Compare(Name, other.Name, StringComparison.CurrentCulture);
        }

        public override string ToString()
        {
            return PrintToDisplay();
        }
    }
}