using AutoMapper;
using Shoghlly.Application.DTOs.Support;
using Shoghlly.Domain.Entities.Support;

namespace Shoghlly.Application.Mappings;

public class ReportProfile : Profile
{
    public ReportProfile()
    {
        CreateMap<Report, ReportDto>();
    }
}
