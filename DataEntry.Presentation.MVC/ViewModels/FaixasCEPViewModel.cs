namespace DataEntry.Presentation.MVC.ViewModels
{
    public class FaixasCEPViewModel
    {
        public int IdFaixa { get; set; }

        public string UF { get;  set; }
        public string Localidade { get;  set; }
        public string CEP_Inicial { get; set; }
        public string CEP_Final { get;  set; }
    }
}
