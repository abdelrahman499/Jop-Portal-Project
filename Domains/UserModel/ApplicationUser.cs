
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.UserModel
{
    public class ApplicationUser : IdentityUser<Guid>
    {
        // existing navs...
        public bool IsDeleted { get; set; } = false;
        public Guid? DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }
        public EmployerProfile? EmployerProfile { get; set; }
        public JobSeekerProfile? JobSeekerProfile { get; set; }
        public List<JobPost> CreatedJobPosts { get; set; } = new List<JobPost>();
        public List<Application> Applications { get; set; } = new List<Application>();

        public ICollection<Message>? MessagesSent { get; set; }
        public ICollection<Message>? MessagesReceived { get; set; }
    }
}
