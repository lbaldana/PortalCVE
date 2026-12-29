namespace DataEntry.Presentation.MVC.ViewModels
{ 
        public class ClientPropertiesChangeViewModel(string propertyName, object? oldValue, object? newValue)
        {
            public string PropertyName { get; set; } = propertyName;
            public object? OldValue { get; set; } = oldValue;
            public object? NewValue { get; set; } = newValue;
        }
}

