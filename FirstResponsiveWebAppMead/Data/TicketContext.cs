using FirstResponsiveWebAppMead.Models;
using Microsoft.EntityFrameworkCore;

namespace FirstResponsiveWebAppMead.Data
{
    public class TicketContext : DbContext
    {
        public TicketContext(DbContextOptions<TicketContext> options)
            : base(options)
        {
        }

        public DbSet<Ticket> Tickets { get; set; }
    }
}
