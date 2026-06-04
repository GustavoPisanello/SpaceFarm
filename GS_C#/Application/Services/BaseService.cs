namespace GS_C_.Application.Services
{
    public abstract class BaseService
    {
        protected readonly ILogger _logger;

        protected BaseService(ILogger logger)
        {
            _logger = logger;
        }

        protected void LogInfo(string message)
        {
            _logger.LogInformation("[{Timestamp}] {Message}", DateTime.UtcNow, message);
        }

        protected void LogError(string message, Exception e)
        {
            _logger.LogError(e, "[{Timestamp}] ERRO: {Message}", DateTime.UtcNow, message);
        }

        public abstract Task<bool> validateEntity(int id);
    }
}
