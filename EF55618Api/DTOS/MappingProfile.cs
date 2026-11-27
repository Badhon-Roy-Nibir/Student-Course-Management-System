using AutoMapper;
using EF55618Api.Data.Entities;

namespace EF55618Api.DTOS
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Course, CourseDTO>()
                .ForMember(d => d.Status, s => s.MapFrom(e => e.Batch.CurrentEnrollmentStatus));
            CreateMap<CourseSaveDTO, Course>();
            //CreateMap<BatchDTO, Batch>();
            CreateMap<Batch, BatchDTO>();

        }
    }

}
