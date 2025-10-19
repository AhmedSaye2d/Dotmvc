using Microsoft.AspNetCore.Mvc.Filters;
using System;

namespace Dotmvc.Filter
{
    public class MyCustomFilter : Attribute,IActionFilter
    {
        public void OnActionExecuted(ActionExecutedContext context)
        {
            throw new NotImplementedException();
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            throw new NotImplementedException();
        }
    }
}