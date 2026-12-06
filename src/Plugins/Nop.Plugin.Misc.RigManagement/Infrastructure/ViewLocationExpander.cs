using Microsoft.AspNetCore.Mvc.Razor;
using Nop.Web.Framework.Themes;
using Nop.Web.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


//In theory I think this should allow us to use the default MVC conventions for naming Controller Functions and view names.
//Except I don't know how to get this registered, ServiceCollectionExtensions can't "see" this. Will revert to referencing the file again for now
namespace Nop.Plugin.Misc.RigManagement.Infrastructure
{
    public class ViewLocationExpander : IViewLocationExpander
    {
        private const string THEME_KEY = "RigManagement";
        public void PopulateValues(ViewLocationExpanderContext context)
        {
            //if (context.AreaName?.Equals(AreaNames.Admin) ?? false)
            //    return;

            //var themeContext = (IThemeContext)context.ActionContext.HttpContext.RequestServices.GetService(typeof(IThemeContext));
            //context.Values[THEME_KEY] = themeContext.GetWorkingThemeNameAsync().Result;
        }


        public IEnumerable<string> ExpandViewLocations(ViewLocationExpanderContext context, IEnumerable<string> viewLocations)
        {
            if (context.AreaName == "Admin")
            {
                viewLocations = new[] { 
                    $"/Plugins/{THEME_KEY}/Plugins/Misc.RigManagement/Views/{context.ControllerName}/{context.ViewName}.cshtml",
                    $"/Plugins/{THEME_KEY}/Plugins/Misc.RigManagement/Views/Rigs",
                    $"/Plugins/{THEME_KEY}/Plugins/Misc.RigManagement/Views/RigComponents",
                    $"/Plugins/{THEME_KEY}/Plugins/Misc.RigManagement/Views/Moves",
                    $"/Plugins/{THEME_KEY}/Plugins/Misc.RigManagement/Views/Rigs/{context.ControllerName}/{context.ViewName}.cshtml",
                    $"/Plugins/{THEME_KEY}/Plugins/Misc.RigManagement/Views/RigComponents/{context.ControllerName}/{context.ViewName}.cshtml",
                    $"/Plugins/{THEME_KEY}/Plugins/Misc.RigManagement/Views/Moves/{context.ControllerName}/{context.ViewName}.cshtml",

                }
                
                .Concat(viewLocations);
            }
            else
            {
                #region public side

                if (!context.Values.TryGetValue(THEME_KEY, out string theme)) return viewLocations;
                if (context.ViewName == "Viewname in NOP.web")
                {
                    viewLocations = new[] {
                            $"~/Plugins/Misc.RigManagement/Themes/"+theme+"/Views/{path to viewname}"
                            //$"~/Plugins/Misc.RigManagement/{path to viewname}"
                        }
                        .Concat(viewLocations);
                }

                #endregion
                //viewLocations = new[] { $"/Plugins/PluginName/Views/{context.ControllerName}/{context.ViewName}.cshtml" }.Concat(viewLocations);
            }

            return viewLocations;
        }
    }
}
