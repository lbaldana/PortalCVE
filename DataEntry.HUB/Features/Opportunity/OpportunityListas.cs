// Gerado por gerar_api_campos.py listas a partir do dicionário. Não editar à mão.
namespace DataEntry.HUB.Features.Opportunity;

public static class OpportunityListas
{
    public static readonly (string Campo, string Rotulo, string Lista, Func<OpportunityFields, string?> Ler)[] Principais =
    [
        (nameof(OpportunityFields.TipoRequisicao), "Tipo de solicitação", "TipoRequisicao", c => c.TipoRequisicao),
        (nameof(OpportunityFields.AberturaNovoEngagement), "Abertura de novo engagement?", "AberturaNovoEngagement", c => c.AberturaNovoEngagement),
        (nameof(OpportunityFields.OportunidadeJaCriada), "A oportunidade já foi criada?", "OportunidadeJaCriada", c => c.OportunidadeJaCriada),
        (nameof(OpportunityFields.TipoDocumento), "Tipo de documento", "TipoDocumento", c => c.TipoDocumento),
        (nameof(OpportunityFields.UtilizarDrmsExistente), "Será utilizado um DRMS existente?", "UtilizarDrmsExistente", c => c.UtilizarDrmsExistente),
        (nameof(OpportunityFields.Stage), "Stage", "StageName", c => c.Stage),
        (nameof(OpportunityFields.MotivoEncerramento), "Motivo do encerramento", "gCRM_Reason_for_Won_Lost_Abandoned__c", c => c.MotivoEncerramento),
        (nameof(OpportunityFields.OrigemOportunidade), "Source of Opportunity", "gCRM_Source_of_Opportunity__c", c => c.OrigemOportunidade),
        (nameof(OpportunityFields.ReferralSourceCategory), "Referral Source Category", "gCRM_Referral_Source_Category__c", c => c.ReferralSourceCategory),
        (nameof(OpportunityFields.PrimaryGeography), "Primary Geography", "gCRM_Country__c", c => c.PrimaryGeography),
        (nameof(OpportunityFields.ContractingCurrency), "Contracting Currency", "CurrencyIsoCode", c => c.ContractingCurrency),
        (nameof(OpportunityFields.ImoSgo), "IMO/SGO", "IMO_SGO", c => c.ImoSgo),
        (nameof(OpportunityFields.IsParentFrameworkAgreement), "Is this a Parent Framework Agreement?", "gCRM_Is_this_a_Parent_Framework_Agreemen__c", c => c.IsParentFrameworkAgreement),
        (nameof(OpportunityFields.IsChildFrameworkAgreement), "Is this a Child Framework Agreement?", "gCRM_Is_this_a_Child_Framework_Agreement__c", c => c.IsChildFrameworkAgreement),
        (nameof(OpportunityFields.OfficeLocation), "Office Location", "gCRM_Office_Location__c", c => c.OfficeLocation),
        (nameof(OpportunityFields.OralsAnticipated), "Orals Anticipated?", "gCRM_Are_Orals_Anticipated__c", c => c.OralsAnticipated),
        (nameof(OpportunityFields.RfpProcess), "Will there be a RFP Process?", "gCRM_Will_There_Be_An_RFP_Process__c", c => c.RfpProcess),
        (nameof(OpportunityFields.EngagementIndustry), "Engagement Industry", "gCRM_Engagement_Industry__c", c => c.EngagementIndustry),
        (nameof(OpportunityFields.EngagementSector), "Engagement Sector", "gCRM_Engagement_Sector__c", c => c.EngagementSector),
        (nameof(OpportunityFields.G2GOverallRating), "Overall Rating", "G2G_Status", c => c.G2GOverallRating),
        (nameof(OpportunityFields.RelationshipsQ1), "Status", "G2G_Status", c => c.RelationshipsQ1),
        (nameof(OpportunityFields.BrandQ1), "Status", "G2G_Status", c => c.BrandQ1),
        (nameof(OpportunityFields.BrandQ5), "Is another firm an incumbent?", "G2G_Incumbent", c => c.BrandQ5),
        (nameof(OpportunityFields.TeamQ1), "Status", "G2G_Status", c => c.TeamQ1),
        (nameof(OpportunityFields.SolutionQ1), "Status", "G2G_Status", c => c.SolutionQ1),
        (nameof(OpportunityFields.PricingQ1), "Status", "G2G_Status", c => c.PricingQ1),
        (nameof(OpportunityFields.OralsQ1), "Status", "G2G_Status", c => c.OralsQ1),
        (nameof(OpportunityFields.AnalistaResponsavel), "Analista responsável", "AnalistaResponsavelBck", c => c.AnalistaResponsavel),
        (nameof(OpportunityFields.DccsExistente), "DCCS existente?", "DccsExistente", c => c.DccsExistente),
    ];

    public static readonly (string Campo, string Rotulo, string Lista, Func<OpportunitySplitFields, string?> Ler)[] Split =
    [
        (nameof(OpportunitySplitFields.AreAssetsInvolved), "Are Assets Involved?", "gCRM_Are_Assets_Involved__c", c => c.AreAssetsInvolved),
        (nameof(OpportunitySplitFields.IncludesGrowthPlatforms), "Includes Growth Platforms (Alliance/TR)?", "gCRM_Are_There_Opportunity_Alliances__c", c => c.IncludesGrowthPlatforms),
        (nameof(OpportunitySplitFields.SplitGeography), "Split Geography", "gCRM_Country__c", c => c.SplitGeography),
        (nameof(OpportunitySplitFields.ClientServiceLevel1), "Client Service Level 1", "ClientServiceLevel1", c => c.ClientServiceLevel1),
        (nameof(OpportunitySplitFields.ClientServiceLevel2), "Client Service Level 2", "ClientServiceLevel2", c => c.ClientServiceLevel2),
        (nameof(OpportunitySplitFields.ClientServiceLevel3), "Client Service Level 3", "ClientServiceLevel3", c => c.ClientServiceLevel3),
        (nameof(OpportunitySplitFields.ClientServiceLevel4), "Client Service Level 4", "ClientServiceLevel4", c => c.ClientServiceLevel4),
        (nameof(OpportunitySplitFields.LocalClientServiceLevel), "Local Client Service Level", "LocalClientServiceLevel", c => c.LocalClientServiceLevel),
        (nameof(OpportunitySplitFields.OfficeLocation), "Office Location", "gCRM_Office_Location__c", c => c.OfficeLocation),
        (nameof(OpportunitySplitFields.AccessType), "Access Type", "gCRM_Access_Type__c", c => c.AccessType),
    ];
}
