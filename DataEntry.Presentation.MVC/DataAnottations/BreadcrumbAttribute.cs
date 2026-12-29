namespace DataEntry.Presentation.MVC.DataAnottations
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false)]
    public class BreadcrumbAttribute : Attribute
    {
        public string Title { get; }

        public BreadcrumbAttribute(string title)
        {
            Title = title;
        }
    }

}
