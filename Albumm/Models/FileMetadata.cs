namespace Albumm.Models
{
    public partial class File
    {
        public void SetFileCreate(string user = "Admin")
        {
            var now = DateTime.Now;
            this.CreateDate = now;
            this.UpdateDate = now;
            this.CreateBy = user;
            this.UpdateBy = user;
            this.IsDelete = false;
        }
    }
}