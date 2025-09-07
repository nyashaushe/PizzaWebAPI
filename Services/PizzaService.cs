using PizzaWebAPI.Models;

namespace PizzaWebAPI.Services
{
    public static class PizzaService
    {
        static List<Pizza> Pizzas { get; }
        static int nextId = 4;

        static PizzaService()
        {
            Pizzas = new List<Pizza>
            {
                new Pizza { Id = 1, Name = "Classic Italian", IsGlutenFree = false, Price = 12.99m, 
                           Description = "Traditional Italian pizza with fresh basil", 
                           Toppings = new List<string> { "Tomato Sauce", "Mozzarella", "Basil" } },
                new Pizza { Id = 2, Name = "Veggie", IsGlutenFree = true, Price = 14.99m, 
                           Description = "Fresh vegetables on gluten-free crust", 
                           Toppings = new List<string> { "Tomato Sauce", "Mozzarella", "Bell Peppers", "Mushrooms", "Onions" } },
                new Pizza { Id = 3, Name = "Pepperoni", IsGlutenFree = false, Price = 13.99m, 
                           Description = "Classic pepperoni pizza", 
                           Toppings = new List<string> { "Tomato Sauce", "Mozzarella", "Pepperoni" } }
            };
        }

        public static List<Pizza> GetAll() => Pizzas;

        public static Pizza? Get(int id) => Pizzas.FirstOrDefault(p => p.Id == id);

        public static void Add(Pizza pizza)
        {
            pizza.Id = nextId++;
            Pizzas.Add(pizza);
        }

        public static void Delete(int id)
        {
            var pizza = Get(id);
            if (pizza is not null)
                Pizzas.Remove(pizza);
        }

        public static void Update(Pizza pizza)
        {
            var index = Pizzas.FindIndex(p => p.Id == pizza.Id);
            if (index == -1)
                return;

            Pizzas[index] = pizza;
        }
    }
}
