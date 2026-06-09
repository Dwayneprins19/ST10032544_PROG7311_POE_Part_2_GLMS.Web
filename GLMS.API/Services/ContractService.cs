using GLMS.Web.Data;
using System.Diagnostics.Contracts;

namespace GLMS.API.Services
{
    public class ContractService : IContractService
    {
        private readonly AppDbContext _context;

        public ContractService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Contract>> GetAllAsync()
        {
            return await _context.Contracts.ToListAsync();
        }

        public async Task<Contract?> GetByIdAsync(int id)
        {
            return await _context.Contracts.FindAsync(id);
        }

        public async Task<Contract> CreateAsync(Contract contract)
        {
            _context.Contracts.Add(contract);

            await _context.SaveChangesAsync();

            return contract;
        }

        public async Task UpdateStatusAsync(int id, string status)
        {
            var contract = await _context.Contracts.FindAsync(id);

            if (contract == null)
                throw new Exception("Not Found");

            contract.Status = status;

            await _context.SaveChangesAsync();
        }
    }
}
