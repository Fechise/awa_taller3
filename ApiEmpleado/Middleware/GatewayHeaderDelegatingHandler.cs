using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace ApiGateway.Handlers
{
    public class GatewayHeaderDelegatingHandler : DelegatingHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            // Agregamos la cabecera para que ApiEmpleado sepa que venimos del Gateway
            request.Headers.Add("X-Gateway-Request", "true");
            return await base.SendAsync(request, cancellationToken);
        }
    }
}
