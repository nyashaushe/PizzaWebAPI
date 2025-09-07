using PizzaWebAPI.Models;
using PizzaWebAPI.Services;
using System.Text.Json;

namespace PizzaWebAPI
{
    public class TestProgram
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Pizza Web API - CRUD Operations Demo");
            Console.WriteLine("====================================");
            
            // Display initial pizzas
            Console.WriteLine("\n=== Initial Pizza List ===");
            DisplayAllPizzas();
            
            // Add a new pizza (Assignment requirement)
            Console.WriteLine("\n=== Adding New Pizza (Assignment Requirement) ===");
            var newPizza = new Pizza
            {
                Name = "Supreme Deluxe",
                IsGlutenFree = false,
                Price = 18.99m,
                Description = "Loaded with pepperoni, sausage, bell peppers, onions, and mushrooms",
                Toppings = new List<string> { "Tomato Sauce", "Mozzarella", "Pepperoni", "Sausage", "Bell Peppers", "Onions", "Mushrooms" }
            };
            
            PizzaService.Add(newPizza);
            Console.WriteLine($"Added: {newPizza.Name} - {newPizza.Description} - {newPizza.Price:C}");
            
            // Display updated list
            Console.WriteLine("\n=== Updated Pizza List (Including New Pizza) ===");
            DisplayAllPizzas();
            
            // Demonstrate GET by ID
            Console.WriteLine("\n=== Get Pizza by ID (ID = 2) ===");
            var pizza = PizzaService.Get(2);
            if (pizza != null)
            {
                DisplayPizza(pizza);
            }
            
            // Demonstrate UPDATE
            Console.WriteLine("\n=== Updating Pizza (ID = 1) ===");
            var updatePizza = PizzaService.Get(1);
            if (updatePizza != null)
            {
                updatePizza.Price = 13.99m;
                updatePizza.Description = "Updated: Traditional Italian pizza with fresh basil - Now with extra cheese!";
                PizzaService.Update(updatePizza);
                Console.WriteLine($"Updated pizza ID 1 - New price: {updatePizza.Price:C}");
                Console.WriteLine($"Updated description: {updatePizza.Description}");
            }
            
            // Display final list
            Console.WriteLine("\n=== Final Pizza List (After Updates) ===");
            DisplayAllPizzas();
            
            // Demonstrate DELETE
            Console.WriteLine("\n=== Deleting Pizza (ID = 3) ===");
            var pizzaToDelete = PizzaService.Get(3);
            if (pizzaToDelete != null)
            {
                Console.WriteLine($"Deleting: {pizzaToDelete.Name}");
                PizzaService.Delete(3);
            }
            
            // Display final list after deletion
            Console.WriteLine("\n=== Final Pizza List (After Deletion) ===");
            DisplayAllPizzas();
            
            Console.WriteLine("\n=== CRUD Operations Summary ===");
            Console.WriteLine("✓ CREATE: Added 'Supreme Deluxe' pizza");
            Console.WriteLine("✓ READ: Retrieved all pizzas and individual pizza by ID");
            Console.WriteLine("✓ UPDATE: Modified pizza ID 1 price and description");
            Console.WriteLine("✓ DELETE: Removed pizza ID 3 (Pepperoni)");
            
            Console.WriteLine("\nWeb API endpoints would be:");
            Console.WriteLine("GET    /api/pizza       - Get all pizzas");
            Console.WriteLine("GET    /api/pizza/{id}  - Get pizza by ID");
            Console.WriteLine("POST   /api/pizza       - Create new pizza");
            Console.WriteLine("PUT    /api/pizza/{id}  - Update existing pizza");
            Console.WriteLine("DELETE /api/pizza/{id}  - Delete pizza");
        }
        
        private static void DisplayAllPizzas()
        {
            var pizzas = PizzaService.GetAll();
            Console.WriteLine($"Total pizzas: {pizzas.Count}");
            
            foreach (var pizza in pizzas)
            {
                DisplayPizza(pizza);
            }
        }
        
        private static void DisplayPizza(Pizza pizza)
        {
            Console.WriteLine($"ID: {pizza.Id}");
            Console.WriteLine($"  Name: {pizza.Name}");
            Console.WriteLine($"  Price: {pizza.Price:C}");
            Console.WriteLine($"  Gluten Free: {(pizza.IsGlutenFree ? "Yes" : "No")}");
            Console.WriteLine($"  Description: {pizza.Description}");
            Console.WriteLine($"  Toppings: {string.Join(", ", pizza.Toppings)}");
            Console.WriteLine();
        }
    }
}
