using System;
using System.Collections.Generic;
using System.Text;

namespace BITE.Core.Entities
{
    public class User
    {
        public int Id { get; set; }

        public string Username { get; set; } = "";

        public string? PasswordHash { get; set; }

        public string? OAuthProvider { get; set; }

        public string? OAuthSubjectId { get; set; }
    }
}