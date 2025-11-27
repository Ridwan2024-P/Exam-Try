using Exam_Try.EF;
using Exam_Try.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls;


namespace Exam_Try.Controllers
{
    public class DetailsController : Controller
    {
        examEntities db = new examEntities();
        public ActionResult Index()
        {
            var data = db.products.ToList();

            return View(data);
        }
        public ActionResult Category()
        {
            var data1 = db.categories.ToList();
            return View(data1);
        }
        public ActionResult Table()
        {
            Rid rid = new Rid();
            rid.products = db.products.ToList();
            rid.categories = db.categories.ToList();
            return View(rid);
        }
    }
}