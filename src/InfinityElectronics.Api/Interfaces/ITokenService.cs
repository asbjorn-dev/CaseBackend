using System;
using InfinityElectronics.Api.Models;

namespace InfinityElectronics.Api.Interfaces;

public interface ITokenService
{
    string GenerateToken(User user);
}
