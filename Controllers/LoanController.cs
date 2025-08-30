using LoanApp.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace LoanApp.Controllers
{
    public class LoanController : Controller
    {
        [HttpGet]
        public ActionResult AddAsset()
        {
            // Mock applicants (normally comes from DB)
            var applicants = new List<ApplicantViewModel>
            {
                new ApplicantViewModel { ApplicantId = 1, Name = "Applicant A" },
                new ApplicantViewModel { ApplicantId = 2, Name = "Applicant B" }
            };

            var model = new AssetViewModel
            {
                Applicants = applicants
            };

            return View(model);
        }

        [HttpPost]
        public ActionResult AddAsset(AssetViewModel model)
        {
            // Shared? (true/false)
            bool shared = model.IsShared;

            // Which applicants selected
            var selectedApplicants = model.Applicants
                                         .Where(a => a.IsSelected)
                                         .ToList();

            // Save asset + applicants to DB (not implemented here)

            return RedirectToAction("Success");
        }

        public ActionResult Success()
        {
            return View();
        }
    }
}
