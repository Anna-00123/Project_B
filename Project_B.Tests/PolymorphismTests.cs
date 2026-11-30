using FlowerShopApp;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Buffers;
using System.Collections.Generic;
using System.Data;

namespace FlowerShopApp.Tests
{
    [TestClass]
    public class PolymorphismTests
    {
        private readonly DateTime today = new DateTime(2026, 10, 27);
        private Flower rose;
        private Flower tulip;
        private Bouquet bouquet;
        private Customer customer;
        private Employee florist;

        [TestInitialize]
        public void Setup()
        {
            rose = new Flower(1, FlowerType.ROSE, FlowerColor.RED, 80m, 60, today);
            tulip = new Flower(2, FlowerType.TULIP, FlowerColor.YELLOW, 40m, 40, today);
            bouquet = new Bouquet("Весняний", WrappingType.PAPER);
            bouquet.AddFlower(rose, 3);
            customer = new Customer(1, "Анна", "+380671234567");
            florist = new Employee("Олена", "+380501112233", EmployeePosition.FLORIST, 18000m);
        }

        [TestMethod]
        public void Product_AbstractProperties_OverriddenInDerivedClasses()
        {
            Product flower = rose;
            Product product = bouquet;

            Assert.AreEqual("Квітка", flower.Category);
            Assert.AreEqual("ROSE RED", flower.Title);
            Assert.AreEqual("Букет", product.Category);
            Assert.AreEqual("«Весняний»", product.Title);
        }

        [TestMethod]
        public void Product_GetPrice_CallsDerivedImplementation()
        {
            List<Product> products = new List<Product> { rose, bouquet };

            Assert.AreEqual(80m, products[0].GetPrice());
            Assert.AreEqual(290m, products[1].GetPrice());
        }

        [TestMethod]
        public void Product_PrintToDisplay_OverriddenMethodUsesBase()
        {
            Product product = rose;

            string text = product.PrintToDisplay();

            StringAssert.Contains(text, "Квітка: ROSE RED");
            StringAssert.Contains(text, "стебло 60 см");
        }

        [TestMethod]
        public void Product_CompareTo_SortsByPrice()
        {
            List<Product> products = new List<Product> { bouquet, rose, tulip };

            products.Sort();

            Assert.AreSame(tulip, products[0]);
            Assert.AreSame(rose, products[1]);
            Assert.AreSame(bouquet, products[2]);
        }

        [TestMethod]
        public void Person_Role_DependsOnDerivedClass()
        {
            Employee courier = new Employee("Ігор", "+380509998877", EmployeePosition.COURIER, 15000m);
            List<Person> people = new List<Person> { customer, florist, courier };

            Assert.AreEqual("Клієнт", people[0].Role);
            Assert.AreEqual("Флорист", people[1].Role);
            Assert.AreEqual("Кур'єр", people[2].Role);
        }

        [TestMethod]
        public void Person_CanEarnBonus_OnlyCustomer()
        {
            Person p1 = customer;
            Person p2 = florist;

            Assert.IsTrue(p1.CanEarnBonus());
            Assert.IsFalse(p2.CanEarnBonus());
        }

        [TestMethod]
        public void Person_PrintToDisplay_OverriddenInDerivedClasses()
        {
            customer.AddBonus(450m);
            Person p1 = customer;
            Person p2 = florist;

            StringAssert.Contains(p1.PrintToDisplay(), "[Клієнт] Анна (+380671234567)");
            StringAssert.Contains(p1.PrintToDisplay(), "бонусні бали: 45");
            StringAssert.Contains(p2.PrintToDisplay(), "[Флорист] Олена");
            StringAssert.Contains(p2.PrintToDisplay(), "зарплата: 18000");
        }

        [TestMethod]
        public void Person_CompareTo_SortsByName()
        {
            Customer bohdan = new Customer(2, "Богдан", "+380931112233");
            List<Person> people = new List<Person> { florist, customer, bohdan };

            people.Sort();

            Assert.AreSame(customer, people[0]);
            Assert.AreSame(bohdan, people[1]);
            Assert.AreSame(florist, people[2]);
        }

        [TestMethod]
        [DataRow("")]
        [DataRow("   ")]
        public void Person_EmptyName_ThrowsArgumentException(string name)
        {
            Assert.ThrowsExactly<ArgumentException>(() => new Customer(3, name, "+380671112233"));
        }

        [TestMethod]
        public void IPriceable_DifferentObjects_ReturnOwnPrices()
        {
            List<IPriceable> items = new List<IPriceable> { rose, tulip, bouquet };
            decimal sum = 0;

            foreach (IPriceable item in items)
                sum += item.GetPrice();

            Assert.AreEqual(410m, sum);
        }

        [TestMethod]
        public void IPrintable_DifferentObjects_PrintOwnData()
        {
            Order order = new Order(7, customer, bouquet, "вул. Сумська, 10", today);
            List<IPrintable> items = new List<IPrintable> { rose, bouquet, customer, florist, order };

            List<string> lines = items.ConvertAll(i => i.PrintToDisplay());

            StringAssert.Contains(lines[0], "Квітка");
            StringAssert.Contains(lines[1], "Букет");
            StringAssert.Contains(lines[2], "Клієнт");
            StringAssert.Contains(lines[3], "Флорист");
            StringAssert.Contains(lines[4], "Замовлення №7");
        }

        [TestMethod]
        public void Clone_CreatesIndependentCopyWithSameFlowers()
        {
            Bouquet copy = (Bouquet)bouquet.Clone();
            copy.AddFlower(tulip, 2);

            Assert.AreNotSame(bouquet, copy);
            Assert.AreEqual("Весняний (копія)", copy.Name);
            Assert.AreNotSame(bouquet.Items[0], copy.Items[0]);
            Assert.AreSame(rose, copy.Items[0].Flower);
            Assert.AreEqual(1, bouquet.Items.Count);
            Assert.AreEqual(2, copy.Items.Count);
        }

        [TestMethod]
        public void GetEnumerator_ForeachOverBouquet_ReturnsAllItems()
        {
            bouquet.AddFlower(tulip, 4);
            int count = 0;

            foreach (BouquetItem item in bouquet)
                count += item.Quantity;

            Assert.AreEqual(7, count);
        }

        [TestMethod]
        public void Order_CompareTo_SortsByDeliveryDateThenNumber()
        {
            Order late = new Order(1, customer, bouquet, "вул. Сумська, 10", today.AddDays(3));
            Order early = new Order(2, customer, bouquet, "вул. Сумська, 10", today.AddDays(1));
            Order early2 = new Order(3, customer, bouquet, "вул. Сумська, 10", today.AddDays(1));
            List<Order> orders = new List<Order> { late, early2, early };

            orders.Sort();

            Assert.AreSame(early, orders[0]);
            Assert.AreSame(early2, orders[1]);
            Assert.AreSame(late, orders[2]);
        }

        [TestMethod]
        public void Pay_WithBonus_DecreasesAmountAndRevenue()
        {
            customer.AddBonus(1000m);
            Order order = new Order(1, customer, bouquet, "вул. Сумська, 10", today);

            order.Pay(40);

            Assert.AreEqual(400m, order.GetAmountToPay());
            Assert.AreEqual(100, customer.BonusPoints);
        }

        [TestMethod]
        public void Pay_NotEnoughBonus_ThrowsAndStatusStaysNew()
        {
            Order order = new Order(1, customer, bouquet, "вул. Сумська, 10", today);

            Assert.ThrowsExactly<InvalidOperationException>(() => order.Pay(10));
            Assert.AreEqual(OrderStatus.NEW, order.Status);
        }
    }
}