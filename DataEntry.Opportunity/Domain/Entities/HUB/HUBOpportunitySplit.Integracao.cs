namespace DataEntry.Opportunity.Domain.Entities.HUB;

public partial class HUBOpportunitySplit
{
    // Retorno da integração: não vem da tela e não pode se perder quando as splits são regravadas
    public void ManterRetornoIntegracao(HUBOpportunitySplit anterior)
    {
        MemberFirm = anterior.MemberFirm;
        SplitAmountUsd = anterior.SplitAmountUsd;
    }
}
