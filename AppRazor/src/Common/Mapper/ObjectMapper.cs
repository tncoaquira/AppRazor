using AppRazor.src.Entities;
using AppRazor.src.ViewModels;
using AutoMapper;
using System;

namespace AppRazor.src.Common.Mapper
{
    public class AppAutoMapperProfile : Profile
    {
        public AppAutoMapperProfile()
        {
            CreateMap<Cuenta, CuentaModel>().ReverseMap();
            CreateMap<Movimiento, MovimientoModel>().ReverseMap();
        }
    }
}