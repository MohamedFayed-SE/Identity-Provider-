using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Identity.Provider.ApplicationServices.Configrations.Models;
using Identity.Provider.ApplicationServices.Configrations;
using Identity.Provider.ApplicationServices.Helper;
using Identity.Provider.Core.Entities;
using Identity.Provider.Core.Utility;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;


namespace Identity.Provider.ApplicationServices.Extensions
{
    public static class UserManagerExtentions
    {

        /// <summary>
        ///  this function to get spafice User By User Id And ClientId (App Name)
        /// </summary>
        /// <param name="userManager"></param>
        /// <param name="email"></param>
        /// <param name="ClientId"></param>
        /// <returns></returns>
        //public static async Task<User> FindUserByEmailWithClientIdAsync(this UserManager<User> userManager,string email,string ClientId)
        //{
        //    var result = await userManager.Users.Include(s => s.Client)
        //          .ThenInclude(s => s.Properties)
        //          .FirstOrDefaultAsync(s => s.Email == email && s.Client.ClientId == ClientId);
        //    return result;

        //}
        //public static async Task<User> FindUserByEmailWithClientIdAsync(this UserManager<User> userManager, string email, int ClientId)
        //{
        //    var result = await userManager.Users.Include(s=>s.Client)
        //        .ThenInclude(s=>s.Properties)
        //        .FirstOrDefaultAsync(s => s.Email == email && s.Client.Id == ClientId);
        //    return result;

        //}
        

        public static async Task<User> FindUserByEmailAndClientIdAsync(this UserManager<User> userManager, string email, int ClientId)
        {
            var result = await userManager.Users.Include(s=>s.Client)
                .FirstOrDefaultAsync(s => s.NormalizedEmail==email.Normalize() && s.ClientId == ClientId);
            return result;

        }
        /// <summary>
        ///  this function to get spafice User By User Id And ClientId (App Name)
        /// </summary>
        /// <param name="userManager"></param>
        /// <param name="phoneNumber"></param>
        /// <param name="ClientId"></param> // Application Or Channel Name
        /// <returns></returns>
        public static async Task<User> FindUserByPhoneNumberWithClientIdAsync(this UserManager<User> userManager, string phoneNumber, string ClientId)
        {
            var result = await userManager.Users.Include("Client").ToListAsync();
            return result.FirstOrDefault(s => s.PhoneNumber ==phoneNumber  && s.Client.ClientId == ClientId);

        }
        /// <summary>
        ///  this function to get spafice User By User Id And ClientId (App Name)
        /// </summary>
        /// <param name="userManager"></param>
        /// <param name="userName"></param>
        /// <param name="ClientId"></param> // Application Or Channel Name
        /// <returns></returns>
        public static async Task<User> FindUserByUserNameWithClientIdAsync(this UserManager<User> userManager, string userName, string ClientId)
        {
            var result = await userManager.Users.Include("Client").ToListAsync();
            return result.FirstOrDefault(s => s.UserName == userName && s.Client.ClientId == ClientId);

        }






    }
}
    

