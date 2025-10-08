using System.ComponentModel.DataAnnotations;

namespace Api_Collection_Crud.Models
{
    public class Employee
    {
        [Required(ErrorMessage ="Id is Mandatory")]
        public int Id { get; set; }
        [Required(ErrorMessage ="Name is Mandatory")]
        [StringLength(30,ErrorMessage ="Name Must be between 3 and 30 Letters",MinimumLength =3)]
        public string Name { get; set; }
        public string Department {  get; set; }
        [RegularExpression(@"^\d{10}$",ErrorMessage ="Please Enter valid Mobile Number")]
        public long MobileNo {  get; set; }
        [EmailAddress(ErrorMessage ="Enter Valid Email Id")]
        public string EmailId {  get; set; }
    }
}
