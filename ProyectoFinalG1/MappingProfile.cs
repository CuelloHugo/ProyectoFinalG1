using AutoMapper;
using Datos;
using Servicios.Dto;

namespace ProyectoFinalG1
{
    /// <summary>
    /// Perfil de mapeo para AutoMapper.
    /// Define conversiones entre entidades y DTOs.
    /// </summary>
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
         // =============================
            // USUARIO MAPPINGS
  // =============================
     CreateMap<Usuario, UserResponseDto>()
                .ForMember(dest => dest.Roles, opt => opt.Ignore());

  CreateMap<RegisterDto, Usuario>()
           .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Email))
     .ForMember(dest => dest.NormalizedUserName, opt => opt.MapFrom(src => src.Email.ToUpper()))
             .ForMember(dest => dest.NormalizedEmail, opt => opt.MapFrom(src => src.Email.ToUpper()))
                .ForMember(dest => dest.FechaRegistro, opt => opt.MapFrom(src => DateTime.UtcNow));

   // =============================
          // CARTERA VIRTUAL MAPPINGS
            // =============================
   CreateMap<CarteraVirtual, CarteraVirtualDto>();

            // =============================
            // TRANSFERENCIA MAPPINGS
    // =============================
            CreateMap<Transferencia, TransferenciaDto>();

      // =============================
   // CUOTA MAPPINGS
 // =============================
            CreateMap<Cuota, CuotaDto>();

       // =============================
   // TICKET SOPORTE MAPPINGS
            // =============================
            CreateMap<TicketSoporte, TicketListadoDto>()
  .ForMember(dest => dest.Nombre, opt => opt.MapFrom(src => src.Cliente.Nombre))
         .ForMember(dest => dest.Apellido, opt => opt.MapFrom(src => src.Cliente.Apellido));

            CreateMap<TicketSoporte, TicketDetalleDto>()
              .ForMember(dest => dest.ClienteNombre, opt => opt.MapFrom(src => src.Cliente.Nombre + " " + src.Cliente.Apellido));

      CreateMap<MensajeSoporte, MensajeTicketItemDto>()
        .ForMember(dest => dest.UsuarioNombre, opt => opt.MapFrom(src => src.Usuario.Nombre));

      CreateMap<Usuario, UserResponseDto>()
                .ForMember(dest => dest.Nombre, opt => opt.MapFrom(src => src.Nombre ?? string.Empty))
                .ForMember(dest => dest.Apellido, opt => opt.MapFrom(src => src.Apellido ?? string.Empty))
                .ForMember(dest => dest.Direccion, opt => opt.MapFrom(src => src.Direccion ?? string.Empty))
                .ForMember(dest => dest.Telefono, opt => opt.MapFrom(src => src.Telefono ?? string.Empty))
                .ForMember(dest => dest.Cedula, opt => opt.MapFrom(src => src.Cedula ?? string.Empty))
                .ForMember(dest => dest.Referencia, opt => opt.MapFrom(src => src.Referencia ?? string.Empty))
                .ForMember(dest => dest.TelefonoReferencia, opt => opt.MapFrom(src => src.TelefonoReferencia ?? string.Empty))
                .ForMember(dest => dest.FotoUrl, opt => opt.MapFrom(src => src.FotoUrl ?? string.Empty))
                .ForMember(dest => dest.Estado, opt => opt.MapFrom(src => src.Estado ?? string.Empty))
                .ForMember(dest => dest.Cargo, opt => opt.MapFrom(src => src.Cargo ?? string.Empty));
      }
    }
}
