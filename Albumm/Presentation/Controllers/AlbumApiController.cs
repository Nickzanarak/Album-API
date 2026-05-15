using Albumm.Application;
using Albumm.Application.UseCases;
using Albumm.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Albumm.Presentation.Controllers
{
    [Route("api/Album")]
    [ApiController]
    public class AlbumApiController : ControllerBase
    {
        private readonly AlbumUseCases _albumUseCases;

        public AlbumApiController(AlbumUseCases albumUseCases)
        {
            _albumUseCases = albumUseCases;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Album>>> Index(string? searchString)
        {
            return Ok(await _albumUseCases.GetAllAsync(searchString));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromForm] RequestCreateAlbum request)
        {
            try
            {
                var id = await _albumUseCases.CreateAsync(request);
                return Ok(new { id, message = "บันทึกข้อมูลอัลบั้มสำเร็จ" });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _albumUseCases.DeleteAsync(id);
            return Ok(new { message = "ลบข้อมูลสำเร็จ" });
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Album>> GetAlbum(int id)
        {
            var album = await _albumUseCases.GetByIdAsync(id);
            if (album == null) return NotFound();
            return Ok(album);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Edit(int id, [FromForm] RequestCreateAlbum request)
        {
            if (id != request.Album.Id) return BadRequest("ID mismatch");

            try
            {
                await _albumUseCases.UpdateAsync(id, request);
                return Ok(new { message = "อัปเดตข้อมูลสำเร็จ" });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}