using GLMS.Web.Data;
using GLMS.Web.Models;
using GLMS.Web.Services;
using GLMS.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Runtime.Intrinsics.X86;

namespace GLMS.Web.Controllers
{
    public class ContractsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly FileService _fileService;

        public ContractsController(AppDbContext context, FileService fileService)
        {
            _context = context;
            _fileService = fileService;
        }

        public async Task<IActionResult> Index()
        {
            var contracts = await _context.Contracts
                .Include(c => c.Client)
                .Include(c => c.ServiceRequests)
                .OrderBy(c => c.StartDate)
                .ToListAsync();

            return View(contracts);
        }

        public async Task<IActionResult> Search(ContractSearchViewModel vm)
        {
            if (vm.HasSearched)
            {
                IQueryable<Contract> query = _context.Contracts
                    .Include(c => c.Client)
                    .Include(c => c.ServiceRequests);

                if (vm.StartDateFrom.HasValue)
                    query = query.Where(c => c.StartDate >= vm.StartDateFrom.Value);

                if (vm.StartDateTo.HasValue)
                    query = query.Where(c => c.StartDate <= vm.StartDateTo.Value);

                if (vm.StatusFilter.HasValue)
                    query = query.Where(c => c.Status == vm.StatusFilter.Value);

                vm.Results = await query.OrderBy(c => c.StartDate).ToListAsync();

            }
            return View(vm);
        }

        public async Task<IActionResult> Details(int id)
        {
            var contract = await _context.Contracts
                .Include(c => c.Client)
                .Include(c => c.ServiceRequests)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (contract == null) return NotFound();
            return View(contract);
        }

        public async Task<IActionResult> Create()
        {
            await PopulateClientDropdownAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Contract contract, IFormFile? signedAgreement)
        {
            if (contract.EndDate <= contract.StartDate)
                ModelState.AddModelError(nameof(Contract.EndDate), "The End date should be after the start date.");

            if (!ModelState.IsValid)
            {
                await PopulateClientDropdownAsync(contract.ClientId);
                return View(contract);
            }

            if (signedAgreement != null && signedAgreement.Length > 0)
            {
                try
                {
                    var (path, fileName) = await _fileService.SaveContractFileAsync(signedAgreement);
                    contract.SignedAgreementPath = path;
                    contract.SignedAgreementFileName = fileName;
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("signedAgreement", ex.Message);
                    await PopulateClientDropdownAsync(contract.ClientId);
                    return View(contract);
                }
            }

            _context.Contracts.Add(contract);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Contract was created successfully.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var contract = await _context.Contracts.FindAsync(id);
            if (contract == null) return NotFound();

            await PopulateClientDropdownAsync(contract.ClientId);
            return View(contract);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Contract contract, IFormFile? signedAgreement)
        {
            if (id != contract.Id) return BadRequest();

            if (contract.EndDate <= contract.StartDate)
                ModelState.AddModelError(nameof(Contract.EndDate), "The End date should be after the start date.");

            if (!ModelState.IsValid)
            {
                await PopulateClientDropdownAsync(contract.ClientId);
                return View(contract);
            }

            if (signedAgreement != null && signedAgreement.Length > 0)
            {
                try
                {
                    if (!string.IsNullOrEmpty(contract.SignedAgreementPath))
                        _fileService.DeleteFile(contract.SignedAgreementPath);
                    
                    var (path, fileName) = await _fileService.SaveContractFileAsync(signedAgreement);
                    contract.SignedAgreementPath = path;
                    contract.SignedAgreementFileName = fileName;
                }
                catch (Exception ex) 
                {
                    ModelState.AddModelError("signedAgreement", ex.Message);
                    await PopulateClientDropdownAsync(contract.ClientId);
                    return View(contract);
                }
            }

            _context.Update(contract);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Contract was updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var contract = await _context.Contracts
                .Include(c => c.Client)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (contract == null) return NotFound();
            return View(contract);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var contract = await _context.Contracts.FindAsync(id);
            if (contract != null) 
            {
                if (!string.IsNullOrEmpty(contract.SignedAgreementPath))
                    _fileService.DeleteFile(contract.SignedAgreementPath);

                _context.Contracts.Remove(contract);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Contract was deleted successfully.";
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Download(int id)
        {
            var contract = await _context.Contracts.FindAsync(id);

            if (contract == null || string.IsNullOrEmpty(contract.SignedAgreementPath))
                return NotFound("There has been no signed agreement contract found.");

            var wwwrootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            var fullPath = Path.Combine(wwwrootPath, contract.SignedAgreementPath.TrimStart('/'));

            if (!System.IO.File.Exists(fullPath))
                return NotFound("The signed agreement file does not exist on the server.");

            var fileBytes = await System.IO.File.ReadAllBytesAsync(fullPath);
            var displayName = contract.SignedAgreementFileName ?? "signed_agreement.pdf";

            return File(fileBytes, "application/pdf", displayName);
        }

        private async Task PopulateClientDropdownAsync(int? selectedClientId = null)
        {
            var clients = await _context.Clients
                .OrderBy(c => c.Name)
                .ToListAsync();
            ViewBag.Clients = new SelectList(clients, "Id", "Name", selectedClientId);
        }
    }
}
