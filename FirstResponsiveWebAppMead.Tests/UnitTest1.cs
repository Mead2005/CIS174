using FirstResponsiveWebAppMead.Data;
using FirstResponsiveWebAppMead.Models;
using FirstResponsiveWebAppMead.Services;
using Microsoft.EntityFrameworkCore;

namespace FirstResponsiveWebAppMead.Tests
{
    public class UnitTest1
    {
        private TicketContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<TicketContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new TicketContext(options);
        }

        [Fact]
        public void AddTicket_SavesTicket()
        {
            using var context = CreateContext();
            var service = new TicketService(context);

            var ticket = new Ticket
            {
                Name = "Test Ticket",
                Description = "Testing ticket creation",
                SprintNumber = 1,
                PointValue = 5,
                Status = "To Do"
            };

            service.Add(ticket);

            Assert.Single(context.Tickets);
        }

        [Fact]
        public void GetById_ReturnsTicket()
        {
            using var context = CreateContext();

            context.Tickets.Add(new Ticket
            {
                Name = "Test Ticket",
                Description = "Test description",
                SprintNumber = 1,
                PointValue = 5,
                Status = "To Do"
            });

            context.SaveChanges();

            var service = new TicketService(context);
            var ticket = service.GetById(1);

            Assert.NotNull(ticket);
            Assert.Equal("Test Ticket", ticket.Name);
        }

        [Fact]
        public void Delete_RemovesTicket()
        {
            using var context = CreateContext();

            context.Tickets.Add(new Ticket
            {
                Name = "Test Ticket",
                Description = "Test description",
                SprintNumber = 1,
                PointValue = 5,
                Status = "To Do"
            });

            context.SaveChanges();

            var service = new TicketService(context);
            service.Delete(1);

            Assert.Empty(context.Tickets);
        }
    }
}