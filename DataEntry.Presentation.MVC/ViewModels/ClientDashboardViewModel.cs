namespace DataEntry.Presentation.MVC.ViewModels
{
    public class ClientDashboardViewModel
    {

        public IEnumerable<ClientDashboardByCCViewModel> ClientDashboardByCC { get; set; }

        public string Title { get; set; } = "Client Dashboard";
        public DateTime GeneratedAt { get; set; } = DateTime.Now;

        // 1) Pie: New vs Changes
        public int NewRegistrations { get; set; }
        public int ProfileChanges { get; set; }

        // 2) Changes per month (two types + total)
        public IList<string> Months { get; set; } = new List<string>();
        public IList<int> ChangesTypeA { get; set; } = new List<int>(); // e.g., "Dados Pessoais"
        public IList<int> ChangesTypeB { get; set; } = new List<int>(); // e.g., "Endereço/Contato"
        public IList<int> ChangesTotal { get; set; } = new List<int>();  // A+B

        // 3) New per month (two types + total)
        public IList<int> NewTypeA { get; set; } = new List<int>();      // e.g., "Web"
        public IList<int> NewTypeB { get; set; } = new List<int>();      // e.g., "Importado"
        public IList<int> NewTotal { get; set; } = new List<int>();      // A+B

        // 4) Status bar
        public IList<string> StatusLabels { get; set; } = new List<string>();
        public IList<int> StatusCounts { get; set; } = new List<int>();

        public IList<string> RangeFinishedLabels { get; set; } = new List<string>();
        public IList<int> RangeFinishedCounts { get; set; } = new List<int>();

        public IList<string> RangeStatusLabels { get; set; } = new List<string>();
        public IList<int> RangeStatusCounts { get; set; } = new List<int>();

    }
}
