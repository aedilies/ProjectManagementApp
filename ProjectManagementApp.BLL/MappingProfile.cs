using AutoMapper;
using ProjectManagementApp.BLL.DTOs;
using ProjectManagementApp.DAL.Entities;

namespace ProjectManagementApp.BLL
{
    /// AutoMapper profile for entity-DTO mapping
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Project mappings
            CreateMap<CreateUpdateProjectDto, Project>()
                .ForMember(dest => dest.LeaderId, opt => opt.Ignore())
                .ForMember(dest => dest.Leader, opt => opt.Ignore())
                .ForMember(dest => dest.Executors, opt => opt.Ignore());

            CreateMap<Project, ProjectDto>()
                .ForMember(dest => dest.LeaderId, opt => opt.MapFrom(src => src.Leader.Id))
                .ForMember(dest => dest.ExecutorIds,
                    opt => opt.MapFrom(src => src.Executors.Select(e => e.Id)))
                .ForMember(dest => dest.DocumentCount,
                    opt => opt.MapFrom(src => src.Documents.Count));

            // Document mappings
            CreateMap<ProjectDocument, DocumentDto>()
                .ForMember(dest => dest.FileUrl,
                    opt => opt.MapFrom(src => $"/uploads/{src.StoredFileName}"));

            // Employee mappings
            CreateMap<Employee, EmployeeDto>()
                .ForMember(dest => dest.FullName,
                    opt => opt.MapFrom(src =>
                        $"{src.LastName} {src.FirstName} {src.MiddleName}".Trim()));
        }
    }
}