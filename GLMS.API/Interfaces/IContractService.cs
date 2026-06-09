using System.Diagnostics.Contracts;

namespace GLMS.API.Interfaces
{
    public interface IContractService
    {
        Task<List<Contract>> GetAllAsync();
        Task<Contract?> GetByIdAsync(int id);
        Task<Contract> CreateAsync(Contract contract);
        Task UpdateStatusAsyn(int id, string status);
    }
}
