using Albumm.Application;
using Albumm.Domain.Entities;
using Albumm.Domain.Interfaces;

namespace Albumm.Application.UseCases
{
    public class AlbumUseCases
    {
        private readonly IAlbumRepository _albumRepository;
        private readonly IFileRepository _fileRepository;

        public AlbumUseCases(IAlbumRepository albumRepository, IFileRepository fileRepository)
        {
            _albumRepository = albumRepository;
            _fileRepository = fileRepository;
        }

        public async Task<IEnumerable<Album>> GetAllAsync(string? searchString)
        {
            return await _albumRepository.GetAllAsync(searchString);
        }

        public async Task<Album?> GetByIdAsync(int id)
        {
            return await _albumRepository.GetByIdAsync(id);
        }


        //Create
        public async Task<int> CreateAsync(RequestCreateAlbum request)
        {
            if (request.File == null) 
                throw new ArgumentException("กรุณาเลือกรูปภาพสำหรับอัลบั้ม");

            // บันทึกไฟล์ผ่าน FileRepository
            var fileId = await _fileRepository.SaveFileAsync(request.File);

            var album = request.Album;
            album.FileId = fileId;

            if (request.SongNames != null && request.SongNames.Any())
            {
                album.Songs = request.SongNames
                    .Select(name => new Song { Name = name })
                    .ToList();
            }

            album.PrepareForCreate("AdminNick");
            return await _albumRepository.CreateAsync(album);
        }


        //Edit
        public async Task UpdateAsync(int id, RequestCreateAlbum request)
        {
            var albumInDb = await _albumRepository.GetByIdAsync(id);
            if (albumInDb == null) throw new KeyNotFoundException("ไม่พบอัลบั้ม");

            if (request.File != null)
                albumInDb.FileId = await _fileRepository.SaveFileAsync(request.File);

            albumInDb.Name = request.Album.Name;
            albumInDb.Description = request.Album.Description;

            if (request.Songs != null)
            {
                var postedSongIds = request.Songs.Select(s => s.Id).ToList();
                albumInDb.Songs.RemoveAll(s => !postedSongIds.Contains(s.Id));

                foreach (var postedSong in request.Songs)
                {
                    var existingSong = albumInDb.Songs
                        .FirstOrDefault(s => s.Id == postedSong.Id && s.Id != 0);

                    if (existingSong != null)
                        existingSong.Name = postedSong.Name;
                    else
                        albumInDb.Songs.Add(new Song { Name = postedSong.Name });
                }
            }

            albumInDb.PrepareForUpdate("Nickza");
            await _albumRepository.UpdateAsync(albumInDb);
        }

        //Delete
        public async Task DeleteAsync(int id)
        {
            await _albumRepository.DeleteAsync(id);
        }
    }
}