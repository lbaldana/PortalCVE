using AutoMapper;
using DataEntry.Opportunity.Application.DTOs;
using DataEntry.Opportunity.Domain.Entities;

public class OpportunityProfile : Profile
{
    public OpportunityProfile()
    {



        //CreateMap<Category, CategoryDto>();
        //CreateMap<CategoryDto, Category>();
        CreateMap<OpportunitySecurityAccess, OpportunitySecurityAccessDto>();
        CreateMap<OpportunitySecurityAccessDto,OpportunitySecurityAccess>();

        CreateMap<Opportunity, OpportunityDto>();
        CreateMap<OpportunityDto, Opportunity>();

        CreateMap<OpportunityDashboard, OpportunityDashboardDto>();
        CreateMap<OpportunityDashboardDto, OpportunityDashboard>();

        //CreateMap<OpportunityClientData, OpportunityClientDataDto>();
        //CreateMap<OpportunityClientDataDto, OpportunityClientData>();

        //CreateMap<OpportunityDetails, OpportunityDetailsDto>();
        //CreateMap<OpportunityDetailsDto, OpportunityDetails>();

        //CreateMap<OpportunityHoursForecast, OpportunityHoursForecastDto>();
        //CreateMap<OpportunityHoursForecastDto, OpportunityHoursForecast>();

        //CreateMap<OpportunityManagementData, OpportunityManagementDataDto>();
        //CreateMap<OpportunityManagementDataDto, OpportunityManagementData>();

        //CreateMap<OpportunityScope, OpportunityScopeDto>();
        //CreateMap<OpportunityScopeDto, OpportunityScope>();


    }
}
