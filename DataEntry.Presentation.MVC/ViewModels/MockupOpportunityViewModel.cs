namespace DataEntry.Presentation.MVC.ViewModels
{

    public enum OpportunityStage
    {
        Qualification = 1,
        Proposal = 2,
        Negotiation = 3,
        Won = 4,
        Lost = 5
    }

    public enum OpportunityStatus
    {
        Open = 1,
        ClosedWon = 2,
        ClosedLost = 3,
        OnHold = 4
    }

    public class OpportunityItemVm
    {
        public Guid OpportunityId { get; set; }
        public string Title { get; set; } = string.Empty;

        public decimal Amount { get; set; }
        public int ProbabilityPercent { get; set; } // 0–100
        public DateTime? CloseDate { get; set; }

        public OpportunityStage Stage { get; set; }
        public OpportunityStatus Status { get; set; }

        public Guid AccountId { get; set; }
        public string AccountName { get; set; } = string.Empty;

        public bool IsChild { get; set; } // true if belongs to a child account
        public Guid ParentAccountId { get; set; }
        public string ParentAccountName { get; set; } = string.Empty;
    }

    public class OpportunityGroupVm
    {
        public Guid ParentAccountId { get; set; }
        public string ParentAccountName { get; set; } = string.Empty;

        public List<OpportunityItemVm> Opportunities { get; set; } = new();

        // KPIs
        public decimal TotalAmount => Opportunities.Sum(o => o.Amount);
        public int TotalCount => Opportunities.Count;
        public int OpenCount => Opportunities.Count(o => o.Status == OpportunityStatus.Open || o.Status == OpportunityStatus.OnHold);
        public int WonCount => Opportunities.Count(o => o.Status == OpportunityStatus.ClosedWon);
        public int LostCount => Opportunities.Count(o => o.Status == OpportunityStatus.ClosedLost);

        public IDictionary<OpportunityStage, List<OpportunityItemVm>> GroupedByStage =>
            Opportunities
                .GroupBy(o => o.Stage)
                .OrderBy(g => g.Key)
                .ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.Amount).ToList());
    }

    public class OpportunityBoardVm
    {
        public OpportunityGroupVm Group { get; set; } = new();
        public OpportunityStage? StageFilter { get; set; }
        public OpportunityStatus? StatusFilter { get; set; }
    }

    public class DetailsWithSidebarVm
    {
        public Guid SelectedOpportunityId { get; set; }
        public OpportunityItemVm? Parent { get; set; }
        public List<OpportunityItemVm> Children { get; set; } = new();

    }


    public class MockupOpportunitySummaryVm
    {
        public string OpportunityId { get; set; } = string.Empty;  // string para casar com seu OpportunityGUID
        public string Title { get; set; } = string.Empty;
        public string AccountName { get; set; } = string.Empty;
        public string ParentAccountName { get; set; } = string.Empty;
        public decimal Amount { get; set; } = 0m;                  // opcional
        public byte Stage { get; set; } = 0;                       // opcional (caso use ids)
        public byte Status { get; set; } = 0;                      // opcional
    }

}
