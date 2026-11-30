namespace FlowerShopApp
{
    public class Customer : Person
    {
        public int Id { get; set; }
        public int BonusPoints { get; private set; }

        public const decimal UahPerBonusPoint = 10m;

        public Customer(int id, string name, string phone) : base(name, phone)
        {
            if (id <= 0)
                throw new ArgumentOutOfRangeException(nameof(id), "Ідентифікатор має бути більшим за 0.");
            Id = id;
        }

        public override string Role => "Клієнт";

        public override bool CanEarnBonus() => true;

        public void AddBonus(decimal orderSum)
        {
            if (orderSum < 0)
                throw new ArgumentOutOfRangeException(nameof(orderSum), "Сума не може бути від'ємною.");
            BonusPoints += (int)Math.Floor(orderSum / UahPerBonusPoint);
        }

        public bool UseBonus(int points)
        {
            if (points < 0)
                throw new ArgumentOutOfRangeException(nameof(points), "Кількість балів не може бути від'ємною.");
            if (points > BonusPoints) return false;
            BonusPoints -= points;
            return true;
        }

        public override string PrintToDisplay()
        {
            return base.PrintToDisplay() + $" | id {Id} | бонусні бали: {BonusPoints}";
        }
    }
}