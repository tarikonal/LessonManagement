using AutoMapper;
using Domain.Entities;
using Domain.DTOs.Lesson;
using Domain.DTOs.Student;
using Domain.DTOs.Branch;
using Domain.DTOs.AcademicPeriod;
using Domain.DTOs.Parent;
using Domain.DTOs.Enrollment;
using Domain.DTOs.PaymentPlan;
using Domain.DTOs.Installment;
using Domain.DTOs.Payment;
using Domain.DTOs.LevelPrice;
using Domain.DTOs.Classroom;
using Domain.Enums;
using System.Linq;

namespace API.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Lesson, LessonDto>()
                .ForMember(dest => dest.BranchName, opt => opt.MapFrom(src => src.Branch != null ? src.Branch.Name : string.Empty))
                .ForMember(dest => dest.Level, opt => opt.MapFrom(src => src.Level.HasValue ? (int)src.Level.Value : (int?)null));
            CreateMap<CreateLessonDto, Lesson>();
            CreateMap<UpdateLessonDto, Lesson>();

            CreateMap<Student, StudentDto>()
                .ForMember(dest => dest.BranchName, opt => opt.MapFrom(src => src.Branch != null ? src.Branch.Name : string.Empty))
                .ForMember(dest => dest.Level, opt => opt.MapFrom(src => src.Level.HasValue ? (int)src.Level.Value : (int?)null))
                .ForMember(dest => dest.ParentId, opt => opt.MapFrom(src => src.StudentParents.Select(sp => sp.ParentId).Cast<Guid?>().FirstOrDefault()))
                .ForMember(dest => dest.ParentName, opt => opt.MapFrom(src => src.StudentParents.Select(sp => sp.Parent != null ? sp.Parent.Name : string.Empty).FirstOrDefault()))
                .ForMember(dest => dest.ClassroomName, opt => opt.MapFrom(src => src.Classroom != null ? src.Classroom.Name : string.Empty));
            CreateMap<CreateStudentDto, Student>();
            CreateMap<UpdateStudentDto, Student>();

            // LevelPrice Mapping
            CreateMap<LevelPrice, LevelPriceDto>()
                .ForMember(dest => dest.Level, opt => opt.MapFrom(src => (int)src.Level))
                .ForMember(dest => dest.LevelName, opt => opt.MapFrom(src => src.Level.ToString()));
            CreateMap<UpdateLevelPriceDto, LevelPrice>();



            // Branch Mapping
            CreateMap<Branch, BranchDto>();
            CreateMap<CreateBranchDto, Branch>();
            CreateMap<UpdateBranchDto, Branch>();

            // AcademicPeriod Mapping
            CreateMap<AcademicPeriod, AcademicPeriodDto>();
            CreateMap<CreateAcademicPeriodDto, AcademicPeriod>();
            CreateMap<UpdateAcademicPeriodDto, AcademicPeriod>();

            // Parent Mapping
            CreateMap<Parent, ParentDto>()
                .ForMember(dest => dest.Children, opt => opt.MapFrom(src => src.StudentParents));
            CreateMap<CreateParentDto, Parent>();
            CreateMap<UpdateParentDto, Parent>();
            CreateMap<StudentParent, ParentStudentDto>()
                .ForMember(dest => dest.StudentId, opt => opt.MapFrom(src => src.StudentId))
                .ForMember(dest => dest.StudentName, opt => opt.MapFrom(src => src.Student != null ? src.Student.Name : string.Empty))
                .ForMember(dest => dest.RelationshipType, opt => opt.MapFrom(src => (int)src.RelationshipType))
                .ForMember(dest => dest.IsPrimaryContact, opt => opt.MapFrom(src => src.IsPrimaryContact))
                .ForMember(dest => dest.IsFinancialResponsible, opt => opt.MapFrom(src => src.IsFinancialResponsible));

            // Enrollment Mapping
            CreateMap<Enrollment, EnrollmentDto>()
                .ForMember(dest => dest.StudentName, opt => opt.MapFrom(src => src.Student != null ? src.Student.Name : string.Empty))
                .ForMember(dest => dest.LessonName, opt => opt.MapFrom(src => src.Lesson != null ? src.Lesson.Name : string.Empty))
                .ForMember(dest => dest.AcademicPeriodName, opt => opt.MapFrom(src => src.AcademicPeriod != null ? src.AcademicPeriod.Name : string.Empty))
                .ForMember(dest => dest.HasPaymentPlan, opt => opt.MapFrom(src => src.PaymentPlan != null))
                .ForMember(dest => dest.TotalPaid, opt => opt.MapFrom(src => src.Payments != null ? src.Payments.Where(p => p.Status == PaymentStatus.Completed).Sum(p => p.Amount) : 0))
                .ForMember(dest => dest.TotalRemaining, opt => opt.MapFrom(src => src.NetAmount - (src.Payments != null ? src.Payments.Where(p => p.Status == PaymentStatus.Completed).Sum(p => p.Amount) : 0)));
            CreateMap<CreateEnrollmentDto, Enrollment>();
            CreateMap<UpdateEnrollmentDto, Enrollment>();

            // PaymentPlan Mapping
            CreateMap<PaymentPlan, PaymentPlanDto>()
                .ForMember(dest => dest.StudentName, opt => opt.MapFrom(src => src.Enrollment != null && src.Enrollment.Student != null ? src.Enrollment.Student.Name : string.Empty))
                .ForMember(dest => dest.LessonName, opt => opt.MapFrom(src => src.Enrollment != null && src.Enrollment.Lesson != null ? src.Enrollment.Lesson.Name : string.Empty))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => (int)src.Status));
            CreateMap<CreatePaymentPlanDto, PaymentPlan>();

            // Installment Mapping
            CreateMap<Installment, InstallmentDto>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => (int)src.Status))
                .ForMember(dest => dest.StudentName, opt => opt.MapFrom(src => src.PaymentPlan != null && src.PaymentPlan.Enrollment != null && src.PaymentPlan.Enrollment.Student != null ? src.PaymentPlan.Enrollment.Student.Name : string.Empty))
                .ForMember(dest => dest.LessonName, opt => opt.MapFrom(src => src.PaymentPlan != null && src.PaymentPlan.Enrollment != null && src.PaymentPlan.Enrollment.Lesson != null ? src.PaymentPlan.Enrollment.Lesson.Name : string.Empty));
            CreateMap<UpdateInstallmentDto, Installment>();

            // Payment Mapping
            CreateMap<Payment, PaymentDto>()
                .ForMember(dest => dest.StudentName, opt => opt.MapFrom(src => src.Enrollment != null && src.Enrollment.Student != null ? src.Enrollment.Student.Name : string.Empty))
                .ForMember(dest => dest.LessonName, opt => opt.MapFrom(src => src.Enrollment != null && src.Enrollment.Lesson != null ? src.Enrollment.Lesson.Name : string.Empty))
                .ForMember(dest => dest.ParentName, opt => opt.MapFrom(src => src.Parent != null ? src.Parent.Name : string.Empty))
                .ForMember(dest => dest.InstallmentNumber, opt => opt.MapFrom(src => src.Installment != null ? (int?)src.Installment.InstallmentNumber : null))
                .ForMember(dest => dest.PaymentMethod, opt => opt.MapFrom(src => (int)src.PaymentMethod))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => (int)src.Status));
            CreateMap<CreatePaymentDto, Payment>();

            // Classroom Mapping
            CreateMap<Classroom, ClassroomDto>()
                .ForMember(dest => dest.BranchName, opt => opt.MapFrom(src => src.Branch != null ? src.Branch.Name : string.Empty));
            CreateMap<CreateClassroomDto, Classroom>();
            CreateMap<UpdateClassroomDto, Classroom>();
        }
    }
}
