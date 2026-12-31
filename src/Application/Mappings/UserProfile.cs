using Application.Features.Users.DTOs;
using AutoMapper;
using Domain.Entities;

namespace Application.Mappings;

public sealed class UserProfile : Profile
{
    public UserProfile()
    {
        CreateMap<User, UserResponseDto>();
    }
}