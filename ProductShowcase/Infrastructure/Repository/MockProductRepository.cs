using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ProductShowcase.Abstractions;
using ProductShowcase.Models;

namespace ProductShowcase.Infrastructure.Repository;

public class MockProductRepository : IProductRepository
{
    public async Task<IEnumerable<Product>> GetProductsAsync()
    {
        await Task.Delay(100).ConfigureAwait(false);

        return new List<Product>
        {
            new("Ноутбук",    "Комп'ютери", "laptop.jpg"),
            new("Монітор",    "Дисплеї",    "monitor.jpg"),
            new("Клавіатура", "Периферія",  "keyboard.jpg"),
            new("Миша",       "Периферія",  "mouse.jpg"),
            new("Навушники",  "Аудіо",      "headphones.jpg"),
        };
    }
}