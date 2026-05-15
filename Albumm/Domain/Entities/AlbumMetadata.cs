using System;

namespace Albumm.Domain.Entities
{
    public partial class Album
    {
        public void PrepareForCreate(string user = "Admin")
        {
            var now = DateTime.Now; 
            this.CreateBy = user;
            this.CreateDate = now;
            this.UpdateBy = user;
            this.UpdateDate = now;
            this.IsDelete = 0;


            if (this.Songs != null)
            {
                foreach (var song in this.Songs)
                {
                    song.CreateBy = user;
                    song.CreateDate = now;
                    song.UpdateBy = user;
                    song.UpdateDate = now;
                    song.IsDelete = 0;
                }
            }
        }

        // เมธอดนี้จะใช้สำหรับเตรียมข้อมูลก่อนการอัปเดต โดยจะอัปเดตเฉพาะฟิลด์ที่เกี่ยวข้องกับการแก้ไข เช่น UpdateBy และ UpdateDate
        public void PrepareForUpdate(string user = "Admin")
        {
            var now = DateTime.Now;
            this.UpdateBy = user;
            this.UpdateDate = now;

            if (this.Songs != null)
            {
                foreach (var song in this.Songs)
                {
                    
                    if (string.IsNullOrEmpty(song.CreateBy))
                    {
                        song.CreateBy = user;
                        song.CreateDate = now;
                        song.IsDelete = 0;
                    }

                    
                    song.UpdateBy = user;
                    song.UpdateDate = now;
                }
            }
        }


    }
}