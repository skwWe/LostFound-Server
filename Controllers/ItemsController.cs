// Controllers/ItemsController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LostFound.API.Models;
using LostFound.API.DTOs;

namespace LostFound.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ItemsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public ItemsController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ItemResponse>>> GetItems()
        {
            var items = await _context.Items
                .Include(i => i.User)
                .OrderByDescending(i => i.CreatedAt)
                .Select(i => new ItemResponse
                {
                    Id = i.Id,
                    Title = i.Title,
                    DateLost = i.Datelost,  // Теперь типы совпадают
                    AddressLost = i.Adresslost,
                    ImageUrl = i.Imageurl,
                    Description = i.Description,
                    Status = i.Status,
                    CreatedAt = i.CreatedAt,  // Теперь типы совпадают
                    User = i.User != null ? new UserResponse
                    {
                        Id = i.User.Id,
                        Name = i.User.Name,
                        PhoneNumber = i.User.Phonenumber,
                        CreatedAt = i.User.CreatedAt,
                        IsVerified = i.User.Isverified,
                    } : null
                })
                .ToListAsync();

            return Ok(items);
        }

        [HttpPost]
        public async Task<ActionResult<ItemResponse>> CreateItem([FromForm] CreateItemRequest request)
        {
            // Проверяем существование пользователя
            var user = await _context.Users.FindAsync(request.UserId);
            if (user == null)
            {
                return BadRequest("User not found");
            }

            string imageUrl = "default.jpg";
            if (request.Image != null)
            {
                imageUrl = await SaveImage(request.Image);
            }

            var item = new Item
            {
                Title = request.Title,
                Datelost = request.DateLost,  // Прямое присвоение DateOnly
                Adresslost = request.AddressLost,
                Imageurl = imageUrl,
                Description = request.Description,
                Status = "active",
                CreatedAt = DateOnly.FromDateTime(DateTime.UtcNow),  // Конвертируем DateTime в DateOnly
                Userid = request.UserId
            };

            _context.Items.Add(item);
            await _context.SaveChangesAsync();

            await _context.Entry(item).Reference(i => i.User).LoadAsync();

            var response = new ItemResponse
            {
                Id = item.Id,
                Title = item.Title,
                DateLost = item.Datelost,
                AddressLost = item.Adresslost,
                ImageUrl = item.Imageurl,
                Description = item.Description,
                Status = item.Status,
                CreatedAt = item.CreatedAt,
                User = new UserResponse
                {
                    Id = user.Id,
                    Name = user.Name,
                    PhoneNumber = user.Phonenumber,
                    CreatedAt = user.CreatedAt,
                    IsVerified = user.Isverified
                }
            };

            return CreatedAtAction(nameof(GetItem), new { id = item.Id }, response);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ItemResponse>> GetItem(int id)
        {
            var item = await _context.Items
                .Include(i => i.User)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (item == null)
            {
                return NotFound();
            }

            var response = new ItemResponse
            {
                Id = item.Id,
                Title = item.Title,
                DateLost = item.Datelost,
                AddressLost = item.Adresslost,
                ImageUrl = item.Imageurl,
                Description = item.Description,
                Status = item.Status,
                CreatedAt = item.CreatedAt,
                User = item.User != null ? new UserResponse
                {
                    Id = item.User.Id,
                    Name = item.User.Name,
                    PhoneNumber = item.User.Phonenumber,
                    CreatedAt = item.User.CreatedAt,
                    IsVerified = item.User.Isverified,
                } : null
            };

            return Ok(response);
        }

        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] string status)
        {
            var item = await _context.Items.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }

            item.Status = status;
            await _context.SaveChangesAsync();

            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteItem(int id)
        {
            var item = await _context.Items.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }

            _context.Items.Remove(item);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private async Task<string> SaveImage(IFormFile image)
        {
            var uploadsFolder = Path.Combine(_environment.WebRootPath ?? "wwwroot", "uploads");
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(image.FileName);
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await image.CopyToAsync(stream);
            }

            return $"/uploads/{uniqueFileName}";
        }
    }
}