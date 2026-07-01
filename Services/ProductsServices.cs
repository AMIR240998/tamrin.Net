using tamrin1.InterFaces;
using tamrin1.Models;

namespace tamrin1.Services;

public class ProductsServices : IProductService
{
    private static readonly List<ProductsDto> List = [];
    
    public void Add(ProductsDto product)
    {
        List.Add(product);
    }

    public void Delete(int id)
    {
        for (int i = 0; i < List.Count; i++)
        {
            if(List[i].Id == id)
                List.RemoveAt(i);
        }
    }

    public ProductsDto GetProduct(int id)
    {
        int index = -1;
        for (int i = 0; i < List.Count; i++)
        {
            if (List[i].Id == id)
            {
                index = i;
                break;
            }
        }
        return List[index];
    }

    public void Update(ProductsDto product, int id)
    {
        for (int i = 0; i < List.Count; i++)
        {
            if (List[i].Id == id)
            {
                List[i].Id = product.Id;
                List[i].Title = product.Title;
                List[i].Price = product.Price;
            }
        }
    }
}