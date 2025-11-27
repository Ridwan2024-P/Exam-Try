using Exam_Try.EF;
using System.Web.Mvc;

namespace Exam_Try.Controllers
{
    public class InsertController : Controller
    {
        examEntities db = new examEntities();

        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Index(product p)
        {
            if (ModelState.IsValid)
            {
                db.products.Add(p);
                db.SaveChanges();
                ViewBag.Message = "Product inserted successfully!";
            }
            return View();
        }
    }
}
