using FirstResponsiveWebAppMead.Models;

namespace FirstResponsiveWebAppMead.Services
{
    public interface ITicketService
    {
        List<Ticket> GetAll();
        Ticket? GetById(int id);
        void Add(Ticket ticket);
        bool Update(Ticket ticket);
        void Delete(int id);
    }
}
