using Microsoft.AspNetCore.Mvc;

namespace FirstResponsiveWebAppMead.ViewComponents
{
    public class TicketStatusViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(string status)
        {
            ViewBag.Status = status;

            switch (status)
            {
                case "To Do":
                    ViewBag.StatusClass = "status-todo";
                    break;

                case "In Progress":
                    ViewBag.StatusClass = "status-progress";
                    break;

                case "QA":
                    ViewBag.StatusClass = "status-qa";
                    break;

                case "Done":
                    ViewBag.StatusClass = "status-done";
                    break;

                default:
                    ViewBag.StatusClass = "status-todo";
                    break;
            }

            return View();
        }
    }
}
