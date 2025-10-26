using AutoMapper;
using BL.Dtos;
using Domains;
using Domains.UserModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Mapping
{
    public class MappingProfile :Profile
    {
        public MappingProfile()
        {
            //CreateMap<TestClass, TestDto>().ReverseMap();


            // CreateMap<TestClass, TestDto>()
            //.ForMember(dest => dest.FullName,
            //    opt => opt.MapFrom(src => $"{src.FName} {src.LName}"))
            //.ReverseMap();

           // CreateMap<Application, ApplicationDto>().ReverseMap();
            CreateMap<ApplicationUser, ApplicationUserDto>().ReverseMap();
            CreateMap<Company, CompanyDto>().ReverseMap();
            CreateMap<JobCategory, JobCategoryDto>().ReverseMap();
            //CreateMap<JobPost, JobPostDto>().ReverseMap();

            CreateMap<JobPost, JobPostDto>()
               .ForMember(dest => dest.JobCategoryName, opt => opt.Ignore())
               .ForMember(dest => dest.JobTypeName, opt => opt.Ignore())
               .ReverseMap()
               .ForMember(dest => dest.JobCategory, opt => opt.Ignore())
               .ForMember(dest => dest.JobType, opt => opt.Ignore())
               .ForMember(dest => dest.Company, opt => opt.Ignore())
               .ForMember(dest => dest.CreatedByUser, opt => opt.Ignore())
               .ForMember(dest => dest.Applications, opt => opt.Ignore())
               .ForMember(dest => dest.SavedBy, opt => opt.Ignore());


            CreateMap<JobType, JobTypeDto>().ReverseMap();
            CreateMap<JobSeekerProfile, JobSeekerProfileDto>().ReverseMap();
            CreateMap<SavedJob, SavedJobDto>().ReverseMap();
            CreateMap<EmployerProfile, EmployerProfileDto>().ReverseMap();
            CreateMap<CVFile, CVFileDto>().ReverseMap();
            CreateMap<Message, MessageDto>().ReverseMap();



            // Application Mapping
            CreateMap<Application, ApplicationDto>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => (int)src.Status))
                .ForMember(dest => dest.JobTitle, opt => opt.Ignore())
                .ForMember(dest => dest.JobSeekerName, opt => opt.Ignore())
                .ForMember(dest => dest.JobSeekerEmail, opt => opt.Ignore())
                .ForMember(dest => dest.CVFilePath, opt => opt.Ignore())
                .ForMember(dest => dest.CompanyName, opt => opt.Ignore())
                .ReverseMap()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => (ApplicationStatus)src.Status))
                .ForMember(dest => dest.JobPost, opt => opt.Ignore())
                .ForMember(dest => dest.JobSeeker, opt => opt.Ignore())
                .ForMember(dest => dest.ApplicantUser, opt => opt.Ignore())
                .ForMember(dest => dest.CVFile, opt => opt.Ignore());



            CreateMap<Message, MessageDto>()
     .ForMember(dest => dest.SenderName,
                opt => opt.MapFrom(src => src.Sender != null ? src.Sender.UserName : null))
     .ForMember(dest => dest.ReceiverName,
                opt => opt.MapFrom(src => src.Receiver != null ? src.Receiver.UserName : null))
     .ReverseMap()
     .ForMember(dest => dest.Sender, opt => opt.Ignore())
     .ForMember(dest => dest.Receiver, opt => opt.Ignore());


        }
    }
}
