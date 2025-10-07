using Framework.Exceptions;
using Grpc.Core;
using Grpc.Core.Interceptors;
using Microsoft.Extensions.Logging;

namespace Framework.Interceptors
{
    public sealed class ExceptionInterceptor : Interceptor
    {

        private readonly ILogger<ExceptionInterceptor> _logger;

        public ExceptionInterceptor(ILogger<ExceptionInterceptor> logger)
        {
            _logger = logger;
        }

        public override Task<TResponse> UnaryServerHandler<TRequest, TResponse>(TRequest request, ServerCallContext context, UnaryServerMethod<TRequest, TResponse> continuation)
        {
            return AsyncHandle(() => base.UnaryServerHandler(request, context, continuation), context);
        }

        private async Task<TResponse> AsyncHandle<TResponse>(Func<Task<TResponse>> handler, ServerCallContext context) where TResponse : class
        {
            try
            {
                return await handler.Invoke();
            }
            catch (Exception ex)
            {
                var traceId = context.GetHttpContext()?.TraceIdentifier ?? string.Empty;
                //_logger.LogErrorWithTraceId(ex, ex.Message, traceId);
                throw new RpcException(new Status(GetStatusCode(ex), ex.Message), new Metadata { { "traceId", traceId ?? string.Empty } }, ex.Message);
            }
        }

        private StatusCode GetStatusCode(Exception ex) => ex switch
        {
            NotFoundException => StatusCode.NotFound,
            _ => StatusCode.Internal,
        };
    }
}
