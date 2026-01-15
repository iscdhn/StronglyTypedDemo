using System.ComponentModel;

namespace StronglyTypedDemo.Models
{
    public class Login
    {
        [DisplayName("Enter User Name")]
        public string UserName {  get; set; }
        [DisplayName("Enter Password")]
        public string Password { get; set; }
    }
}
