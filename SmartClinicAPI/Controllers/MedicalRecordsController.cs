using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartClinicAPI.Data;
using SmartClinicAPI.Models;
using SmartClinicAPI.Models.SmartClinicAPI.Models;

namespace SmartClinicAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MedicalRecordsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public MedicalRecordsController(
            ApplicationDbContext context,
            IWebHostEnvironment environment
        )
        {
            _context = context;
            _environment = environment;
        }

        [HttpGet]
        public async Task<ActionResult<List<MedicalRecord>>> GetMedicalRecords()
        {
            return await _context.MedicalRecords.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MedicalRecord>> GetMedicalRecord(int id)
        {
            var record = await _context.MedicalRecords.FindAsync(id);

            if (record == null)
                return NotFound();

            return record;
        }

        [HttpGet("patient/{patientId}")]
        public async Task<ActionResult<List<MedicalRecord>>> GetRecordsByPatient(
            int patientId
        )
        {
            return await _context.MedicalRecords
                .Where(r => r.PatientId == patientId)
                .ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<MedicalRecord>> CreateMedicalRecord(
            MedicalRecord record
        )
        {
            _context.MedicalRecords.Add(record);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetMedicalRecord),
                new { id = record.RecordId },
                record
            );
        }

        [HttpPost("upload")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadMedicalRecord(
            [FromForm] UploadMedicalRecordRequest request
        )
        {
            if (request.File == null || request.File.Length == 0)
                return BadRequest("File is required");

            var webRootPath = _environment.WebRootPath;

            if (string.IsNullOrWhiteSpace(webRootPath))
            {
                webRootPath = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot"
                );
            }

            var uploadsFolder = Path.Combine(webRootPath, "uploads");

            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var extension = Path.GetExtension(request.File.FileName);
            var fileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await request.File.CopyToAsync(stream);
            }

            var fileUrl =
                $"{Request.Scheme}://{Request.Host}/uploads/{fileName}";

            var record = new MedicalRecord
            {
                PatientId = request.PatientId,
                DoctorId = request.DoctorId,
                Title = request.Title,
                Description = request.Description,
                RecordDate = DateTime.Now.ToString("yyyy-MM-dd"),
                Status = request.Status,
                FileUrl = fileUrl
            };

            _context.MedicalRecords.Add(record);
            await _context.SaveChangesAsync();

            return Ok(record);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateMedicalRecord(
            int id,
            MedicalRecord updatedRecord
        )
        {
            var record = await _context.MedicalRecords.FindAsync(id);

            if (record == null)
                return NotFound();

            record.PatientId = updatedRecord.PatientId;
            record.DoctorId = updatedRecord.DoctorId;
            record.Title = updatedRecord.Title;
            record.Description = updatedRecord.Description;
            record.RecordDate = updatedRecord.RecordDate;
            record.Status = updatedRecord.Status;
            record.FileUrl = updatedRecord.FileUrl;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMedicalRecord(int id)
        {
            var record = await _context.MedicalRecords.FindAsync(id);

            if (record == null)
                return NotFound();

            _context.MedicalRecords.Remove(record);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}