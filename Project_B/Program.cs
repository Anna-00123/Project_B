using System.Buffers;
using System.Data;
using System.Globalization;
using System.Text;

namespace FlowerShopApp
{
    internal static class Program
    {
        private static FlowerShop shop = null!;
        private static readonly List<Bouquet> showcase = new List<Bouquet>();
        private static int nextCustomerId = 1;

        private static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

            shop = new FlowerShop("Квітковий рай", "м. Харків, вул. Сумська, 10");
            SeedData();

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine($"===== {shop.Name} ({shop.Address}) =====");
                Console.WriteLine("1. Склад квітів");
                Console.WriteLine("2. Букети");
                Console.WriteLine("3. Клієнти");
                Console.WriteLine("4. Працівники");
                Console.WriteLine("5. Замовлення");
                Console.WriteLine("6. Демонстрація поліморфізму");
                Console.WriteLine("0. Вихід");
                int choice = ReadInt("Оберіть пункт меню: ", 0, 6);
                if (choice == 0)
                {
                    Console.WriteLine("До побачення!");
                    return;
                }
                switch (choice)
                {
                    case 1: StockMenu(); break;
                    case 2: BouquetMenu(); break;
                    case 3: CustomerMenu(); break;
                    case 4: EmployeeMenu(); break;
                    case 5: OrderMenu(); break;
                    case 6: PolymorphismDemo(); break;
                }
            }
        }

        private static void StockMenu()
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("--- Склад квітів ---");
                Console.WriteLine("1. Показати склад (від дешевших до дорожчих)");
                Console.WriteLine("2. Прийняти квітку на склад");
                Console.WriteLine("3. Знайти квіти за видом");
                Console.WriteLine("4. Встановити знижку на квітку");
                Console.WriteLine("5. Списати несвіжі квіти");
                Console.WriteLine("0. Назад");
                int choice = ReadInt("Оберіть пункт: ", 0, 5);
                if (choice == 0) return;
                Run(() =>
                {
                    switch (choice)
                    {
                        case 1:
                            PrintList("Склад квітів", shop.GetStockSortedByPrice());
                            break;
                        case 2:
                            int id = ReadInt("Ідентифікатор квітки: ", 1, int.MaxValue);
                            FlowerType type = ReadEnum<FlowerType>("Вид квітки");
                            FlowerColor color = ReadEnum<FlowerColor>("Колір");
                            decimal price = ReadDecimal("Ціна за штуку, грн: ");
                            int stem = ReadInt("Довжина стебла, см: ", 1, 300);
                            DateTime arrival = ReadDate("Дата надходження (дд.мм.рррр, Enter – сьогодні): ", true);
                            Flower flower = new Flower(id, type, color, price, stem, arrival);
                            shop.AddToStock(flower);
                            Console.WriteLine("Квітку прийнято на склад: " + flower.PrintToDisplay());
                            break;
                        case 3:
                            FlowerType searchType = ReadEnum<FlowerType>("Вид квітки");
                            PrintList($"Знайдені квіти ({searchType})", shop.FindFlowers(searchType));
                            break;
                        case 4:
                            Flower discounted = ReadFlower();
                            int percent = ReadInt("Знижка, %: ", int.MinValue, int.MaxValue);
                            discounted.ApplyDiscount(percent);
                            Console.WriteLine("Нова ціна: " + discounted.PrintToDisplay());
                            break;
                        case 5:
                            int removed = shop.RemoveStaleFlowers(DateTime.Today);
                            Console.WriteLine($"Списано несвіжих квітів: {removed}. На складі залишилось: {shop.Stock.Count}.");
                            break;
                    }
                });
            }
        }

        private static void BouquetMenu()
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("--- Букети (вітрина) ---");
                Console.WriteLine("1. Показати букети");
                Console.WriteLine("2. Скласти новий букет");
                Console.WriteLine("3. Додати квіти до букета");
                Console.WriteLine("4. Прибрати квітку з букета");
                Console.WriteLine("5. Зробити копію букета");
                Console.WriteLine("0. Назад");
                int choice = ReadInt("Оберіть пункт: ", 0, 5);
                if (choice == 0) return;
                Run(() =>
                {
                    switch (choice)
                    {
                        case 1:
                            PrintBouquets();
                            break;
                        case 2:
                            string name = ReadString("Назва букета: ");
                            WrappingType wrapping = ReadEnum<WrappingType>("Пакування");
                            Bouquet bouquet = new Bouquet(name, wrapping);
                            showcase.Add(bouquet);
                            Console.WriteLine($"Букет створено (№{showcase.Count}). Додайте до нього квіти (пункт 3).");
                            break;
                        case 3:
                            Bouquet target = ReadBouquet();
                            Flower flower = ReadFlower();
                            int quantity = ReadInt("Кількість, шт.: ", int.MinValue, int.MaxValue);
                            target.AddFlower(flower, quantity);
                            Console.WriteLine(target.PrintToDisplay());
                            break;
                        case 4:
                            Bouquet source = ReadBouquet();
                            int flowerId = ReadInt("Ідентифікатор квітки: ", 1, int.MaxValue);
                            Console.WriteLine(source.RemoveFlower(flowerId)
                                ? "Квітку прибрано з букета."
                                : "У букеті немає такої квітки.");
                            break;
                        case 5:
                            Bouquet original = ReadBouquet();
                            Bouquet copy = (Bouquet)original.Clone();
                            showcase.Add(copy);
                            Console.WriteLine($"Копію додано на вітрину під №{showcase.Count}:");
                            Console.WriteLine(copy.PrintToDisplay());
                            break;
                    }
                });
            }
        }

        private static void CustomerMenu()
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("--- Клієнти ---");
                Console.WriteLine("1. Показати клієнтів (за алфавітом)");
                Console.WriteLine("2. Зареєструвати клієнта");
                Console.WriteLine("3. Знайти клієнта за телефоном");
                Console.WriteLine("0. Назад");
                int choice = ReadInt("Оберіть пункт: ", 0, 3);
                if (choice == 0) return;
                Run(() =>
                {
                    switch (choice)
                    {
                        case 1:
                            List<Customer> customers = new List<Customer>(shop.Customers);
                            customers.Sort();
                            PrintList("Клієнти", customers);
                            break;
                        case 2:
                            string name = ReadString("Ім'я: ");
                            string phone = ReadString("Телефон: ");
                            Customer customer = new Customer(nextCustomerId, name, phone);
                            shop.RegisterCustomer(customer);
                            nextCustomerId++;
                            Console.WriteLine("Клієнта зареєстровано: " + customer.PrintToDisplay());
                            break;
                        case 3:
                            Customer? found = shop.FindCustomerByPhone(ReadString("Телефон: "));
                            Console.WriteLine(found == null ? "Клієнта не знайдено." : found.PrintToDisplay());
                            break;
                    }
                });
            }
        }

        private static void EmployeeMenu()
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("--- Працівники ---");
                Console.WriteLine("1. Показати працівників");
                Console.WriteLine("2. Найняти працівника");
                Console.WriteLine("3. Звільнити працівника");
                Console.WriteLine("4. Підвищити зарплату");
                Console.WriteLine("0. Назад");
                int choice = ReadInt("Оберіть пункт: ", 0, 4);
                if (choice == 0) return;
                Run(() =>
                {
                    switch (choice)
                    {
                        case 1:
                            PrintList("Працівники", shop.Employees);
                            break;
                        case 2:
                            string name = ReadString("Ім'я: ");
                            string phone = ReadString("Телефон: ");
                            EmployeePosition position = ReadEnum<EmployeePosition>("Посада");
                            decimal salary = ReadDecimal("Зарплата, грн: ");
                            Employee employee = new Employee(name, phone, position, salary);
                            shop.HireEmployee(employee);
                            Console.WriteLine("Найнято: " + employee.PrintToDisplay());
                            break;
                        case 3:
                            Employee fired = ReadEmployee();
                            shop.FireEmployee(fired);
                            Console.WriteLine($"Працівника {fired.Name} звільнено.");
                            break;
                        case 4:
                            Employee raised = ReadEmployee();
                            int percent = ReadInt("Підвищення, %: ", int.MinValue, int.MaxValue);
                            raised.RaiseSalary(percent);
                            Console.WriteLine(raised.PrintToDisplay());
                            break;
                    }
                });
            }
        }

        private static void OrderMenu()
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("--- Замовлення ---");
                Console.WriteLine("1. Показати всі замовлення (за датою доставки)");
                Console.WriteLine("2. Оформити замовлення");
                Console.WriteLine("3. Призначити флориста");
                Console.WriteLine("4. Оплатити замовлення");
                Console.WriteLine("5. Виконати замовлення");
                Console.WriteLine("6. Скасувати замовлення");
                Console.WriteLine("7. Замовлення за статусом");
                Console.WriteLine("8. Виторг магазину");
                Console.WriteLine("0. Назад");
                int choice = ReadInt("Оберіть пункт: ", 0, 8);
                if (choice == 0) return;
                Run(() =>
                {
                    switch (choice)
                    {
                        case 1:
                            List<Order> orders = new List<Order>(shop.Orders);
                            orders.Sort();
                            PrintList("Замовлення", orders);
                            break;
                        case 2:
                            Customer? customer = shop.FindCustomerByPhone(ReadString("Телефон клієнта: "));
                            if (customer == null)
                            {
                                Console.WriteLine("Клієнта не знайдено. Спочатку зареєструйте його (меню 3).");
                                return;
                            }
                            Bouquet bouquet = ReadBouquet();
                            string address = ReadString("Адреса доставки: ");
                            DateTime date = ReadDate("Дата доставки (дд.мм.рррр, Enter – сьогодні): ", true);
                            Order order = shop.CreateOrder(customer, bouquet, address, date);
                            showcase.Remove(bouquet);
                            Console.WriteLine("Замовлення оформлено:");
                            Console.WriteLine(order.PrintToDisplay());
                            break;
                        case 3:
                            Order toAssign = ReadOrder();
                            Employee florist = ReadEmployee();
                            toAssign.AssignFlorist(florist);
                            Console.WriteLine($"Флориста {florist.Name} призначено на замовлення №{toAssign.Number}.");
                            break;
                        case 4:
                            Order toPay = ReadOrder();
                            Console.WriteLine($"До сплати: {toPay.GetTotal():F2} грн. Бонусних балів у клієнта: {toPay.Customer.BonusPoints}.");
                            int bonus = ReadInt("Скільки балів використати (1 бал = 1 грн, 0 – не використовувати): ", int.MinValue, int.MaxValue);
                            toPay.Pay(bonus);
                            Console.WriteLine($"Замовлення №{toPay.Number} оплачено: {toPay.GetAmountToPay():F2} грн. " +
                                              $"Бонусних балів у клієнта: {toPay.Customer.BonusPoints}.");
                            break;
                        case 5:
                            Order toComplete = ReadOrder();
                            toComplete.Complete();
                            Console.WriteLine($"Замовлення №{toComplete.Number} виконано.");
                            break;
                        case 6:
                            Order toCancel = ReadOrder();
                            toCancel.Cancel();
                            Console.WriteLine($"Замовлення №{toCancel.Number} скасовано.");
                            break;
                        case 7:
                            OrderStatus status = ReadEnum<OrderStatus>("Статус");
                            PrintList($"Замовлення зі статусом {status}", shop.GetOrdersByStatus(status));
                            break;
                        case 8:
                            Console.WriteLine($"Виторг магазину (оплачені й виконані замовлення): {shop.GetTotalRevenue():F2} грн");
                            break;
                    }
                });
            }
        }

        private static void PolymorphismDemo()
        {
            Console.WriteLine();
            Console.WriteLine("--- 1) Абстрактний клас Product: перевизначення віртуального методу PrintToDisplay ---");
            List<Product> products = new List<Product>();
            products.AddRange(shop.Stock.Take(2));
            products.AddRange(showcase.Take(2));
            foreach (Product product in products)
                Console.WriteLine(product.PrintToDisplay());

            Console.WriteLine();
            Console.WriteLine("--- 2) Абстрактний клас Person: абстрактна властивість Role і абстрактний метод CanEarnBonus ---");
            List<Person> people = new List<Person>();
            people.AddRange(shop.Customers.Take(2));
            people.AddRange(shop.Employees.Take(2));
            people.Sort();
            foreach (Person person in people)
                Console.WriteLine($"{person.PrintToDisplay()} | бонуси: {(person.CanEarnBonus() ? "так" : "ні")}");

            Console.WriteLine();
            Console.WriteLine("--- 3) Змінні типу інтерфейс IPriceable ---");
            List<IPriceable> priceables = new List<IPriceable>(products);
            decimal sum = 0;
            foreach (IPriceable item in priceables)
            {
                Console.WriteLine($"{item.GetType().Name,-8} {item.GetPrice(),10:F2} грн");
                sum += item.GetPrice();
            }
            Console.WriteLine($"Разом: {sum:F2} грн");

            Console.WriteLine();
            Console.WriteLine("--- 4) Змінні типу інтерфейс IPrintable (товари, люди, замовлення) ---");
            List<IPrintable> printables = new List<IPrintable>();
            if (shop.Stock.Count > 0) printables.Add(shop.Stock[0]);
            if (showcase.Count > 0) printables.Add(showcase[0]);
            if (shop.Customers.Count > 0) printables.Add(shop.Customers[0]);
            if (shop.Employees.Count > 0) printables.Add(shop.Employees[0]);
            if (shop.Orders.Count > 0) printables.Add(shop.Orders[0]);
            foreach (IPrintable printable in printables)
                Console.WriteLine($"<{printable.GetType().Name}> {printable.PrintToDisplay()}");

            Console.WriteLine();
            Console.WriteLine("--- 5) Змінні типу інтерфейс IPerson ---");
            List<IPerson> persons = new List<IPerson>(people);
            foreach (IPerson person in persons)
                Console.WriteLine($"{person.GetType().Name,-9} {person.GetContactInfo()}");

            if (showcase.Count > 0)
            {
                Console.WriteLine();
                Console.WriteLine("--- 6) IEnumerable<BouquetItem>: перебір букета в foreach ---");
                foreach (BouquetItem item in showcase[0])
                    Console.WriteLine($"   {item}");
            }
        }

        private static void SeedData()
        {
            DateTime today = DateTime.Today;
            shop.AddToStock(new Flower(1, FlowerType.ROSE, FlowerColor.RED, 80m, 60, today.AddDays(-1)));
            shop.AddToStock(new Flower(2, FlowerType.TULIP, FlowerColor.YELLOW, 40m, 40, today.AddDays(-3)));
            shop.AddToStock(new Flower(3, FlowerType.PEONY, FlowerColor.PINK, 120m, 50, today));
            shop.AddToStock(new Flower(4, FlowerType.CHRYSANTHEMUM, FlowerColor.WHITE, 45m, 55, today.AddDays(-10)));
            shop.AddToStock(new Flower(5, FlowerType.ORCHID, FlowerColor.PURPLE, 250m, 45, today.AddDays(-2)));

            shop.HireEmployee(new Employee("Олена", "+380501112233", EmployeePosition.FLORIST, 18000m));
            shop.HireEmployee(new Employee("Ігор", "+380509998877", EmployeePosition.COURIER, 15000m));
            shop.HireEmployee(new Employee("Марина", "+380507776655", EmployeePosition.MANAGER, 22000m));

            shop.RegisterCustomer(new Customer(nextCustomerId++, "Анна", "+380671234567"));
            shop.RegisterCustomer(new Customer(nextCustomerId++, "Дмитро", "+380935554433"));

            Bouquet spring = new Bouquet("Весняний", WrappingType.PAPER);
            spring.AddFlower(shop.Stock[1], 7);
            spring.AddFlower(shop.Stock[0], 3);
            showcase.Add(spring);
        }

        private static void Run(Action action)
        {
            try
            {
                action();
            }
            catch (ArgumentException ex)
            {
                string message = ex.ParamName == null
                    ? ex.Message
                    : ex.Message.Replace($" (Parameter '{ex.ParamName}')", "");
                Console.WriteLine("Помилка: " + message);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine("Помилка: " + ex.Message);
            }
        }

        private static void PrintList<T>(string title, IEnumerable<T> items) where T : IPrintable
        {
            Console.WriteLine($"{title}:");
            int count = 0;
            foreach (T item in items)
            {
                Console.WriteLine("   " + item.PrintToDisplay());
                count++;
            }
            if (count == 0) Console.WriteLine("   (список порожній)");
        }

        private static void PrintBouquets()
        {
            Console.WriteLine("Букети на вітрині:");
            if (showcase.Count == 0) Console.WriteLine("   (вітрина порожня)");
            for (int i = 0; i < showcase.Count; i++)
                Console.WriteLine($"   {i + 1}. {showcase[i].PrintToDisplay()}");
        }

        private static string ReadLine()
        {
            string? line = Console.ReadLine();
            if (line == null)
                Environment.Exit(0);
            return line.Trim();
        }

        private static string ReadString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = ReadLine();
                if (text.Length > 0) return text;
                Console.WriteLine("Значення не може бути порожнім.");
            }
        }

        private static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(ReadLine(), out int value) && value >= min && value <= max)
                    return value;
                if (min == int.MinValue)
                    Console.WriteLine("Введіть ціле число.");
                else if (max == int.MaxValue)
                    Console.WriteLine($"Введіть ціле число, не менше {min}.");
                else
                    Console.WriteLine($"Введіть ціле число від {min} до {max}.");
            }
        }

        private static decimal ReadDecimal(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = ReadLine().Replace(',', '.');
                if (decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal value))
                    return value;
                Console.WriteLine("Введіть число, наприклад 75.50.");
            }
        }

        private static DateTime ReadDate(string prompt, bool emptyIsToday)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = ReadLine();
                if (text.Length == 0 && emptyIsToday) return DateTime.Today;
                if (DateTime.TryParseExact(text, "dd.MM.yyyy", CultureInfo.InvariantCulture,
                                           DateTimeStyles.None, out DateTime date))
                    return date;
                Console.WriteLine("Введіть дату у форматі дд.мм.рррр.");
            }
        }

        private static T ReadEnum<T>(string title) where T : struct, Enum
        {
            T[] values = Enum.GetValues<T>();
            Console.WriteLine($"{title}: " + string.Join(", ", values.Select(v => $"{Convert.ToInt32(v)} – {v}")));
            while (true)
            {
                Console.Write("Ваш вибір: ");
                if (int.TryParse(ReadLine(), out int number))
                {
                    foreach (T value in values)
                        if (Convert.ToInt32(value) == number) return value;
                }
                Console.WriteLine("Немає такого варіанта.");
            }
        }

        private static Flower ReadFlower()
        {
            int id = ReadInt("Ідентифікатор квітки на складі: ", 1, int.MaxValue);
            return shop.FindFlowerById(id)
                   ?? throw new InvalidOperationException($"Квітки з ідентифікатором {id} немає на складі.");
        }

        private static Bouquet ReadBouquet()
        {
            if (showcase.Count == 0)
                throw new InvalidOperationException("На вітрині немає букетів. Складіть букет (меню 2).");
            PrintBouquets();
            int number = ReadInt("Номер букета: ", 1, showcase.Count);
            return showcase[number - 1];
        }

        private static Employee ReadEmployee()
        {
            if (shop.Employees.Count == 0)
                throw new InvalidOperationException("У магазині немає працівників.");
            for (int i = 0; i < shop.Employees.Count; i++)
                Console.WriteLine($"   {i + 1}. {shop.Employees[i].PrintToDisplay()}");
            int number = ReadInt("Номер працівника у списку: ", 1, shop.Employees.Count);
            return shop.Employees[number - 1];
        }

        private static Order ReadOrder()
        {
            int number = ReadInt("Номер замовлення: ", 1, int.MaxValue);
            return shop.FindOrder(number)
                   ?? throw new InvalidOperationException($"Замовлення №{number} не знайдено.");
        }
    }
}