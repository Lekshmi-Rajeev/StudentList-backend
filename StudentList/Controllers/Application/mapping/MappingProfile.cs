using AutoMapper;
using StudentList.Controllers.Application.Dto;
using StudentList.Domain.Entity;

namespace StudentList.Controllers.Application.mapping
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            CreateMap<studDto,stud>().ReverseMap();
        }

    }
}
