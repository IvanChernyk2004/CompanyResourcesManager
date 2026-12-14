
using CompanyResourcesManager.Data;
using CompanyResourcesManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
namespace CompanyResourcesManager.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class DevicesController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly CompanyResourcesManager.Sync.RabbitMqPublisher _publisher;

        public DevicesController(
            AppDbContext context,
            CompanyResourcesManager.Sync.RabbitMqPublisher publisher)
        {
            _context = context;
            _publisher = publisher;
        }

        // GET: api/devices
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Device>>> GetDevices(
            [FromQuery] string? search)
        {
            var query = _context.Devices.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(d =>
                    d.Name.Contains(search) ||
                    d.Category.Contains(search) ||
                    d.SerialNumber.Contains(search));
            }

            return await query.ToListAsync();
        }

        // GET: api/devices/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Device>> GetDevice(int id)
        {
            var device = await _context.Devices.FindAsync(id);

            if (device == null)
                return NotFound();

            return device;
        }

        // POST: api/devices
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<Device>> CreateDevice(Device device)
        {
            _context.Devices.Add(device);
            await _context.SaveChangesAsync();

            var message = new CompanyResourcesManager.Sync.SyncMessage
            {
                DeviceId = device.Id,
                Action = "Created",
                Data = System.Text.Json.JsonSerializer.Serialize(device)
            };

            await _publisher.PublishAsync(
                new CompanyResourcesManager.Sync.SyncMessageSerializer()
                    .Serialize(message));

            return CreatedAtAction(
                nameof(GetDevice),
                new { id = device.Id },
                device);
        }

        // PUT: api/devices/5
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDevice(int id, Device device)
        {
            if (id != device.Id)
                return BadRequest();

            _context.Entry(device).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
                var message = new CompanyResourcesManager.Sync.SyncMessage
                {
                    DeviceId = device.Id,
                    Action = "Updated",
                    Data = System.Text.Json.JsonSerializer.Serialize(device)
                };

                await _publisher.PublishAsync(
                    new CompanyResourcesManager.Sync.SyncMessageSerializer()
                        .Serialize(message));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Devices.AnyAsync(d => d.Id == id))
                    return NotFound();

                throw;
            }

            return NoContent();
        }

        // DELETE: api/devices/5
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDevice(int id)
        {
            var device = await _context.Devices.FindAsync(id);

            if (device == null)
                return NotFound();

            _context.Devices.Remove(device);
            await _context.SaveChangesAsync();

            var message = new CompanyResourcesManager.Sync.SyncMessage
            {
                DeviceId = device.Id,
                Action = "Deleted",
                Data = System.Text.Json.JsonSerializer.Serialize(device)
            };

            await _publisher.PublishAsync(
                new CompanyResourcesManager.Sync.SyncMessageSerializer()
                    .Serialize(message));

            return NoContent();
        }
    }
}
  