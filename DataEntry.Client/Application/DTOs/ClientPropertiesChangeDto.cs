using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntry.Client.Application.DTOs
{
    public class ClientPropertiesChangeDto(string propertyName, object? oldValue, object? newValue)
    {
        public string PropertyName { get; set; } = propertyName;
        public object? OldValue { get; set; } = oldValue;
        public object? NewValue { get; set; } = newValue;
    }
}
