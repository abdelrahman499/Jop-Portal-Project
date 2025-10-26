using AutoMapper;
using BL.Contracts;
using BL.Dtos;
using BL.Mapping;
using DAL.Contracts;
using Domains;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO; 
using Microsoft.AspNetCore.Http;

namespace BL.Services
{
    public class JobSeekerProfileService : BaseService<JobSeekerProfile, JobSeekerProfileDto>, IJobSeekerProfileRepository
    {
        private readonly ICVFileRepository _cvFileRepo;
        private readonly string _webRootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"); // تعيين مؤقت
        public JobSeekerProfileService(ITableRepository<JobSeekerProfile> repo, AutoMapper.IMapper mapper, IUserService userService, ICVFileRepository cvFileRepo) : base(repo, mapper, userService)
        {
            _cvFileRepo = cvFileRepo;
        }
        public JobSeekerProfileDto? GetProfileByUserId(Guid userId)
        {
            
            var profile = _repo.GetOneBy(js => js.UserId == userId);

            
            return _mapper.Map<JobSeekerProfileDto>(profile);

        }
        public List<CVFileDto> GetCVsByUserId(Guid userId)
        {
            
            var profileWithCvs = _repo.GetOneBy(
                js => js.UserId == userId,
                new[] { "CVFiles" } 
            );   
            if (profileWithCvs?.CVFiles == null)
            {
                return new List<CVFileDto>();
            }
            return _mapper.Map<List<CVFileDto>>(profileWithCvs.CVFiles);
        }
        public CVFileDto UploadCV(Guid userId, IFormFile file)
        {
            var profile = GetProfileByUserId(userId);
            if (profile == null || profile.Id == Guid.Empty)
                throw new Exception("Profile not found or not initialized.");

            // 💡 استدعاء الدالة المساعدة لحفظ الملف (لحل خطأ 'SaveFile')
            string uniqueFilePath = SaveFile(file, profile.Id);

            var cvFileDto = new CVFileDto
            {
                JobSeekerId = profile.Id,
                FileName = file.FileName,
                FilePath = uniqueFilePath,
                FileSize = file.Length,
                UploadDate = DateTime.Now
            };

            // 💡 هنا يجب أن تقوم بـ Mapping وحفظ في جدول CVFile
            var addedEntity = _cvFileRepo.AddAndReturn;

            return _mapper.Map<CVFileDto>(addedEntity);
        }

        // 🆕 NEW: دالة مساعدة لحفظ الملفات على القرص (لحل خطأ 'SaveFile')
        private string SaveFile(IFormFile file, Guid profileId)
        {
            // إنشاء مجلد خاص للسير الذاتية
            var uploadsFolder = Path.Combine(_webRootPath, "cvs", profileId.ToString());
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            // إنشاء اسم ملف فريد
            string uniqueFileName = Guid.NewGuid().ToString() + "_" + file.FileName;
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                file.CopyTo(fileStream);
            }

            // نُرجع المسار النسبي لحفظه في قاعدة البيانات
            return Path.Combine("cvs", profileId.ToString(), uniqueFileName);
        }

    }
}