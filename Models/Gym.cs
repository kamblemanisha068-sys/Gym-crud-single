using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace GYMCrud.Models
{
    public class Gym
    {
        [Key]
        [DisplayName("ID")]
        public int Member_ID { get; set; }
        [Required]
        [MaxLength(100)]
        [DisplayName("Member Name")]
        public string Member_Name { get; set; }
        [Required, Range(18, 60)]
        [DisplayName("Age")]
        public int Member_Age { get; set; }
        [Required]
        [DisplayName("Gender")]
        public string Gender { get; set; }
        [Required]
        [MaxLength(100)]
        [DisplayName("Mobile Number")]
        public string Mobile_No { get; set; }
        [Required]
        [MaxLength(100)]
        [DisplayName("Membership Type")]
        public string Membership_Type { get; set; }
        [Required]
        [DisplayName("Date Of Joining")]
        public DateTime Joining_Date { get; set; }
    }
}
