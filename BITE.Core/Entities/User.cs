using BITE.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace BITE.Core.Entities
{
    public class Users
    {
        public int Id { get; set; }
        public required string Username { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required UserRole Role { get; set; }
        public required string PasswordHash { get; set; }
        public string? OAuthProvider { get; set; }
        public string? OAuthSubjectId { get; set; }
    }
}