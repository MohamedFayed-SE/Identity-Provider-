
using Identity.Provider.ApplicationServices.DTO;
using Identity.Provider.ApplicationServices.DTO.Identity;
using Identity.Provider.ApplicationServices.Interfaces.Lookups;
using Identity.Provider.ApplicationServices.Interfaces.Notifications;
using Identity.Provider.Core.Entities;
using Identity.Provider.Core.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Identity.Provider.Controllers.AdminDashBoard
{
    [Authorize(Roles = StringConstants.Roles.SuperAdmin + "," + StringConstants.Roles.DashBaordAdmin)]
    public class NotificationController : BaseAdminController
    {
        private readonly INotificationService _notificationService;
        public NotificationController(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll() =>
        GetAPIResponse(await _notificationService.GetAllAsync());

        [HttpPost("AddNotifications")]
        public async Task<IActionResult> AddNotifications([FromBody] CreateUpdateClientNotificationDto model) =>
            GetAPIResponse(await _notificationService.AddNotitifactionsAsync(model));
        [HttpPost("Add")]
        public async Task<IActionResult> Add([FromBody] ClientNotificationDto model) =>
           GetAPIResponse(await _notificationService.AddAsync(model));
        [HttpPost("Update")]
        public async Task<IActionResult> Update([FromBody] ClientNotificationDto model) =>
            GetAPIResponse(await _notificationService.UpdateAsync(model));
        [HttpPost("Delete/{id}")]
        public async Task<IActionResult> Delete(int id) =>
           GetAPIResponse(await _notificationService.DelteAsync(id));



    }
}
