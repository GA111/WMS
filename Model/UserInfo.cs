namespace WMS.Model
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("UserInfo")]
    public partial class UserInfo
    {
        public int id { get; set; }

        [Required]
        [StringLength(50)]
        public string username { get; set; }

        [Required]
        [StringLength(100)]
        public string password { get; set; }

        [StringLength(20)]
        public string real_name { get; set; }

        public byte? status { get; set; }

        [StringLength(20)]
        public string role { get; set; }

        public DateTime? create_time { get; set; }     
    }
}
