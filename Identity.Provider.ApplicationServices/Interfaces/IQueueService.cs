using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RabbitMQ.Client;

namespace Identity.Provider.ApplicationServices.Interfaces
{
    public interface IQueueService
    {
        Task<bool> PublishAsync<T>(string queueName, IEnumerable<T> messages);
        Task<bool> PublishAsync<T>(string queueName, string message);
       // Task<IChannel> OpenMqConnectionAsync();
    }
}
