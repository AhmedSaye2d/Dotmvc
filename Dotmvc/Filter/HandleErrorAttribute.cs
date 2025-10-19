using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Dotmvc.Filter
{
    public class HandleErrorAttribute : Attribute,IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {
            //ContentResult contentResult=new ContentResult();
            //contentResult.Content = "Some Exption Throw";
            ViewResult viewResult = new ViewResult();
            viewResult.ViewName = "Error";  
            context.Result = viewResult;
        }
    }
}
