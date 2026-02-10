using System.Web;
using System.Web.Optimization;

namespace WebSite
{
    public class BundleConfig
    {
        // For more information on bundling, visit https://go.microsoft.com/fwlink/?LinkId=301862
        public static void RegisterBundles(BundleCollection bundles)
        {
            bundles.Add(new ScriptBundle("~/bundles/jquery").Include(
                        "~/Scripts/jquery-{version}.js"));

            bundles.Add(new ScriptBundle("~/bundles/jqueryval").Include(
                        "~/Scripts/jquery.validate*"));

            // Use the development version of Modernizr to develop with and learn from. Then, when you're
            // ready for production, use the build tool at https://modernizr.com to pick only the tests you need.
            bundles.Add(new ScriptBundle("~/bundles/modernizr").Include(
                        "~/Scripts/modernizr-*"));

            bundles.Add(new Bundle("~/bundles/bootstrap").Include(
                      "~/Scripts/Bootstrap 4/bootstrap.js",
                      "~/Scripts/bootstrap.js"));

            bundles.Add(new StyleBundle("~/Content/css").Include(
                      "~/Content/Bootstrap 5/bootstrap.css",
                      "~/Content/Bootstrap 4/bootstrap.css",
                      "~/Content/site.css"));


            // Datatable Plugins

            bundles.Add(new StyleBundle("~/Content/Plugin/css").Include(
                      //"~/Content/datatable/css/jquery.dataTables.min.css",
                      "~/Content/datatable/css/jquery.dataTables.css",
                       "~/Content/datatable/css/responsive.dataTables.min.css",
                       //"~/Content/fontawesome-free/css/all.css",
                       "~/Content/datatable/css/buttons.dataTables.min.css"));

            bundles.Add(new StyleBundle("~/Content/Plugin/js").Include(
                      //"~/Content/datatable/js/jquery.dataTables.min.js",
                      "~/Content/datatable/js/jquery.dataTables.js",
                      "~/Content/datatable/js/dataTables.responsive.min.js",
                        //"~/Content/fontawesome-free/js/all.js",
                        "~/Content/datatable/js/dataTables.buttons.min.js"));
        }
    }
}
