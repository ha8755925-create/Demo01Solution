using Demo01.Models;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography.X509Certificates;

namespace Demo01.Controllers
{
    [Route(template:"/Test/[action]")]
    public class ProductsController : Controller
    {
        //BaseUrl/Products/Index
        public ViewResult Index()
        {
            //var result = new ViewResult();
            //return result;
            return View();
            //return RedirectToRoute(routeName: "Members");
        }

        //BaseUrl/Products/GetProductJson
        //BaseUrl/Json
        // [HttpGet(template:"Json")]
        public JsonResult GetJsonData()
        {
            var products = new List<Product>
            {
                new Product(){ Id = 1, Name = "Labtop"},
                new Product(){ Id = 2, Name = "Pc"},
                new Product(){ Id = 3, Name = "Ps"},
                new Product(){ Id = 4, Name = "Conditioner"}
            };
            return Json(products);
        }


        //BaseUrl/Products/GetProducts/0
        //BaseUrl/ProductCode/1
       // [HttpGet(template:"ProductCode/{id}")]
        public IActionResult GetProducts(int id)
        {
            if (id == 0)
            {
                return BadRequest();
            }

            if (id != 3)
            { 
            return NotFound();
            }

            var products = new List<Product>
            {
                new Product(){ Id = 1, Name = "Labtop"},
                new Product(){ Id = 2, Name = "Pc"},
                new Product(){ Id = 3, Name = "Ps"},
                new Product(){ Id = 4, Name = "Conditioner"}
            };
            return Json(products);
        }
        //BaseUrl/Products/Redirect
          public RedirectToActionResult Redirect()
          { 
            return RedirectToAction(nameof(GetProducts));

          }
        


        //BaseUrl/Products/RedirectToFaceBook
        public RedirectResult RedirectToFaceBook()
        {
            return Redirect(url:"https://www.facebook.com");
        }



        //BaseUrl/Products/content
        public ContentResult content()
        {
            return Content("<h1>Hello from system</h1>", contentType:"text/html");

        }

        //BaseUrl/Products/DownloadFile
        public FileResult DownloadFile()
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "css", "site.css");
            var fileBytes = System.IO.File.ReadAllBytes(filePath);
            return File(fileBytes,contentType:"text/css",fileDownloadName:"Mycss.css");

        }


    }
}
    

