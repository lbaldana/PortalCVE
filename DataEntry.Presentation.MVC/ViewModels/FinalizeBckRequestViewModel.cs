namespace DataEntry.Presentation.MVC.ViewModels
{
    public class FinalizeBckRequestViewModel
    {
        public int ClientId { get; set; }
        public int BckId { get; set; } // 0 = novo

        public string Business { get; set; } = string.Empty;
        public int BckTypeId { get; set; }

        public string BckID_SN { get; set; } = string.Empty;

        // Datas vêm como string dd/MM/yyyy

        public string BckCreation_SN { get; set; } = string.Empty;
        public string BckFinalization_SN { get; set; } = string.Empty;
        public string LastUpdate { get; set; } = string.Empty;

        public bool isMigrated { get; set; }
    }

}
