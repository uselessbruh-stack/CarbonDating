using System;
using API.DTOs;
using API.Entities;
using API.Interfaces;

namespace API.Extensions;

public static class AppUserExtenions
{
    public static UserDto ToDto(this AppUser user, ITokenService tokenService)
    {
        return new UserDto
        {
            Id=user.Id,
            Email=user.Email,
            DisplayName=user.DisplayName,
            token=tokenService.CreateToken(user)
        };
    }
}
