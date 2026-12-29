namespace DataEntry.Presentation.MVC.Helpers
{

    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Reflection;

    public static class DashboardDictionaryBuilder
    {
        public static Dictionary<string, object?> ToColumnsDictionary(object viewModel)
        {
            var dict = new Dictionary<string, object?>();

            var props = viewModel.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (var prop in props)
            {
                // Pega DisplayName (se existir), senão usa o nome da propriedade
                var displayAttr = prop.GetCustomAttribute<DisplayAttribute>();
                var key = displayAttr?.Name ?? prop.Name;

                var value = prop.GetValue(viewModel);

                object? normalized = NormalizeValue(value, prop.PropertyType);
                dict[key] = normalized;
            }

            return dict;
        }

        private static object? NormalizeValue(object? value, Type type)
        {
            if (value == null) return null;

            // Trata bool e bool?
            if (type == typeof(bool) || type == typeof(bool?))
            {
                bool b = (bool)value;
                return b ? "true" : "false";
            }

            // Mantém string como está
            if (type == typeof(string))
            {
                return value;
            }

            // Converte outros tipos para string
            return value.ToString();
        }
    }

}
