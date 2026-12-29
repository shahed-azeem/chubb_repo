using System.ComponentModel.DataAnnotations;

namespace WebApplication4.Models
{
    public class Employee
    {
        [Range(1,9999)]
        public int Id{get;set;}

        [Required(ErrorMessage ="Name is Required")]
        [StringLength(50,MinimumLength =3,ErrorMessage ="Name must be between 3 and 50 characters")]
        public string Name{get;set;}

        [Required(ErrorMessage ="Email is Required.")]
        [EmailAddress(ErrorMessage ="Enter Valid Email.")]
        public string Email{get;set;}
    }
}