using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Identity.Provider.ApplicationServices.DTO;
using Identity.Provider.ApplicationServices.DTO.Identity;
using Identity.Provider.ApplicationServices.DTO.Responses;
using Identity.Provider.ApplicationServices.Interfaces.Lookups;
using Identity.Provider.Core.Entities;
using Identity.Provider.Core.Interfaces;

namespace Identity.Provider.ApplicationServices.Services.LookupsServices
{
    public class ActionService : BaseService<Core.Entities.Action, ActionDto, int>
        , IActionService
    {
        private readonly IGenericRepository<Core.Entities.Action,int> _actionRepo;
        private readonly IMapper _mapper;
        public ActionService(IGenericRepository<Core.Entities.Action, int> actionRepo
            , IMapper mapper)
           : base(actionRepo, mapper)
        {
            _actionRepo = actionRepo;
            _mapper = mapper;
        }



    }
}
