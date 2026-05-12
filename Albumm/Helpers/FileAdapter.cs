using Albumm.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.IO;
using System.Threading.Tasks;

namespace Albumm.Helpers
{
    public class FileAdapter
    {
        protected static FileAdapter instance;
        private FileAdapter() { }

        public static FileAdapter GetInstance()
        {
            if (instance == null) instance = new FileAdapter();
            return instance;
        }

        
        public async Task<string?> SaveFileProcess(IFormFile? uploadFile, AppDbContext context, string user = "Admin")
        {
            // ตรวจสอบว่ามีไฟล์ส่งมาจริงไหม
            if (uploadFile == null || uploadFile.Length == 0) return null;

            // เตรียมข้อมูลไฟล์
            string fileId = Guid.NewGuid().ToString();
            string extension = Path.GetExtension(uploadFile.FileName).ToLower();
            string fileName = fileId + extension;

            // กำหนด Path ไปยัง wwwroot/images/covers
            string projectRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, @"../../.."));
            string folderPath = Path.Combine(projectRoot, "wwwroot", "images", "covers");

            //  สร้างโฟลเดอร์ถ้ายังไม่มี
            if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

            // บันทึกไฟล์โดยใช้ Stream (วิธีมาตรฐานและเร็วที่สุดสำหรับ IFormFile)
            string fullPath = Path.Combine(folderPath, fileName);
            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await uploadFile.CopyToAsync(stream);
            }

            // เตรียม Object สำหรับบันทึกลง Database (ตาราง Files)
            var fileData = new Albumm.Models.File
            {
                Id = fileId,
                FileName = uploadFile.FileName,
                FilePath = "/images/covers/" + fileName, 
                CreateBy = user,
                CreateDate = DateTime.Now,
                UpdateBy = user,
                UpdateDate = DateTime.Now,
                IsDelete = false
            };

            context.Files.Add(fileData);
            return fileId;
        }
    }
}