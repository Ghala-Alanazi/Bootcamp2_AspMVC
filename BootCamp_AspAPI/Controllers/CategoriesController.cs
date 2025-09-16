using Bootcamp2_AspMVC.Data;
using Bootcamp2_AspMVC.Dtos;
using Bootcamp2_AspMVC.Models;
using Bootcamp2_AspMVC.Repository.Base;
using Microsoft.AspNetCore.Mvc;

namespace BootCamp_AspAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {

        private readonly ApplicationDbContext _context;
        private readonly IRepository<Category> _repository;
        private readonly IUnitOfWork _unitOfWork;

        public CategoriesController(IRepository<Category> repository , IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        // ✅ إرجاع جميع الكاتيجوريز مع عدد المنتجات
        [HttpGet("{id:int}")]
        public ActionResult<IEnumerable<CategoryDto>> GetAll(int id = 1)
        {
            var categories = _repository.FindAll()
                .Select(c => new CategoryDto
                {
                    Id = c.Id,
                    uid=c.uid,
                    Name = c.Name,
                    Count = c.Products.Count()
                })
                .Where(c => c.Id >= id)
                .ToList();

            return Ok(categories); // يرجع JSON
        }

        // ✅ GetAll بدون DTO
        [HttpGet("GetAll")]
        public IActionResult GetAllCategories2()
        {
            IEnumerable<Category> category = _repository.FindAll();
            return Ok(category);
        }

        // ✅ البحث عن كاتيجوري بالـ Id
        [HttpGet("GetById/{id:int}")]
        public IActionResult GetById(int id)
        {
            var cate = _repository.FindById(id);
            if (cate == null)
            {
                return NotFound(new { Message = "لا توجد نتائج لهذا الرقم" });
            }

            return Ok(cate);
        }


        [HttpGet("GetByUId/{uid}")]
        public IActionResult GetByUId(string uid)
        {
            var cate = _unitOfWork.RepoCategory.FindByUIdCategory(uid);
            if (cate == null)
            {
                return NotFound(new { Message = "لا توجد نتائج لهذا الرقم" });
            }

            return Ok(cate);
        }
    }
}
