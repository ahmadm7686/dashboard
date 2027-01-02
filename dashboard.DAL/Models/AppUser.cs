using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.ComponentModel.DataAnnotations;


namespace dashboard.DAL.Models
{

    public static class Roles
    {
        public const string Admin = "Admin";
        public const string Control = "Control";
        public const string Advising = "Advising";
        public static readonly string[] All = { Admin, Control, Advising };
    }

    public class AppUser
    {
        public int Id { get; set; }
        [Required, EmailAddress, MaxLength(200)]
        public string Email { get; set; } = "";
        [Required]
        public string PasswordHash { get; set; } = "";
        [Required, MaxLength(30)]
        public string Role { get; set; } = "";
    }


}
// Models/AppUser.cs

