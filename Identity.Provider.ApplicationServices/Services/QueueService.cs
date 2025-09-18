using System.Text;
using System.Text.Json;
using Identity.Provider.ApplicationServices.Configrations;
using Identity.Provider.ApplicationServices.Configrations.Models;
using Identity.Provider.ApplicationServices.Interfaces;
using Identity.Provider.Core.Utility;
using RabbitMQ.Client;

namespace Identity.Provider.ApplicationServices.Services
{
    public class QueueService : IQueueService, IAsyncDisposable
    {
        private readonly ConnectionFactory _factory;
        private IConnection? _connection;
        private IChannel? _channel;

        public QueueService()
        {
            var queueSettings = AppSettings.GetSection<MQServerSettings>(StringConstants.AppSettingsKeys.RabbitMQSettings);

            _factory = new ConnectionFactory
            {
                HostName = queueSettings.HostName,
                Port = queueSettings.Port,
                UserName = queueSettings.UserName,
                Password = queueSettings.Password,
                
            };
        }

        private async Task<IChannel> GetOrCreateChannelAsync()
        {
            if (_connection == null || !_connection.IsOpen)
            {
                _connection = await _factory.CreateConnectionAsync();
            }

            if (_channel == null || !_channel.IsOpen)
            {
                _channel = await _connection.CreateChannelAsync();
            }

            return _channel;
        }

        public async Task<bool> PublishAsync<T>(string queueName, IEnumerable<T> messages)
        {
            try
            {
                var channel = await GetOrCreateChannelAsync();

                await channel.QueueDeclareAsync(queue: queueName,
                                                durable: true,
                                                exclusive: false,
                                                autoDelete: false,
                                                arguments: null);

                foreach (var message in messages)
                {
                    var json = JsonSerializer.Serialize(message);
                    var body = Encoding.UTF8.GetBytes(json);

                    await channel.BasicPublishAsync(exchange: "",
                                                    routingKey: queueName,
                                                    mandatory: false,
                                                    body: body);
                }

                return true;
            }
            catch (Exception ex)
            {
                // Log exception here if needed
                throw;
            }
        }

        public async Task<bool> PublishAsync<T>(string queueName, string message)
        {
            try
            {
                var channel = await GetOrCreateChannelAsync();

                await channel.QueueDeclareAsync(queue: queueName,
                                                durable: true,
                                                exclusive: false,
                                                autoDelete: false,
                                                arguments: null);

                var json = JsonSerializer.Serialize(message);
                var body = Encoding.UTF8.GetBytes(json);

                await channel.BasicPublishAsync(exchange: "",
                                                routingKey: queueName,
                                                mandatory: false,
                                                body: body);

                return true;
            }
            catch (Exception ex)
            {
                // Log exception here if needed
                throw;
            }
        }

        public async ValueTask DisposeAsync()
        {
            if (_channel != null)
                await _channel.CloseAsync();

            if (_connection != null)
                await _connection.CloseAsync();
        }
    }
}













//using System.Text;
//using System.Text.Json;
//using System.Threading;
//using Identity.Provider.ApplicationServices.Configrations;
//using Identity.Provider.ApplicationServices.Configrations.Models;
//using Identity.Provider.ApplicationServices.Interfaces;
//using Identity.Provider.Core.Utility;
//using RabbitMQ.Client;
//using RabbitMQ.Client.Exceptions;

//namespace Identity.Provider.ApplicationServices.Services
//{
//    public class QueueService: IQueueService
//    {
//        private readonly ConnectionFactory _factory;

//        public QueueService()
//        {
//            var queueSettings = AppSettings.GetSection<MQServerSettings>(StringConstants.AppSettingsKeys.RabbitMQSettings);
//            _factory = new ConnectionFactory()
//            {
//                HostName = queueSettings.HostName,
//                Port = queueSettings.Port,
//                UserName = queueSettings.UserName,
//                Password = queueSettings.Password
//            };
//        }
//        /// <summary>
//        ///  publishing List of messages
//        /// </summary>
//        /// <typeparam name="T"></typeparam>
//        /// <param name="queueName"></param>
//        /// <param name="messages"></param>
//        /// <returns></returns>
//        public async Task<bool> PublishAsync<T>(string queueName, IEnumerable<T> messages)
//        {
//            try
//            {

//                var channel = await OpenMqConnectionAsync();

//                var result = await channel.QueueDeclareAsync(queue: queueName,
//                                                           durable: true
//                                                           , exclusive: false
//                                                           , autoDelete: false
//                                                           , arguments: null);

//                foreach (var message in messages)
//                {
//                    var json = JsonSerializer.Serialize(message);
//                    var body = Encoding.UTF8.GetBytes(json);
//                   await channel.BasicPublishAsync(exchange: "", routingKey: queueName, mandatory: false, body: body);

//                }
//                return true;
//            } catch (Exception ex)
//            {
//                throw ex;
//            }

//        }
//        public async Task<bool> PublishAsync<T>(string queueName, T message)
//        {
//            try
//            {

//                var channel = await OpenMqConnectionAsync();

//                var result = await channel.QueueDeclareAsync(queue: queueName,
//                                                           durable: true
//                                                           , exclusive: false
//                                                           , autoDelete: false
//                                                           , arguments: null);

//                var json = JsonSerializer.Serialize(message);
//                var body = Encoding.UTF8.GetBytes(json);
//                await channel.BasicPublishAsync(exchange: "", routingKey: queueName, mandatory: false, body: body);

//                return true;
//            }
//            catch (Exception ex)
//            {
//                throw ex;
//            }

//        }


//        public async Task<IChannel> OpenMqConnectionAsync()
//        {
//            await using var connection = await _factory.CreateConnectionAsync();
//            await using var channel = await connection.CreateChannelAsync();
//            return channel;
//        }
//    }
//}

