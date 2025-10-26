using BL.Dtos.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Dtos
{
    public class CVFileDto:BaseDto
    {
        // Foreign Key to JobSeekerProfile (JobSeekerId)
        public Guid JobSeekerId { get; set; }

        // Original name of the uploaded file
        [Required]
        public string FileName { get; set; } = string.Empty;

        // Path where the file is physically stored (e.g., /wwwroot/cvs/uniqueid.pdf)
        [Required]
        public string FilePath { get; set; }

        // File size in bytes
        public long FileSize { get; set; }

        // Date of upload
        public DateTime UploadDate { get; set; }
        //public string ContentType { get; set; } = string.Empty;
        public string BlobUrl { get; set; } = string.Empty;
        //public int FileSizeBytes { get; set; }
        public bool IsPrimary { get; set; }
        //public DateTime UploadedAt { get; set; }
    }
}
