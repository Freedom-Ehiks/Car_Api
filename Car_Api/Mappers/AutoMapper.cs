using AutoMapper;
using Car_Api.DTOs;
using Car_Api.Models;

namespace Car_Api.Mappers
{
    public class AutoMapper:Profile
    {
        public AutoMapper()
        {
            CreateMap<Cars, UpdateCarInformation>();
            CreateMap<UpdateCarInformation, Cars>();
            CreateMap<Cars, CarInformation>();
            CreateMap<UpdateCarInformation, CarInformation>();

        }
    }
}
