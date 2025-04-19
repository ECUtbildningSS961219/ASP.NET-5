using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class NotificationModel
    {
        public string? Message { get; set; }
        public string? AvatarUrl { get; set; } 
        public DateTime Timestamp { get; set; }
        public int Id { get; set; }
    }

}
