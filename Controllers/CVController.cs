using System.Diagnostics;
using CVWebsite.Models;
using Microsoft.AspNetCore.Mvc;


namespace CVWebsite.Controllers
{
    public class CVController : Controller
    {    
   
        public IActionResult Index()
        { 
            var cvData = GetCVData();
            return View(cvData);

        }

        
        public IActionResult Education()
        {
            var cvData = GetCVData();
            return View(cvData);

        }
        
        public IActionResult Experience()
        {
            var cvData = GetCVData();
            return View(cvData);
        }
        
        public IActionResult Skills()
        {
            var cvData = GetCVData();
            return View(cvData);
        }
        
        public IActionResult TaxCalculator()
        {
            return View();
        }

        [HttpPost]
        public IActionResult TaxCalculator(decimal income, string country)
        {
            var taxCalculator = new TaxCalculation
            {
                TaxRate = GetTaxRate(country),
            };

            taxCalculator.TaxAmount = income * taxCalculator.TaxRate;
            taxCalculator.NetIncome = income - taxCalculator.TaxAmount;
            
            ViewBag.TaxAmount = taxCalculator.TaxAmount;
            ViewBag.TaxRate = taxCalculator.TaxRate;
            ViewBag.TaxResult = $"The estimated tax amount is: {taxCalculator.TaxAmount:C}, Net Income:  {taxCalculator.NetIncome:C}";

            return View();
        }

        private static decimal GetTaxRate(string country)
        {
            return country switch
            {
                "Nigeria" => 0.2m,
                "USA" => 0.25m,
                "UK" => 0.22m,
                _ => 0.2m
            };

            
        }

        private static CVData GetCVData() =>
          
            new CVData
            {
                Name = "Chidinma, Ezenwaka Peace",
                GitHubLink = "https://github.com/WFWITTY",
                Title = "Software Developer",
                Summary = "Entry-level software developer with expertise in C#, ASP.NET Core, and web development.",
                Education = new List<Education>
                {
                    new Education
                    {
                        Degree = "B.Sc. in Human Physiology",
                        Institution = "UNIVERSITY OF NIGERIA, ENUGU CAMPUS",
                        GraduationYear = "2024"
                    }
                },
                Experience = new List<Experience>
                {
                   new Experience
                   {
                       Company = "Odyssey Educational Foundation",
                       Role = "Intern",
                       StartYear = 2026,
                       EndYear = "Currently there",
                       Description = "Working currently as a volunteer"
                   },
                },
                Skills = new List<Skill>
                {
                    new Skill { Name = "C#" },
                    new Skill { Name = "ASP.NET Core" },
                    new Skill { Name = "COPYWRITING" }
                }
            };

    }
}