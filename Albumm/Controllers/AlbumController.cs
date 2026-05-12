using Microsoft.AspNetCore.Mvc;
using Albumm.Models;
using System.Text.Json;

namespace Albumm.Controllers
{
    public class AlbumController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        // กำหนด URL ของ API ไว้เป็นค่าคงที่เพื่อง่ายต่อการแก้ไข
        private const string ApiBaseUrl = "http://localhost:5000/api/Album";

        public AlbumController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index(string? searchString)
        {
            var client = _httpClientFactory.CreateClient();
            string url = string.IsNullOrEmpty(searchString)
                ? ApiBaseUrl
                : $"{ApiBaseUrl}?searchString={Uri.EscapeDataString(searchString)}";

            try
            {
                var response = await client.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();

                    // ตรวจสอบว่ามีข้อมูลส่งกลับมาจริงไหม
                    if (string.IsNullOrEmpty(content) || content == "[]")
                    {
                        return View(new List<Album>()); // ส่ง List ว่างไปถ้าไม่มีข้อมูลใน DB
                    }

                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    var albums = JsonSerializer.Deserialize<List<Album>>(content, options);

                    return View(albums);
                }
                else
                {
                    TempData["Error"] = $"API Error: {response.StatusCode}";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Exception: {ex.Message}";
            }

            return View(new List<Album>());
        }

        // เตรียมเมธอดสำหรับดูรายละเอียด (ใช้ในหน้า Edit/Delete)
        public async Task<IActionResult> Details(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync($"{ApiBaseUrl}/{id}");

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var album = JsonSerializer.Deserialize<Album>(content, options);
                return View(album);
            }
            return NotFound();
        }
    }
}