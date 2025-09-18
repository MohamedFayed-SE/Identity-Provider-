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
using Microsoft.IdentityModel.Abstractions;

namespace Identity.Provider.ApplicationServices.Services.LookupsServices
{
    public class PolicyService : BaseService<Policy, PolicyDto, int>
        , IPolicyService
    {
        private readonly IGenericRepository<Policy,int> _policyRepo;
        private readonly IGenericRepository<PolicyAction, int> _clientActionsRepo;
        private readonly IMapper _mapper;
        public PolicyService(IGenericRepository<Policy,int> policyRepo
            , IGenericRepository<PolicyAction, int> policyActionsRepo
            , IMapper mapper
            )
           : base(policyRepo, mapper)
        {
            _policyRepo = policyRepo;
            _mapper = mapper;
            _clientActionsRepo = policyActionsRepo;
        }

        public override async Task<ServiceResponse<PolicyDto>> UpdateAsync(PolicyDto model)
        {
            try
            {
                var clientPolicy = await _policyRepo.FindByAsync(s => s.Id == model.Id, new List<string>() { "PolicyActions" });
                clientPolicy.Name = model.Name;
                clientPolicy.PolicyActions.Clear();
                foreach (var action in model.Actions)
                {
                    clientPolicy.PolicyActions.Add(new PolicyAction()
                    {
                        ActionId = action.ActionId,
                        ActionOrder = action.Order,
                    });
                }

                await _policyRepo.UpdateAsync(clientPolicy);
                await _policyRepo.SaveChangesAsync();
                return new ServiceResponse<PolicyDto>(_mapper.Map<PolicyDto>(model));
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        public override async Task<ServiceResponse<PolicyDto>> AddAsync(PolicyDto model)
        {
            try
            {
                var clientPolicy = new Policy()
                {
                    Name = model.Name,
                };

                foreach (var action in model.Actions)
                {
                    clientPolicy.PolicyActions.Add(new PolicyAction()
                    {
                        ActionId = action.ActionId,
                        ActionOrder = action.Order,
                    });
                }

                var result = await _policyRepo.AddAsync(clientPolicy);
                await _policyRepo.SaveChangesAsync();
                model.Id = result.Id;
                return new ServiceResponse<PolicyDto>(_mapper.Map<PolicyDto>(model));
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public async Task<ServiceResponse<ICollection<PolicyActionDto>>> GetPolicyActionsAsync()
        {
            var result = await _policyRepo.GetAllProjectedAsync(null, selector: P => new PolicyActionDto()
            {
                Id = P.Id,
                PolicyId = P.Id,
                PolicyName = P.Name,
                Actions = P.PolicyActions.OrderBy(cpa => cpa.ActionOrder).Select(S => new ActionPolicyDto()
                {
                    ActionId = S.ActionId,
                    ActionName = S.Action.Name,
                    ChangeStatus = S.Action.ChangeStatus,
                    DurationInMinutes = S.Action.DurationInMinutes,
                    NumberOfAttempedFailed = S.Action.NumberOfAttempedFailed,
                    Order = S.ActionOrder

                }).ToList()
            }, new List<string>() { "PolicyActions" });


            return new ServiceResponse<ICollection<PolicyActionDto>>(result);
        }
        public async Task<PolicyActionDto> GetPolicyActionsAsyncById(int policyId)
        {
            var result = await _policyRepo.GetAllProjectedAsync(filter: s => s.Id == policyId, selector: P => new PolicyActionDto()
            {

                PolicyId = P.Id,
                PolicyName = P.Name,
                Actions = P.PolicyActions.OrderBy(cpa => cpa.ActionOrder).Select(S => new ActionPolicyDto()
                {
                    ActionId = S.ActionId,
                    ChangeStatus = S.Action.ChangeStatus,
                    ActionName = S.Action.Name,
                    NumberOfAttempedFailed = S.Action.NumberOfAttempedFailed,
                    DurationInMinutes = S.Action.DurationInMinutes,
                    Order = S.ActionOrder

                }).ToList(),
            }, new List<string>() { "PolicyActions" });


            return result.FirstOrDefault();
        }
    }
}
