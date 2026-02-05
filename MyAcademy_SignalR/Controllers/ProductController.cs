using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using MyAcademy_SignalR.Hubs;
using MyAcademy_SignalR.Models;

namespace MyAcademy_SignalR.Controllers
{
    public class ProductController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IHubContext<ProductHub> _hubContext;

        public ProductController(AppDbContext context, IHubContext<ProductHub> hubContext)
        {
            _context = context;
            _hubContext = hubContext;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult GetProducts()
        {
            var products = _context.Products.ToList();
            return Ok(products);
        }

        [HttpPost]
        public async Task<IActionResult> Create(string name, decimal price)
        {
            var product = new Product
            {
                Name = name,
                Price = price
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            await _hubContext.Clients.All.SendAsync("ReceiveProduct", product);

            return Ok();

        }
    }
}
