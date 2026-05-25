// SIS.Application/Services/Interfaces/ILoggingClient.cs

using SIS.Application.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SIS.Application.Services.Interfaces
{
    public interface ILoggingClient
    {
        Task LogAsync(string message, string createdBy);
    }
}