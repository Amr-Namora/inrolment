// SIS.Infrastructure/Http/LoggingClient.cs
using SIS.Application.Services.Interfaces;
using System.Text;
using System.Text.Json;

namespace SIS.Infrastructure.Http
{
    public class LoggingClient : ILoggingClient
    {
        private readonly HttpClient _httpClient; // ← built-in .NET HTTP tool

        public async Task LogAsync(string message, string createdBy)
        {
            // Step 1: Build the data object
            var payload = new
            {
                Message = message,
                CreatedBy = createdBy
            };

            // Step 2: Convert object → JSON string
            // { "Message": "Student created", "CreatedBy": "System" }
            var json = JsonSerializer.Serialize(payload);

            // Step 3: Wrap JSON in HTTP body format
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // Step 4: Send HTTP POST to Logging microservice
            await _httpClient.PostAsync("api/logs", content);
        }
    }
}