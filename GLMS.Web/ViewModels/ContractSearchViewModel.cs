using GLMS.Web.Models;
using System.ComponentModel.DataAnnotations;

namespace GLMS.Web.ViewModels
{
    public class ContractSearchViewModel
    {
        [DataType(DataType.Date)]
        [Display(Name = "From Date")]
        public DateTime? StartDateFrom { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "To Date")]
        public DateTime? StartDateTo { get; set; }
        public ContractStatus? StatusFilter { get; set; } 
        public List<Contract> Results { get; set; }
        public bool HasSearched { get; set; } = false;
    }
}
