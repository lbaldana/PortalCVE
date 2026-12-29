namespace DataEntry.Opportunity.Application.DTOs
{

    //opp.OpportunityID
    //          ,opp.[OpportunityIDJupiter]
    //          ,opp.[OrgName]
    //          ,cli.[DocumentNumber]
    //          ,cli.[Group]
    //          ,cli.[BusinessUnit]
    //          ,opp.[OppDesc]
    //          ,'' as [Partner]
    //          ,'' as [Manager]
    //          ,opp.OppStatusReason
    //          ,'' as [Link]


    //[Keyless]
    public class OpportunitySearchResultDto
    {

        public int OpportunityID { get; set; }

        public string? OpportunityIDJupiter { get; set; }

        public string? OrgName { get; set; }

        public string? DocumentNumber { get; set; }

        public string? Group { get; set; }

        public string? BusinessUnit { get; set; }

        public string? OppDesc { get; set; }

        public string? Partner { get; set; }

        public string? Manager { get; set; }

        public string? OppStatusDesc { get; set; }

        public string? Link { get; set; }
    }
}
