using Microsoft.AspNetCore.Mvc;
using tamrin1.InterFaces;
using tamrin1.Models;

namespace tamrin1.Controllers;
[ApiController]
[Route("api/[controller]")]
public class ProductControllers(IProductService productService) : ControllerBase
{
    [HttpPost]
    public ActionResult Add(ProductsDto product)
    {
        productService.Add(product);
        return Ok();
    }
    [HttpDelete]
    public ActionResult Delete(int id)
    {
        productService.Delete(id);
        return Ok();
    }
    [HttpGet]
    public ProductsDto GetProducts(int id)
    {
        var result = productService.GetProduct(id);
        return result;
    }
    [HttpPut]
    public ActionResult Update(ProductsDto product,int id)
    {
        productService.Update(product,id);
        return Ok();
    }
}