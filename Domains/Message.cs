using Domains.UserModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains
{
    public class Message : BaseTable
    {
        public Guid SenderId { get; set; }
        public Guid ReceiverId { get; set; }

        public string Content { get; set; } = string.Empty;
        public DateTime SentAt { get; set; }

        // Navigation properties
        public ApplicationUser? Sender { get; set; }
        public ApplicationUser? Receiver { get; set; }
    }

}

