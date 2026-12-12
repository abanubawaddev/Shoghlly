using AutoMapper;
using Shoghlly.Application.DTOs.Chat;
using Shoghlly.Domain.Entities.Chat;

namespace Shoghlly.Application.Mappings;

public class ChatProfile : Profile
{
    public ChatProfile()
    {
        CreateMap<Conversation, ConversationDto>();
        CreateMap<Message, MessageDto>();
    }
}