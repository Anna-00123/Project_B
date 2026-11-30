namespace FlowerShopApp
{
    public class Employee : Person
    {
        private decimal salary;

        public EmployeePosition Position { get; set; }

        public decimal Salary
        {
            get => salary;
            set
            {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException(nameof(Salary), "Зарплата має бути більшою за 0.");
                salary = value;
            }
        }

        public const int MaxRaisePercent = 50;

        public Employee(string name, string phone, EmployeePosition position, decimal salary)
            : base(name, phone)
        {
            Position = position;
            Salary = salary;
        }

        public override string Role
        {
            get
            {
                switch (Position)
                {
                    case EmployeePosition.FLORIST: return "Флорист";
                    case EmployeePosition.COURIER: return "Кур'єр";
                    case EmployeePosition.MANAGER: return "Менеджер";
                    default: return "Працівник";
                }
            }
        }

        public override bool CanEarnBonus() => false;

        public void RaiseSalary(int percent)
        {
            if (percent <= 0 || percent > MaxRaisePercent)
                throw new ArgumentOutOfRangeException(nameof(percent),
                    $"Підвищення має бути від 1 до {MaxRaisePercent}%.");
            Salary = Math.Round(Salary * (100 + percent) / 100m, 2);
        }

        public override string PrintToDisplay()
        {
            return base.PrintToDisplay() + $" | зарплата: {Salary:F2} грн";
        }
    }
}