#nullable disable
using System;
using System.Collections.Generic;

namespace TrpoLab
{
    // Базовый класс «Персона»
    class Person
    {
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }

        // Конструктор: записывает фамилию, имя и отчество
        public Person(string lastName, string firstName,
            string middleName)
        {
            LastName = lastName;
            FirstName = firstName;
            MiddleName = middleName;
        }

        // Возвращает ФИО одной строкой
        public string GetFIO()
        {
            return LastName + " " + FirstName + " " + MiddleName;
        }
    }

    // Заказчик – наследник класса Person
    class Customer : Person
    {
        public string Phone { get; set; }
        public bool IsRegular { get; set; }
        public double Discount { get; set; }

        public Customer(string lastName = "", string firstName = "",
            string middleName = "", string phone = "")
            : base(lastName, firstName, middleName)
        {
            Phone = phone;
            IsRegular = false;
            Discount = 0;
        }

        // Выбор тура: создаёт заказ на выбранный тур
        public Order SelectTour(Tour tour)
        {
            return new Order(this, tour);
        }

        // Оплата заказа выбранным способом
        public bool PayOrder(Order order, string method)
        {
            // оплатить можно только подтверждённый заказ
            if (!order.IsConfirmed || order.Payment != null)
            {
                return false;
            }
            try
            {
                Payment payment = new Payment(order.TotalCost, method);
                bool result = payment.Pay();
                if (result)
                {
                    order.Payment = payment;
                }
                return result;
            }
            catch (ArgumentException)
            {
                // сумма заказа оказалась некорректной
                return false;
            }
        }
    }

    // Турагент – наследник класса Person
    class TravelAgent : Person
    {
        public string Position { get; set; }
        public TourCatalog Catalog { get; set; }

        public TravelAgent(string lastName = "", string firstName = "",
            string middleName = "", string position = "",
            TourCatalog catalog = null)
            : base(lastName, firstName, middleName)
        {
            Position = position;
            Catalog = catalog;
        }

        // Добавляет тур в каталог
        public void AddTour(Tour tour)
        {
            Catalog.Add(tour);
        }

        // Определяет тур как «горящий» (или снимает отметку)
        public void MarkAsHot(Tour tour, bool isHot)
        {
            tour.IsHot = isHot;
        }

        // Устанавливает скидку клиенту, %
        public void SetDiscount(Customer customer, double percent)
        {
            customer.Discount = percent;
            customer.IsRegular = percent > 0;
        }

        // Подтверждает бронирование
        public void ConfirmBooking(Order order)
        {
            order.Confirm();
        }
    }

    // Заказ на тур
    class Order
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public double TotalCost { get; set; }
        public bool IsConfirmed { get; set; }
        public Customer Customer { get; set; }
        public Tour Tour { get; set; }
        public Payment Payment { get; set; }

        public Order(Customer customer = null, Tour tour = null,
            int id = 0)
        {
            Id = id;
            OrderDate = DateTime.Now;
            Customer = customer;
            Tour = tour;
            IsConfirmed = false;
            if (Customer != null && Tour != null)
            {
                TotalCost = CalculateCost();
            }
        }

        // Расчёт стоимости с учётом скидки постоянного клиента
        public double CalculateCost()
        {
            double cost = Tour.GetPrice();
            if (Customer.IsRegular)
            {
                cost = cost - cost * Customer.Discount / 100;
            }
            return cost;
        }

        // Подтверждение заказа
        public void Confirm()
        {
            TotalCost = CalculateCost();
            IsConfirmed = true;
        }
    }

    // Оплата заказа
    class Payment
    {
        // Константы: допустимые способы оплаты
        public const string Cash = "Наличный";
        public const string Card = "Безналичный";

        public double Amount { get; set; }
        public DateTime PayDate { get; set; }
        public string Method { get; set; }

        public Payment(double amount = 0, string method = "")
        {
            if (amount < 0)
            {
                throw new ArgumentException(
                    "Сумма оплаты не может быть < 0");
            }
            Amount = amount;
            Method = method;
        }

        // Выполняет оплату: запоминает дату платежа
        public bool Pay()
        {
            if (Amount > 0 && (Method == Cash || Method == Card))
            {
                PayDate = DateTime.Now;
                return true;
            }
            return false;
        }
    }

    // Базовый класс «Тур»
    class Tour
    {
        public string Name { get; set; }
        public string Country { get; set; }
        public double Price { get; set; }
        public DateTime StartDate { get; set; }
        public int Days { get; set; }
        public bool IsHot { get; set; }

        public Tour(string name = "", string country = "",
            double price = 0, DateTime startDate = default(DateTime),
            int days = 0)
        {
            Name = name;
            Country = country;
            Price = price;
            StartDate = startDate;
            Days = days;
            IsHot = false;
        }

        // Цена тура
        public double GetPrice()
        {
            return Price;
        }

        // Описание тура
        public string GetInfo()
        {
            return Name + " (" + Country + "), " +
                StartDate.ToString("dd.MM.yyyy") + ", " + Days +
                " дн., " + Price + " руб.";
        }
    }

    // Тур «Отдых»
    class RestTour : Tour
    {
        public string Hotel { get; set; }
        public string MealPlan { get; set; }

        public RestTour(string name = "", string country = "",
            double price = 0, DateTime startDate = default(DateTime),
            int days = 0, string hotel = "", string mealPlan = "")
            : base(name, country, price, startDate, days)
        {
            Hotel = hotel;
            MealPlan = mealPlan;
        }
    }

    // Тур «Экскурсия»
    class ExcursionTour : Tour
    {
        public string Program { get; set; }
        public int GroupSize { get; set; }

        public ExcursionTour(string name = "", string country = "",
            double price = 0, DateTime startDate = default(DateTime),
            int days = 0, string program = "", int groupSize = 0)
            : base(name, country, price, startDate, days)
        {
            Program = program;
            GroupSize = groupSize;
        }
    }

    // Тур «Шоппинг»
    class ShoppingTour : Tour
    {
        public string Shops { get; set; }
        public int ShoppingDays { get; set; }

        public ShoppingTour(string name = "", string country = "",
            double price = 0, DateTime startDate = default(DateTime),
            int days = 0, string shops = "", int shoppingDays = 0)
            : base(name, country, price, startDate, days)
        {
            Shops = shops;
            ShoppingDays = shoppingDays;
        }
    }

    // Каталог туров
    class TourCatalog
    {
        protected List<Tour> Tours;

        public TourCatalog()
        {
            Tours = new List<Tour>();
        }

        // Добавляет тур в каталог
        public void Add(Tour tour)
        {
            Tours.Add(tour);
        }

        // Удаляет тур из каталога
        public void Remove(Tour tour)
        {
            Tours.Remove(tour);
        }

        // Очищает каталог
        public void Clear()
        {
            Tours.Clear();
        }

        // Возвращает тур по номеру (нумерация с 1)
        public Tour GetByIndex(int index)
        {
            return Tours[index - 1];
        }

        // Ищет тур по названию
        public Tour Find(string name)
        {
            foreach (Tour tour in Tours)
            {
                if (tour.Name == name)
                {
                    return tour;
                }
            }
            return null;
        }

        // Возвращает список «горящих» туров
        public List<Tour> GetHotTours()
        {
            List<Tour> hot = new List<Tour>();
            foreach (Tour tour in Tours)
            {
                if (tour.IsHot)
                {
                    hot.Add(tour);
                }
            }
            return hot;
        }

        // Количество туров в каталоге
        public int GetCount()
        {
            return Tours.Count;
        }

        // Выводит каталог туров на консоль
        public void Print()
        {
            if (Tours.Count > 0)
            {
                int index = 1;
                Console.WriteLine("Каталог туров");
                foreach (Tour tour in Tours)
                {
                    string hot = "";
                    if (tour.IsHot)
                    {
                        hot = " [ГОРЯЩИЙ]";
                    }
                    Console.WriteLine(index + ". " + tour.GetInfo() +
                        hot);
                    index++;
                }
            }
            else
            {
                Console.WriteLine("Каталог пуст!");
            }
        }
    }

    class Program
    {
        // Ввод целого числа из диапазона [min; max]
        static int ReadInt(string prompt, int min, int max)
        {
            int value = 0;
            bool correct = false;
            do
            {
                Console.Write(prompt);
                correct = int.TryParse(Console.ReadLine(), out value);
                if (!correct || value < min || value > max)
                {
                    correct = false;
                    Console.WriteLine("Ошибка ввода!\r\nПовторите ввод");
                }
            }
            while (!correct);
            return value;
        }

        // Ввод вещественного числа из диапазона [min; max]
        static double ReadDouble(string prompt, double min, double max)
        {
            double value = 0;
            bool correct = false;
            do
            {
                Console.Write(prompt);
                correct = double.TryParse(Console.ReadLine(), out value);
                if (!correct || value < min || value > max)
                {
                    correct = false;
                    Console.WriteLine("Ошибка ввода!\r\nПовторите ввод");
                }
            }
            while (!correct);
            return value;
        }

        // Ввод даты в формате дд.мм.гггг
        static DateTime ReadDate(string prompt)
        {
            DateTime value = DateTime.Now;
            bool correct = false;
            do
            {
                Console.Write(prompt);
                correct = DateTime.TryParse(Console.ReadLine(), out value);
                if (!correct)
                {
                    Console.WriteLine("Ошибка ввода!\r\nПовторите ввод");
                }
            }
            while (!correct);
            return value;
        }

        // Сообщение и ожидание нажатия клавиши «Ввод»
        static void Pause(string message)
        {
            Console.Write(message +
                "\r\n\r\nНажмите \"Ввод\" для продолжения");
            Console.ReadLine();
        }

        // Вывод списка заказов
        static void PrintOrders(List<Order> orders)
        {
            Console.WriteLine("Заказы");
            foreach (Order order in orders)
            {
                string status = "ожидает подтверждения";
                if (order.Payment != null)
                {
                    status = "оплачен";
                }
                else if (order.IsConfirmed)
                {
                    status = "подтвержден";
                }
                Console.WriteLine(order.Id + ". " +
                    order.Customer.GetFIO() + " | " +
                    order.Tour.Name + " | " + order.TotalCost +
                    " руб. | " + status);
            }
        }

        static void Main(string[] args)
        {
            TravelAgent agent = null;
            Customer customer = null;
            Order order = null;
            Tour tour = null;
            List<Order> orders = new List<Order>();
            byte selectItem = 0;
            string tmpStr = "";
            string name = "";
            string country = "";
            double price = 0;
            DateTime startDate = DateTime.Now;
            int days = 0;
            int kind = 0;
            int index = 0;
            bool correctInput = false;

            while (selectItem != 9)
            {
                Console.Clear();
                Console.WriteLine("Приложение «Турагентство»\r\n");
                switch (selectItem)
                {
                    case 0:
                        Console.WriteLine("Выберите действие:");
                        if (agent == null)
                        {
                            Console.WriteLine("1 - Создать турагента");
                        }
                        else
                        {
                            Console.WriteLine("1 - Очистить каталог");
                            Console.WriteLine("2 - Добавить тур");
                            Console.WriteLine("3 - Горящий тур");
                            Console.WriteLine("4 - Показать каталог");
                            Console.WriteLine("5 - Оформить заказ");
                            Console.WriteLine("6 - Подтвердить заказ");
                            Console.WriteLine("7 - Оплатить заказ");
                            Console.WriteLine("8 - Показать заказы");
                        }
                        Console.WriteLine("9 - Выход");
                        tmpStr = Console.ReadLine();
                        correctInput = byte.TryParse(tmpStr,
                            out selectItem);
                        if (!correctInput || selectItem > 9 ||
                            (agent == null && selectItem > 1
                            && selectItem < 9))
                        {
                            Pause("Ошибка ввода!");
                            selectItem = 0;
                        }
                        break;
                    case 1:
                        if (agent == null)
                        {
                            Console.Write("Введите фамилию турагента: ");
                            string lastName = Console.ReadLine();
                            Console.Write("Введите имя турагента: ");
                            string firstName = Console.ReadLine();
                            Console.Write("Введите отчество турагента: ");
                            string middleName = Console.ReadLine();
                            Console.Write("Введите должность: ");
                            string position = Console.ReadLine();
                            agent = new TravelAgent(lastName, firstName,
                                middleName, position, new TourCatalog());
                            Pause("Турагент создан!");
                        }
                        else
                        {
                            agent.Catalog.Clear();
                            orders.Clear();
                            Pause("Каталог и список заказов очищены!");
                        }
                        selectItem = 0;
                        break;
                    case 2:
                        Console.Write("Введите название тура: ");
                        name = Console.ReadLine();
                        Console.Write("Введите страну: ");
                        country = Console.ReadLine();
                        price = ReadDouble("Введите цену тура: ", 0,
                            1000000);
                        startDate = ReadDate(
                            "Введите дату начала (дд.мм.гггг): ");
                        days = ReadInt("Введите длительность (дней): ",
                            1, 365);
                        Console.WriteLine("1 - Отдых, 2 - Экскурсия, " +
                            "3 - Шоппинг");
                        kind = ReadInt("Выберите вид тура: ", 1, 3);
                        if (kind == 1)
                        {
                            Console.Write("Введите отель: ");
                            string hotel = Console.ReadLine();
                            Console.Write("Введите питание: ");
                            string meal = Console.ReadLine();
                            tour = new RestTour(name, country, price,
                                startDate, days, hotel, meal);
                        }
                        else if (kind == 2)
                        {
                            Console.Write("Введите программу: ");
                            string program = Console.ReadLine();
                            int size = ReadInt(
                                "Введите размер группы: ", 1, 100);
                            tour = new ExcursionTour(name, country,
                                price, startDate, days, program, size);
                        }
                        else
                        {
                            Console.Write("Введите магазины: ");
                            string shops = Console.ReadLine();
                            int shopDays = ReadInt(
                                "Введите дней шоппинга: ", 1, days);
                            tour = new ShoppingTour(name, country,
                                price, startDate, days, shops, shopDays);
                        }
                        agent.AddTour(tour);
                        Pause("Тур добавлен в каталог!");
                        selectItem = 0;
                        break;
                    case 3:
                        if (agent.Catalog.GetCount() > 0)
                        {
                            agent.Catalog.Print();
                            index = ReadInt("Введите номер тура: ", 1,
                                agent.Catalog.GetCount());
                            tour = agent.Catalog.GetByIndex(index);
                            agent.MarkAsHot(tour, !tour.IsHot);
                            if (tour.IsHot)
                            {
                                Pause("Тур отмечен как горящий!");
                            }
                            else
                            {
                                Pause("Отметка \"горящий\" снята!");
                            }
                        }
                        else
                        {
                            Pause("Каталог пуст!");
                        }
                        selectItem = 0;
                        break;
                    case 4:
                        agent.Catalog.Print();
                        Pause("");
                        selectItem = 0;
                        break;
                    case 5:
                        if (agent.Catalog.GetCount() > 0)
                        {
                            customer = new Customer();
                            Console.Write("Введите фамилию заказчика: ");
                            customer.LastName = Console.ReadLine();
                            Console.Write("Введите имя заказчика: ");
                            customer.FirstName = Console.ReadLine();
                            Console.Write("Введите отчество заказчика: ");
                            customer.MiddleName = Console.ReadLine();
                            Console.Write("Введите телефон заказчика: ");
                            customer.Phone = Console.ReadLine();
                            agent.Catalog.Print();
                            index = ReadInt("Введите номер тура: ", 1,
                                agent.Catalog.GetCount());
                            order = customer.SelectTour(
                                agent.Catalog.GetByIndex(index));
                            order.Id = orders.Count + 1;
                            orders.Add(order);
                            Pause("Заказ № " + order.Id + " создан, " +
                                "стоимость: " + order.TotalCost +
                                " руб.");
                        }
                        else
                        {
                            Pause("Каталог пуст!");
                        }
                        selectItem = 0;
                        break;
                    case 6:
                        if (orders.Count > 0)
                        {
                            PrintOrders(orders);
                            index = ReadInt("Введите номер заказа: ", 1,
                                orders.Count);
                            order = orders[index - 1];
                            if (order.IsConfirmed)
                            {
                                Pause("Заказ уже подтвержден!");
                            }
                            else
                            {
                                price = ReadDouble("Введите скидку " +
                                    "клиента, % (0 - без скидки): ",
                                    0, 100);
                                agent.SetDiscount(order.Customer, price);
                                agent.ConfirmBooking(order);
                                Pause("Заказ подтвержден, стоимость: " +
                                    order.TotalCost + " руб.");
                            }
                        }
                        else
                        {
                            Pause("Заказов нет!");
                        }
                        selectItem = 0;
                        break;
                    case 7:
                        if (orders.Count > 0)
                        {
                            PrintOrders(orders);
                            index = ReadInt("Введите номер заказа: ", 1,
                                orders.Count);
                            order = orders[index - 1];
                            Console.WriteLine("1 - Наличный, " +
                                "2 - Безналичный");
                            kind = ReadInt("Выберите способ оплаты: ",
                                1, 2);
                            if (kind == 1)
                            {
                                tmpStr = Payment.Cash;
                            }
                            else
                            {
                                tmpStr = Payment.Card;
                            }
                            if (order.Customer.PayOrder(order, tmpStr))
                            {
                                Pause("Заказ оплачен!");
                            }
                            else
                            {
                                Pause("Оплата невозможна: заказ не " +
                                    "подтвержден или уже оплачен!");
                            }
                        }
                        else
                        {
                            Pause("Заказов нет!");
                        }
                        selectItem = 0;
                        break;
                    case 8:
                        if (orders.Count > 0)
                        {
                            PrintOrders(orders);
                            Pause("");
                        }
                        else
                        {
                            Pause("Заказов нет!");
                        }
                        selectItem = 0;
                        break;
                    default:
                        selectItem = 0;
                        break;
                }
            }
        }
    }
}
