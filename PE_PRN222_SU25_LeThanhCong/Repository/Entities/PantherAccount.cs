using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Repository.Entities;

public partial class PantherAccount
{
    public int AccountId { get; set; }

    public string? UserName { get; set; }

    [Required]
    public string? Password { get; set; }

    public string? FullName { get; set; }
    
    [Required, EmailAddress]
    public string? Email { get; set; }

    public string? Phone { get; set; }

    public int RoleId { get; set; }
}
