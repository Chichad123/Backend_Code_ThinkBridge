using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace BuggyApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InvoiceController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetInvoice()
        {
            // Provide a sample invoice so the frontend can render it.
            var items = new List<Item>
            {
                new Item { name = "Widget A", price = 19.99 },
                new Item { name = "Widget B", price = 9.50 }
            };

            // Return OK with items
            return Ok(new { items = items, invoiceId = 1, customer = "John Doe" });
        }

        public class Item
        {
            public string name { get; set; }
            public double price { get; set; }
        }
    }
}
