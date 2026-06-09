using GLMS.API.Interfaces;
using Microsoft.AspNetCore.Mvc;


namespace GLMS.API.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class ContractsController : ControllerBase
    {
        private readonly IContractService _service;

        public ContractsController(IContractService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetContracts()
        {
            return Ok(await _service.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetContract(int id)
        {
            var contract = await _service.GetByIdAsync(id);

            if (contract == null)
                return NotFound();

            return Ok(contract);
        }

        [HttpPost]
        public async Task<IActionResult> CreateContract(ContractsController contracts)
        {
            var result = await _service.CreateAsync(contracts);
            return Ok(result);
        }
    }
}
