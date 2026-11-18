using FirstResponsiveWebAppMead.Data;
using FirstResponsiveWebAppMead.Models;
using FirstResponsiveWebAppMead.Services;
using Microsoft.AspNetCore.Mvc;

namespace FirstResponsiveWebAppMead.Controllers
{
    public class TicketsController : Controller
    {
        private readonly ITicketService ticketService;

        public TicketsController(ITicketService service)
        {
            ticketService = service;
        }

        public IActionResult Index()
        {
            return View(ticketService.GetAll());
        }

        public IActionResult Create()
        {
            return View(new Ticket { Status = "To Do"});
        }

        [HttpPost]
        public IActionResult Create(Ticket ticket)
        {
            if (ModelState.IsValid)
            {
                ticketService.Add(ticket);
                return RedirectToAction("Index");
            }

            return View(ticket);
        }

        public IActionResult Edit(int id)
        {
            var ticket = ticketService.GetById(id);

            if (ticket == null)
                return NotFound();

            return View(ticket);
        }

        [HttpPost]
        public IActionResult Edit(Ticket ticket)
        {
            if (ModelState.IsValid)
            {
                if (!ticketService.Update(ticket))
                    return NotFound();

                return RedirectToAction("Index");
            }

            return View(ticket);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            ticketService.Delete(id);

            return RedirectToAction("Index");
        }
    }
}
