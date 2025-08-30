using System.Collections.Generic;

namespace LoanApp.Models
{
    public class AssetViewModel
    {
        public string CarModel { get; set; }
        public bool IsShared { get; set; }
        public List<ApplicantViewModel> Applicants { get; set; }
    }
}
