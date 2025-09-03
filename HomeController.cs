using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using updateddetyraep.Models;
using ClosedXML.Excel;
using System.IO;

namespace updateddetyraep.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        private readonly ContactsBookDBContext _context;
        public HomeController(ILogger<HomeController> logger, ContactsBookDBContext context)
        {
            _logger = logger;
            _context = context;
        }


        public IActionResult Index() //method
        {
            return View();
        }

        public IActionResult Contacts(string searchString)
        {
            var contacts = from c in _context.Contacts
                           select c;

            if (!string.IsNullOrEmpty(searchString))
            {
                contacts = contacts.Where(c => c.FirstName.Contains(searchString));
            }

            return View(contacts.ToList());
        }
      /* public IActionResult Contacts() //method

        {
            var allContacts = _context.Contacts.ToList();
            return View(allContacts);
        }
       */



public IActionResult ExportToExcel()
    {
        // Merrkontaktet nga database
        var contacts = _context.Contacts.ToList();

        using (var workbook = new XLWorkbook())
        {
            var worksheet = workbook.Worksheets.Add("Contacts");

         
            worksheet.Cell(1, 1).Value = "Id";
            worksheet.Cell(1, 2).Value = "FirstName";
            worksheet.Cell(1, 3).Value = "LastName";
            worksheet.Cell(1, 4).Value = "Email";
            worksheet.Cell(1, 5).Value = "PhoneNumber";
            worksheet.Cell(1, 6).Value = "Adress";

          
            int row = 2;
            foreach (var c in contacts)
            {
                worksheet.Cell(row, 1).Value = c.Id;
                worksheet.Cell(row, 2).Value = c.FirstName;
                worksheet.Cell(row, 3).Value = c.LastName;
                worksheet.Cell(row, 4).Value = c.Email;
                worksheet.Cell(row, 5).Value = c.PhoneNumber;
                worksheet.Cell(row, 6).Value = c.Adress;
                row++;
            }

            // Krijo stream x download
            using (var stream = new MemoryStream())
            {
                workbook.SaveAs(stream);
                var content = stream.ToArray();
                return File(
                    content,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    "Contacts.xlsx"
                );
            }
        }
    }
    public IActionResult CreateEditContacts(int? id)
        {
            if (id != null)
            {
                var contactInDb = _context.Contacts.SingleOrDefault(contact => contact.Id == id);
                return View(contactInDb);

            }

            return View();
        }

        public IActionResult DeleteContacts(int id)
        {
            var contactInDb = _context.Contacts.SingleOrDefault(contact => contact.Id == id);
            _context.Contacts.Remove(contactInDb);
            _context.SaveChanges();
            return RedirectToAction("Contacts");
        }

        public IActionResult CreateEditContactsForm( Contact model) //method
        {

            if (model.Id == 0)
            {
                _context.Contacts.Add(model);
            }

            else
            {
                _context.Contacts.Update(model);
            }

            _context.SaveChanges();

            return RedirectToAction("Contacts");
        }

       
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
