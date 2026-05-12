using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Albumm.Models;
using Albumm.Helpers;

namespace Albumm.Controllers.Api
{
    [Route("api/Album")]
    [ApiController]
    
    public class AlbumApiController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AlbumApiController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Album
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Album>>> Index(string? searchString)
        {
            var query = _context.Albums
                .Include(a => a.Songs)
                .Include(a => a.File)
                .Where(a => a.IsDelete == (byte)0); 

            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(s => s.Name.Contains(searchString));
            }

            return await query.ToListAsync();
        }

        // POST: api/Album
        [HttpPost]
        public async Task<IActionResult> Create([FromForm] RequestCreateAlbum request)
        {
            if (request.File == null)
            {
                return BadRequest("กรุณาเลือกรูปภาพสำหรับอัลบั้ม");
            }

            var fileAdapter = FileAdapter.GetInstance();

            var fileId = await fileAdapter.SaveFileProcess(request.File, _context);

            var album = request.Album;
            album.FileId = fileId;

            if (request.SongNames != null && request.SongNames.Any())
            {
                album.Songs = request.SongNames
                    .Select(name => new Song { Name = name })
                    .ToList();
            }

            album.PrepareForCreate("AdminNick");
            _context.Albums.Add(album);
            await _context.SaveChangesAsync();

            return Ok(new { id = album.Id, message = "บันทึกข้อมูลอัลบั้มสำเร็จ" });
        }

        // DELETE: api/Album/
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var album = await _context.Albums.FindAsync(id);
            if (album == null) return NotFound();

            
            album.IsDelete = (byte)1;
            album.UpdateBy = "AdminDelete";
            album.UpdateDate = DateTime.Now;

            await _context.SaveChangesAsync();
            return Ok(new { message = "ลบข้อมูลสำเร็จ" });
        }

        
        [HttpGet("{id}")]
        public async Task<ActionResult<Album>> GetAlbum(int id)
        {
            var album = await _context.Albums
                .Include(a => a.Songs)
                .Include(a => a.File)
                .FirstOrDefaultAsync(m => m.Id == id && m.IsDelete == (byte)0);

            if (album == null) return NotFound();
            return album;
        }

        //edit
        [HttpPut("{id}")]
        public async Task<IActionResult> Edit(int id, [FromForm] RequestCreateAlbum request)
        {
            // ตรวจสอบ Id จาก URL และใน Model ให้ตรงกัน
            if (id != request.Album.Id) return BadRequest("ID mismatch");

            // ดึงข้อมูลตัวจริงจาก DB ขึ้นมา (รวมเพลงและไฟล์)
            var albumInDb = await _context.Albums
                .Include(a => a.Songs)
                .Include(a => a.File)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (albumInDb == null) return NotFound();

            // จัดการเรื่องไฟล์ (ถ้ามีการเลือกไฟล์ใหม่มา (รูป))
            if (request.File != null)
            {
                var fileAdapter = FileAdapter.GetInstance();
                
                albumInDb.FileId = await fileAdapter.SaveFileProcess(request.File, _context);
            }

            //อัพเดต DB 
            albumInDb.Name = request.Album.Name;
            albumInDb.Description = request.Album.Description;

            
            if (request.Songs != null)
            {
               
                var postedSongIds = request.Songs.Select(s => s.Id).ToList();
                var songsToDelete = albumInDb.Songs.Where(s => !postedSongIds.Contains(s.Id)).ToList();
                _context.Songs.RemoveRange(songsToDelete);

                foreach (var postedSong in request.Songs)
                {
                    
                    var existingSong = albumInDb.Songs.FirstOrDefault(s => s.Id == postedSong.Id && s.Id != 0);
                    if (existingSong != null)
                    {
                        existingSong.Name = postedSong.Name;
                    }
                    else
                    {
                        
                        albumInDb.Songs.Add(new Song { Name = postedSong.Name });
                    }
                }
            }

            
            albumInDb.PrepareForUpdate("Nickza");
            await _context.SaveChangesAsync();

            return Ok(new { message = "อัปเดตข้อมูลสำเร็จจจ" });
        }
    }
}