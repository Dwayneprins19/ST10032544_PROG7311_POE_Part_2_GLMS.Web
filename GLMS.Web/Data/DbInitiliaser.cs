using GLMS.Web.Models;

namespace GLMS.Web.Data
{
    public static class DbInitiliaser
    {
        public static void Seed(AppDbContext context)
        {
            if (!context.Clients.Any()) return;

            var clients = new[]
            {
                new Client
                {
                    Name = "Meridian Global Trade",
                    Email = "ops@meridianglobal.com",
                    Phone = "+1-212-555-0184",
                    Region = "North America"
                },

                new Client
                {
                    Name = "Eurocargo Partners GmbH",
                    Email = "freight@eurocrago.de",
                    Phone = "+49-30-555-0291",
                    Region = "Europe"
                },

                new Client
                {
                    Name = "Cape Feight Solutions",
                    Email = "logistics@capefreight.co.za",
                    Phone = "+27-21-555-0347",
                    Region = "Africa"
                }
            };

            context.Clients.AddRange(clients);
            context.SaveChanges();

            var sampleContract = new Contract
            {
                ClientId = clients[0].Id,
                StartDate = DateTime.Today.AddMonths(-3),
                EndDate = DateTime.Today.AddMonths(9),
                Status = ContractStatus.Active,
                ServiceLevel = "Premium",
            };

            context.Contracts.Add(sampleContract);
            context.SaveChanges();
        }
    }
}
