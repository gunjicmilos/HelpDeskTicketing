using AutoMapper;
using HelpDeskTicketing.Models.DTOs;
using HelpDeskTicketing.Models.Entities;

namespace HelpDeskTicketing.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Ticket mappings
        CreateMap<Ticket, TicketDto>()
            .ForMember(dest => dest.StatusName, opt => opt.MapFrom(src => src.Status.Name))
            .ForMember(dest => dest.PriorityName, opt => opt.MapFrom(src => src.Priority.Name))
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
            .ForMember(dest => dest.CustomerName, opt => opt.MapFrom(src => src.Customer.FullName))
            .ForMember(dest => dest.AssignedAgentName, opt => opt.MapFrom(src => src.AssignedAgent != null ? src.AssignedAgent.FullName : null));
            
        CreateMap<Ticket, TicketDetailDto>()
            .ForMember(dest => dest.StatusName, opt => opt.MapFrom(src => src.Status.Name))
            .ForMember(dest => dest.PriorityName, opt => opt.MapFrom(src => src.Priority.Name))
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
            .ForMember(dest => dest.CustomerName, opt => opt.MapFrom(src => src.Customer.FullName))
            .ForMember(dest => dest.AssignedAgentName, opt => opt.MapFrom(src => src.AssignedAgent != null ? src.AssignedAgent.FullName : null))
            .ForMember(dest => dest.Comments, opt => opt.MapFrom(src => src.Comments));
            
        CreateMap<CreateTicketDto, Ticket>()
            .ForMember(dest => dest.StatusId, opt => opt.MapFrom(src => 1)); // Default to "Open" status
            
        // Comment mappings
        CreateMap<Comment, CommentDto>()
            .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User.FullName));
            
        CreateMap<CreateCommentDto, Comment>();
    }
}
