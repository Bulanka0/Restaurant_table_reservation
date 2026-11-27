using AutoMapper;
using Restaurant.Application.Models.Client;
using Restaurant.Application.Models.Reservation;
using Restaurant.Application.Models.Table;
using Restaurant.Domain.Entities;

namespace Restaurant.Application.Services.Mapping;

public class ApplicationProfile : Profile
{
    public ApplicationProfile()
    {
        CreateMap<Client, ClientModel>()
            .ForMember(dest => dest.Name, options => options.MapFrom(source => source.Name.Value))
            .ForMember(dest => dest.Phone, options => options.MapFrom(source => source.Phone.Value));

        CreateMap<Table, TableModel>();

        CreateMap<Reservation, ReservationModel>()
            .ForMember(dest => dest.ClientId, options => options.MapFrom(source => source.Client.Id))
            .ForMember(dest => dest.TableId, options => options.MapFrom(source => source.Table.Id))
            .ForMember(dest => dest.Status, options => options.MapFrom(source => source.Status.ToString()));
    }
}
