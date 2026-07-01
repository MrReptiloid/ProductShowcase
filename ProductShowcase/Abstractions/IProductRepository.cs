using System.Collections.Generic;
using System.Threading.Tasks;
using ProductShowcase.Models;

namespace ProductShowcase.Abstractions;

public interface IProductRepository
{
    Task<IEnumerable<Product>> GetProductsAsync();
}