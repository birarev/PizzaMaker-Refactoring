namespace PizzaMaker.Models
{
    public class Order : Entity, PizzaMaker.Interfaces.IEquatable<Order>
    {
        private List<Pizza> _pizzas = new List<Pizza>();
        private DateTime _orderTime;
        private DateTime? _scheduledTime;
        public DateTime? ScheduledTime
        {
            get => _scheduledTime;
            set => _scheduledTime = value >= OrderTime ? value : null;
        }
        public List<Pizza> Pizzas
        {
            get => _pizzas;
            set => _pizzas = value ?? new List<Pizza>();
        }

        public string Comment { get; set; }

        public DateTime OrderTime
        {
            get => _orderTime;
            set => _orderTime = value;
        }

        public bool IsDelayed => OrderTime > DateTime.Now;

        public decimal TotalPrice => Pizzas.Sum(p => p.Price);

        public Order()
        {
            OrderTime = DateTime.Now;
        }

        public void AddPizza(Pizza pizza)
        {
            Pizzas.Add(pizza ?? throw new ArgumentNullException(nameof(pizza)));
        }

        public void RemovePizza(Pizza pizza)
        {
            Pizzas.RemoveAll(p => p.Equals(pizza));
        }

        public bool Equals(Order other) => base.Equals(other);

        public override string ToString()
        {
            Console.WriteLine("\n----------------------------------\n");
            var pizzas = string.Join("\n", Pizzas.Select(p => p.ToString()));
            var scheduled = ScheduledTime.HasValue
                ? $"\nЗапланировано на: {ScheduledTime:dd.MM.yyyy HH:mm}"
                : "";

            string orderDate = OrderTime.ToString("dd.MM.yyyy HH:mm");
            string status = IsDelayed ? "[Отложенный]" : null;

            return $"Заказ #{Id}\nДата: {orderDate}{scheduled}\nПиццы:\n{pizzas}\nКомментарий: {Comment}\nСумма: {TotalPrice} руб.";
        }
    }
}