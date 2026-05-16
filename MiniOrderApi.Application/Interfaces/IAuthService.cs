using MiniOrderApi.Application.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniOrderApi.Application.Interfaces
{
    public interface IAuthService
    {
        Task<string> Login(LoginDTO dto);
    }
}

