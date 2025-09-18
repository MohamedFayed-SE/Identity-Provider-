using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Channels;
using System.Threading.Tasks;
using Identity.Provider.ApplicationServices.Configrations;
using Identity.Provider.ApplicationServices.Configrations.Models;
using Identity.Provider.ApplicationServices.DTO.Identity;
using Identity.Provider.ApplicationServices.DTO.Responses;
using Identity.Provider.ApplicationServices.Interfaces;
using Identity.Provider.ApplicationServices.ViewModels;
using Identity.Provider.Core.Entities;
using Identity.Provider.Core.Utility;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Identity.Provider.ApplicationServices.Services.BackGroundServices
{
    public class UserQueueBackgroundService : BackgroundService
    {
       
        private readonly IServiceScopeFactory _serviceScopeFactory;
        private readonly ILogger<UserQueueBackgroundService> _logger;   
        private IConnection _connection;
        private IChannel _channel;

        public UserQueueBackgroundService(IServiceScopeFactory serviceScopeFactory
            , ILogger<UserQueueBackgroundService> logger)
        {


            _serviceScopeFactory = serviceScopeFactory;
            _logger = logger;
           

        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
           var channel= await GetChannelAsync();
            var consumer = new AsyncEventingBasicConsumer(channel);
            CreateUserDto? user = null;
            var result = new ServiceResponse<string>();

            consumer.ReceivedAsync += async (model, ea) =>
            {
                try
                {
                    var bodyBytes = ea.Body.ToArray(); // The message body in byte[]
                    var message = Encoding.UTF8.GetString(bodyBytes);
                    user = JsonSerializer.Deserialize<CreateUserDto>(message);
                    var result = await AddUserAsync(user);
                    if (result.Succeeded)
                    {

                        await PublishToSuccessQueueAsync(user);
                        await channel.BasicAckAsync(ea.DeliveryTag, multiple: false);

                    }
                    else
                    {
                        var failedCretedUser = new FailedCreateUserDto(user, result.Message, result.Errors);

                        await PublishToFailedQueueAsync(failedCretedUser);
                        await channel.BasicAckAsync(ea.DeliveryTag, multiple: false);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError($"{ex?.Message} , InnerException {ex?.InnerException}");
                    FailedCreateUserDto failedCretedUser;
                    if (result.Errors !=null)
                      failedCretedUser = new FailedCreateUserDto(user, result.Message, result.Errors);
                    else
                    {
                        
                        failedCretedUser = new FailedCreateUserDto(user, $"{ex.Message},{ex.InnerException}");
                    }
                     

                    await PublishToFailedQueueAsync(failedCretedUser);
                    await channel.BasicAckAsync(ea.DeliveryTag, multiple: false);
                }
            };


                
               
            
            

            await channel.BasicConsumeAsync(queue: StringConstants.QueueNames.Users,
                                  autoAck: false,
                                  consumer: consumer);

        }

        private async Task InitializeConnectionAsync()
        {
            var mqSettings = AppSettings.GetSection<MQServerSettings>(StringConstants.AppSettingsKeys.RabbitMQSettings);
            var factory = new ConnectionFactory
            {
                HostName = mqSettings.HostName,
                Port = mqSettings.Port,
                UserName = mqSettings.UserName,
                Password = mqSettings.Password,
            };

             _connection = await  factory.CreateConnectionAsync();
             _channel = await _connection.CreateChannelAsync();

           await _channel.QueueDeclareAsync(queue: StringConstants.QueueNames.Users,
                                  durable: true,
                                  exclusive: false,
                                  autoDelete: false,
                                  arguments: null);
          
        }
        private async Task<IChannel> GetChannelAsync()
        {
            if (_channel == null || !_channel.IsOpen)
                await InitializeConnectionAsync();


            return _channel!;
        }
        private async Task PublishToFailedQueueAsync(FailedCreateUserDto user)
        {
            _logger.LogInformation($"Failed To Create  User:{user.Email} ,{user.PhoneNumber} , With Client Id {user.ClientId}");
            var failedChannel = await GetChannelAsync();

            await failedChannel.QueueDeclareAsync(queue: StringConstants.QueueNames.FailedUsers,
                                                  durable: true,
                                                  exclusive: false,
                                                  autoDelete: false,
                                                  arguments: null);

            var message=JsonSerializer.Serialize(user);
            var body = Encoding.UTF8.GetBytes(message);

            await failedChannel.BasicPublishAsync(exchange: "",
                                                  routingKey: StringConstants.QueueNames.FailedUsers,
                                                  body: body);

         
        }
        private async Task PublishToSuccessQueueAsync(CreateUserDto user)
        {
            _logger.LogInformation($"Success To Create  User:{user.Email} ,{user.PhoneNumber} , With Client Id {user.ClientId}");
            var successChannel = await GetChannelAsync();

            await successChannel.QueueDeclareAsync(queue: StringConstants.QueueNames.CreatedUser,
                                                  durable: true,
                                                  exclusive: false,
                                                  autoDelete: false,
                                                  arguments: null);

            var message = JsonSerializer.Serialize(user);
            var body = Encoding.UTF8.GetBytes(message);

            await successChannel.BasicPublishAsync(exchange: "",
                                                  routingKey: StringConstants.QueueNames.FailedUsers,
                                                  body: body);


        }
        private async Task<ServiceResponse<string>> AddUserAsync(CreateUserDto model)
        {
            var scope = _serviceScopeFactory.CreateScope();
            var authService = scope.ServiceProvider.GetRequiredService<IAuthService>();
            var user = new RegistrationUserDto()
            {
                UserName = model.UserName,
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                ClientId = model.ClientId,
                IsPhone = model.isPhone,
                PhoneNumber = model.PhoneNumber,
                RoleId = model.RoleId,

            };
           return await authService.RegistrationAsync(user,true);
            
        }
        

    }
}
