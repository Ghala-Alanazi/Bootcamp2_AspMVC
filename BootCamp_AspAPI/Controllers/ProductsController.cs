using Bootcamp2_AspMVC.Dtos;
using Bootcamp2_AspMVC.Models;
using Bootcamp2_AspMVC.Repository.Base;
using Microsoft.AspNetCore.Mvc;

namespace BootCamp_AspAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _env;

        public ProductsController(IUnitOfWork unitOfWork, IWebHostEnvironment env)
        {
            _unitOfWork = unitOfWork;
            _env = env;
        }

        // ✅ إرجاع المنتجات مع بيانات الكاتيجوري
        [HttpGet("GetWithCategory")]
        public ActionResult<IEnumerable<ProductDto>> GetAllWithCategory()
        {
            var products = _unitOfWork.Products.FindAll()
                .Select(p => new ProductDto
                {
                    Id = p.Id,
                    ProductName = p.ProductName,
                    Price = p.Price,
                    CategoryName = p.Category != null ? p.Category.Name : "بدون فئة"
                })
                .ToList();

            return Ok(products);
        }

        // ✅ إرجاع جميع المنتجات بدون DTO
        [HttpGet("GetAll")]
        public IActionResult GetAllProducts()
        {
            var products = _unitOfWork.Products.FindAllproducts();
            return Ok(products);
        }

        // ✅ البحث عن منتج بالآيدي
        [HttpGet("GetById/{id:int}")]
        public IActionResult GetById(int id)
        {
            var product = _unitOfWork.Products.FindById(id);

            if (product == null)
            {
                return NotFound(new { Message = "لا توجد نتائج لهذا الرقم" });
            }

            return Ok(product);
        }


        [HttpGet("GetByUId/{uid}")]
        public IActionResult GetByUId(string uid)
        {
            var cate = _unitOfWork.Products.FindByUIdproduct(uid);
            if (cate == null)
            {
                return NotFound(new { Message = "لا توجد نتائج لهذا الرقم" });
            }

            return Ok(cate);
        }
    }
}
