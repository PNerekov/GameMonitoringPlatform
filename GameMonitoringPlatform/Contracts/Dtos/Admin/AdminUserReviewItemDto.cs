using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.Dtos.Admin
{
    public class AdminUserReviewItemDto
    {
        public int Id { get; set; }
        public int GameId { get; set; }
        public string GameName { get; set; } = "";
        public byte Rating { get; set; }
        public string? Title { get; set; }
        public bool? Approved { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
