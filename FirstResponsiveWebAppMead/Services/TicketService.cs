using FirstResponsiveWebAppMead.Data;
using FirstResponsiveWebAppMead.Models;

namespace FirstResponsiveWebAppMead.Services
{
    public class TicketService : ITicketService
    {
        private readonly TicketContext context;

        public TicketService(TicketContext ctx)
        {
            context = ctx;
        }

        public List<Ticket> GetAll()
        {
            return context.Tickets.ToList();
        }

        public Ticket? GetById(int id)
        {
            return context.Tickets.Find(id);
        }

        public void Add(Ticket ticket)
        {
            context.Tickets.Add(ticket);
            context.SaveChanges();
        }

        public bool Update(Ticket ticket)
        {
            var existingTicket = context.Tickets.Find(ticket.Id);

            if (existingTicket == null)
                return false;

            existingTicket.Name = ticket.Name;
            existingTicket.Description = ticket.Description;
            existingTicket.SprintNumber = ticket.SprintNumber;
            existingTicket.PointValue = ticket.PointValue;
            existingTicket.Status = ticket.Status;

            context.SaveChanges();
            return true;
        }

        public void Delete(int id)
        {
            var ticket = context.Tickets.Find(id);

            if (ticket != null)
            {
                context.Tickets.Remove(ticket);
                context.SaveChanges();
            }
        }
    }
}
