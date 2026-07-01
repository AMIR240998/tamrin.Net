using tamrin1.Models;

namespace tamrin1.InterFaces;

public interface IProductService
{
    public void Add(ProductsDto product);
    public void Delete(int id);
    public ProductsDto GetProduct(int id);
    public void Update(ProductsDto product, int id);
}