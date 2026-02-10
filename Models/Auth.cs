using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace MyNewApp.Models
{
    public class Auth
    {
        [JsonPropertyName("success")]
        public bool Success { get; set; }

        [JsonPropertyName("message")]
        public string Message { get; set; }

        [JsonPropertyName("access_token")]
        public string AccessToken { get; set; }

        [JsonPropertyName("user")]
        public User User { get; set; }

        [JsonPropertyName("permissions")]
        public dynamic Permissions { get; set; }

        [JsonPropertyName("for_approvals_permissions")]
        public List<string> ForApprovalsPermissions { get; set; }

        [JsonPropertyName("group_id")]
        public int GroupId { get; set; }

        [JsonPropertyName("community_id")]
        public int CommunityId { get; set; }

        [JsonPropertyName("branch_name")]
        public string BranchName { get; set; }

    }
}
