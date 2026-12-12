using AutoMapper;
using Shoghlly.Application.DTOs.Bookings;
using Shoghlly.Domain.Entities.Bookings;

namespace Shoghlly.Application.Mappings;

public class BookingProfile : Profile
{
    public BookingProfile()
    {
        CreateMap<Booking, BookingDto>()
            .ForMember(d => d.CustomerName, o => o.MapFrom(s => s.Customer.FullName))
            .ForMember(d => d.ProviderName, o => o.MapFrom(s => s.Provider.DisplayName));
    }
}
