using Microsoft.AspNetCore.Identity;
using Models.Interfaces;

public class User : IdentityUser<Guid>//, IUser
{
   public string FirstName { get; set; }
    public string LastName { get; set; }
    //public string email { get; set; } // already in IdentityUser
  
}