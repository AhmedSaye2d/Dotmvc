using Dotmvc.Filter;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Dotmvc.Controllers
{
  // [HandleErrorAttribute]
    public class FilterController : Controller
    {
        [Authorize]
        public IActionResult Index()
        {
           throw new Exception("Ex frist index");
        }
    }
}
 