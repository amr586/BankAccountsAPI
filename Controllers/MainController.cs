using Microsoft.AspNetCore.Mvc;
using BankAccountsAPI.Data;
using Microsoft.EntityFrameworkCore;

namespace BankAccountsAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MainController : ControllerBase
    {
        private readonly AppDbContext _context;
        public MainController(AppDbContext context) => _context = context;

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _context.Records.ToListAsync());
    }
}
