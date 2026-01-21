using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace ApiEmpleado.Middleware
{
    public class GatewayHeaderMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IConfiguration _configuration;
        private const string GatewayHeader = "X-Gateway-Request";

        public GatewayHeaderMiddleware(RequestDelegate next, IConfiguration configuration)
        {
            _next = next;
            _configuration = configuration;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Si la cabecera existe, simplemente pasa al siguiente middleware en la cadena.
            if (context.Request.Headers.ContainsKey(GatewayHeader))
            {
                await _next(context);
                return;
            }

            // Si NO existe la cabecera, revisa si el Gateway está encendido
            // (intentando conectarse al puerto del Gateway)
            var gatewayUrl = _configuration["GatewayUrl"] ?? "http://localhost:5000/health";
            bool gatewayUp = false;
            try
            {
                // Configuramos un handler para ignorar errores de certificado SSL en localhost
                var handler = new HttpClientHandler
                {
                    ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
                };

                using (var httpClient = new System.Net.Http.HttpClient(handler))
                {
                    var response = await httpClient.GetAsync(gatewayUrl);
                    gatewayUp = response.IsSuccessStatusCode;
                }
            }
            catch (Exception ex)
            {
                // Loguear el error para saber por qué falla la detección del Gateway
                Console.WriteLine($"[GatewayHeaderMiddleware] No se pudo contactar al Gateway en {gatewayUrl}. Error: {ex.Message}");
                gatewayUp = false;
            }

            if (gatewayUp)
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                await context.Response.WriteAsync("Direct access is not allowed while the API Gateway is running.");
                return;
            }

            // Si el gateway NO está arriba, permite el acceso directo (útil para debug/desarrollo)
            await _next(context);
        }
    }
}
