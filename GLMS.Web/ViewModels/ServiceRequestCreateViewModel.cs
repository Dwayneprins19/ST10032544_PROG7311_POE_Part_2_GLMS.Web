using System.ComponentModel.DataAnnotations;

namespace GLMS.Web.ViewModels
{
    public class ServiceRequestCreateViewModel
    {
        public int ContractId { get; set; }

        [Required]
        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Cost must be greater than zero.")]
        [Display(Name = "Cost (USD)")]
        public decimal CostUSD { get; set; }

        [Display(Name = "Current USD → ZAR Rate")]
        public decimal CurrentExchangeRate { get; set; }

        [Display(Name = "Estimated cost in ZAR")]
        public decimal EstimatedCostInZAR => Math.Round(CostUSD * CurrentExchangeRate, 2);

        public string ContractClientName { get; set; }  = string.Empty;
        public string ContractServiceLevel { get; set; } = string.Empty;
    }
}
