using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;  // [JsonIgnore]

namespace ArchitectureClean.Domain.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string Role { get; set; }
    }
}
