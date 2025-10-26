using BL.Dtos.Base;
using System;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Dtos
{
    public class MessageDto : BaseDto
    {
        public Guid SenderId { get; set; }
        public Guid ReceiverId { get; set; }

        public string Content { get; set; } = string.Empty;
        public DateTime SentAt { get; set; }

        // For display
        public string? SenderName { get; set; }
        public string? ReceiverName { get; set; }
    }

}

