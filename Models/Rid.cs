using Exam_Try.EF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Exam_Try.Models
{
    public class Rid
    {
      public List<product> products { get; set; }
      public List<category> categories {  get; set; }
    }
}