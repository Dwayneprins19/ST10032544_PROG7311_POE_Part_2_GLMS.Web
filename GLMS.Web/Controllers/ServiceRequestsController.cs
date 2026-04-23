using GLMS.Web.Data;
using GLMS.Web.Models;
using GLMS.Web.Services;
using GLMS.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net.Http.Headers;

namespace GLMS.Web.Controllers
{
    public class ServiceRequestsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly CurrencyService _currencyService;

        public ServiceRequestsController(AppDbContext context, CurrencyService currencyService)
        {
            _context = context;
            _currencyService = currencyService;
        }

        public async Task<IActionResult> Index()
        {
            var requests = await _context.ServiceRequests
                .Include(sr => sr.Contract)
                    .ThenInclude(c => c!.Client)
                .OrderByDescending(sr => sr.CreatedAt)
                .ToListAsync();

            return View(requests);
        }

        public async Task<IActionResult> Create(int contractId)
        {
            var contract = await _context.Contracts
                .Include(c => c.Client)
                .FirstOrDefaultAsync(c => c.Id == contractId);

            if (contract == null) return NotFound();

            if (contract.Status == ContractStatus.Expired || contract.Status == ContractStatus.OnHold)
            {
                TempData["Error"] = $"This servicerequest cannot be created as the contract is '{contract.Status}'. " +
                    "Active or Draft contract will be the only contracts that can aceept a new service requests.";
                return RedirectToAction("Details", "Contracts", new { id = contractId });
            }

            var rate = await _currencyService.GetUsedToZarRateAsync();

            var vm = new ServiceRequestCreateViewModel
            {
                ContractId = contractId,
                CurrentExchangeRate = rate,
                ContractClientName = contract.Client?.Name ?? "Unknown",
                ContractServiceLevel = contract.ServiceLevel
            };


            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ServiceRequestCreateViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                vm.CurrentExchangeRate = await _currencyService.GetUsedToZarRateAsync();
                var contractInfo = await _context.Contracts
                    .Include(c => c.Client)
                    .FirstOrDefaultAsync(c => c.Id == vm.ContractId);
                vm.ContractClientName = contractInfo?.Client?.Name ?? "";
                vm.ContractServiceLevel = contractInfo?.ServiceLevel ?? "";
                return View(vm);
            }

            var contract = await _context.Contracts.FindAsync(vm.ContractId);
            if (contract == null) return NotFound();

            if (contract.Status == ContractStatus.Expired || contract.Status == ContractStatus.OnHold)
            {
                TempData["Error"] = "The status of the contract was changed before the submission. Service request has been rejected";
                return RedirectToAction("Details", "Contracts", new { id = vm.ContractId });
            }

            var zarAmount = CurrencyService.ConvertUsdToZar(vm.CostUSD, vm.CurrentExchangeRate);

            var request = new ServiceRequest
            {
                ContractId = vm.ContractId,
                Description = vm.Description,
                OriginalCostUSD = vm.CostUSD,
                ExchangeRateUsed = vm.CurrentExchangeRate,
                CostInZAR = zarAmount,
                Status = ServiceRequestStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            _context.ServiceRequests.Add(request);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Service request for contract successfully created. Cost: R{zarAmount:N2} (at rate {vm.CurrentExchangeRate:F4})";
            return RedirectToAction("Details", "Contracts", new { id = vm.ContractId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, ServiceRequestStatus newStatus)
        {
            var request = await _context.ServiceRequests.FindAsync(id);
            if (request == null) return NotFound();

            request.Status = newStatus;
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Service request status updated to '{newStatus}'.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var request = await _context.ServiceRequests
                .Include(sr => sr.Contract)
                    .ThenInclude(c => c.Client)
                .FirstOrDefaultAsync(sr => sr.Id == id);

            if (request == null) return NotFound();
            return View(request);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var request = await _context.ServiceRequests
                .Include(sr => sr.Contract)
                .FirstOrDefaultAsync(sr => sr.Id == id);

            if (request == null) return NotFound();

            var contractId = request.ContractId;
            _context.ServiceRequests.Remove(request);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Service request deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
