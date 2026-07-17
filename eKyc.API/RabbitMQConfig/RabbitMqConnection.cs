using RabbitMQ.Client;

namespace eKyc.API.RabbitMQConfig
{
    public class RabbitMqConnection : IRabbitMqConnection, IAsyncDisposable
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<RabbitMqConnection> _logger;
        private IConnection? _connection;
        private readonly SemaphoreSlim _connectionLock = new SemaphoreSlim(1, 1);
        public RabbitMqConnection(IConfiguration configuration, ILogger<RabbitMqConnection> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }
        public async Task<IConnection> GetConnectionAsync()
        {
            if (_connection is { IsOpen: true })
            {
                return _connection;
            }
            await _connectionLock.WaitAsync();

            try
            {
                if (_connection is { IsOpen: true })
                {
                    return _connection;
                }

                var factory = new ConnectionFactory
                {
                    HostName = _configuration["RabbitMQ:Host"],
                    AutomaticRecoveryEnabled = true,
                    NetworkRecoveryInterval = TimeSpan.FromSeconds(5),
                    TopologyRecoveryEnabled = true
                };
                _connection = await factory.CreateConnectionAsync();

                return _connection;
            }
            finally
            {
                _connectionLock.Release();
            }
        }
        public async ValueTask DisposeAsync()
        {
            if (_connection is not null)
            {
                await _connection.DisposeAsync();
            }
            _connectionLock.Dispose();
        }
    }
}
