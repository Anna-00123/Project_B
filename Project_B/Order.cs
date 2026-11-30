using System.Buffers;

namespace FlowerShopApp
{
    public class Order : IPrintable, IComparable<Order>
    {
        private string deliveryAddress = "";

        public int Number { get; private set; }
        public Customer Customer { get; private set; }
        public Bouquet Bouquet { get; private set; }
        public Employee? Florist { get; private set; }

        public string DeliveryAddress
        {
            get => deliveryAddress;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Адреса доставки не може бути порожньою.");
                deliveryAddress = value.Trim();
            }
        }

        public DateTime DeliveryDate { get; set; }
        public OrderStatus Status { get; private set; }
        public int UsedBonus { get; private set; }

        public const decimal DeliveryPrice = 150m;
        public const decimal FreeDeliveryFrom = 2000m;

        public Order(int number, Customer customer, Bouquet bouquet,
                     string deliveryAddress, DateTime deliveryDate)
        {
            if (number <= 0)
                throw new ArgumentOutOfRangeException(nameof(number), "Номер має бути більшим за 0.");
            Number = number;
            Customer = customer ?? throw new ArgumentNullException(nameof(customer));
            Bouquet = bouquet ?? throw new ArgumentNullException(nameof(bouquet));
            DeliveryAddress = deliveryAddress;
            DeliveryDate = deliveryDate.Date;
            Status = OrderStatus.NEW;
        }

        public void AssignFlorist(Employee florist)
        {
            if (florist == null)
                throw new ArgumentNullException(nameof(florist));
            if (florist.Position != EmployeePosition.FLORIST)
                throw new ArgumentException("На замовлення можна призначити тільки флориста.");
            if (Status == OrderStatus.COMPLETED || Status == OrderStatus.CANCELLED)
                throw new InvalidOperationException("Замовлення вже закрите.");
            Florist = florist;
        }

        public decimal GetDeliveryPrice()
        {
            return Bouquet.GetPrice() >= FreeDeliveryFrom ? 0m : DeliveryPrice;
        }

        public decimal GetTotal()
        {
            return Bouquet.GetPrice() + GetDeliveryPrice();
        }

        public decimal GetAmountToPay()
        {
            return GetTotal() - UsedBonus;
        }

        public void Pay(int bonusPoints = 0)
        {
            if (Status != OrderStatus.NEW)
                throw new InvalidOperationException("Оплатити можна тільки нове замовлення.");
            if (bonusPoints < 0 || bonusPoints > GetTotal())
                throw new ArgumentOutOfRangeException(nameof(bonusPoints), "Некоректна кількість бонусних балів.");
            if (!Customer.UseBonus(bonusPoints))
                throw new InvalidOperationException("У клієнта недостатньо бонусних балів.");

            UsedBonus = bonusPoints;
            Status = OrderStatus.PAID;
            if (Customer.CanEarnBonus())
                Customer.AddBonus(GetAmountToPay());
        }

        public void Complete()
        {
            if (Status != OrderStatus.PAID)
                throw new InvalidOperationException("Виконати можна тільки оплачене замовлення.");
            if (Florist == null)
                throw new InvalidOperationException("На замовлення не призначено флориста.");
            Status = OrderStatus.COMPLETED;
        }

        public void Cancel()
        {
            if (Status != OrderStatus.NEW && Status != OrderStatus.PAID)
                throw new InvalidOperationException("Скасувати можна тільки нове або оплачене замовлення.");
            Status = OrderStatus.CANCELLED;
        }

        public string PrintToDisplay()
        {
            string florist = Florist == null ? "не призначено" : Florist.Name;
            string text = $"Замовлення №{Number} | статус: {Status} | клієнт: {Customer.GetContactInfo()}"
                + Environment.NewLine + $"      букет: {Bouquet.Title}, {Bouquet.GetPrice():F2} грн"
                + $" | доставка: {GetDeliveryPrice():F2} грн | разом: {GetTotal():F2} грн";
            if (UsedBonus > 0)
                text += $" | бонусами: {UsedBonus} | сплачено: {GetAmountToPay():F2} грн";
            text += Environment.NewLine
                + $"      адреса: {DeliveryAddress}, {DeliveryDate:dd.MM.yyyy} | флорист: {florist}";
            return text;
        }

        public int CompareTo(Order? other)
        {
            if (other is null) return 1;
            int byDate = DeliveryDate.CompareTo(other.DeliveryDate);
            return byDate != 0 ? byDate : Number.CompareTo(other.Number);
        }

        public override string ToString()
        {
            return PrintToDisplay();
        }
    }
}