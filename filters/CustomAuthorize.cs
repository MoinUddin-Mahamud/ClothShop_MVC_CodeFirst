using Microsoft.AspNet.Identity;
using MVC_CodeFirst.Models;
using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace MVC_CodeFirst.filters
{
    public class CustomAuthorize : AuthorizeAttribute
    {
        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            // Not logged in → send to Login
            if (!filterContext.HttpContext.User.Identity.IsAuthenticated)
            {
                filterContext.Result = new RedirectToRouteResult(
                    new RouteValueDictionary(new { controller = "Account", action = "Login" })
                );
                return;
            }

            // Admin always has full access
            if (filterContext.HttpContext.User.IsInRole("Admin"))
            {
                return;
            }

            var controller = filterContext.ActionDescriptor.ControllerDescriptor.ControllerName;
            var action     = filterContext.ActionDescriptor.ActionName;
            var user       = filterContext.HttpContext.User;

            using (var db = new ApplicationDbContext())
            {
                var userId  = user.Identity.GetUserId();
                var userObj = db.Users.Find(userId);

                if (userObj == null)
                {
                    filterContext.Result = new RedirectToRouteResult(
                        new RouteValueDictionary(new { controller = "Account", action = "Login" })
                    );
                    return;
                }

                var userRoles = userObj.Roles.Select(r => r.RoleId).ToList();

                bool hasPermission = db.RolePermissions.Any(p =>
                    userRoles.Contains(p.RoleId) &&
                    p.ControllerName == controller &&
                    p.ActionName == action);

                if (!hasPermission)
                {
                    // Do NOT sign the user out — they are authenticated, just not authorised.
                    // Redirect to a dedicated Access Denied page so they can navigate back.
                    filterContext.Controller.TempData["ErrorMessage"] =
                        "You do not have permission to access that page.";

                    filterContext.Result = new RedirectToRouteResult(
                        new RouteValueDictionary(new { controller = "Account", action = "AccessDenied" })
                    );
                }
            }
        }
    }
}