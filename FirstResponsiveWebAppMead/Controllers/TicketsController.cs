using FirstResponsiveWebAppMead.Data;
using FirstResponsiveWebAppMead.Models;
using Microsoft.AspNetCore.Mvc;

namespace FirstResponsiveWebAppMead.Controllers
{
    public class TicketsController : Controller
    {
        private readonly TicketContext context;

        public TicketsController(TicketContext ctx)
        {
            context = ctx;
        }

        public IActionResult Index()
        {
            return View(context.Tickets.ToList());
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
                context.Tickets.Add(ticket);
                context.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(ticket);
        }

        public IActionResult Edit(int id)
        {
            var ticket = context.Tickets.Find(id);

            if (ticket == null)
                return NotFound();

            return View(ticket);
        }

        [HttpPost]
        public IActionResult Edit(Ticket ticket)
        {
            if (ModelState.IsValid)
            {
                var existingTicket = context.Tickets.Find(ticket.Id);

                if (existingTicket == null)
                    return NotFound();

                existingTicket.Name = ticket.Name;
                existingTicket.Description = ticket.Description;
                existingTicket.SprintNumber = ticket.SprintNumber;
                existingTicket.PointValue = ticket.PointValue;
                existingTicket.Status = ticket.Status;

                context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(ticket);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var ticket = context.Tickets.Find(id);

            if (ticket != null)
            {
                context.Tickets.Remove(ticket);
                context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}
