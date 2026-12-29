using DataEntry.Presentation.MVC.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Identity.Abstractions;
using Newtonsoft.Json.Linq;
using System.Text.Json;

namespace DataEntry.Presentation.MVC.Controllers
{
    public class BaseController : Controller
    {
        protected readonly ILogger<BaseController> _logger;
        protected readonly IDownstreamApi _api;
        protected readonly LoggedUserHelper _loggedUserHelper;
        protected readonly DownstreamApiHelper _downstreamApiHelper;

        public BaseController(LoggedUserHelper loggedUserHelper, DownstreamApiHelper downstreamApiHelper, IDownstreamApi api, ILogger<BaseController> logger)
        {
            _logger = logger;
            _loggedUserHelper = loggedUserHelper;
            _api = api;
            _downstreamApiHelper = downstreamApiHelper;
        }

        protected static T DeserializeProperty<T>(JsonElement root, string propertyName)
        {
            if (root.TryGetProperty(propertyName, out var element))
            {
                return System.Text.Json.JsonSerializer.Deserialize<T>(element.GetRawText(),
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? Activator.CreateInstance<T>();
            }
            return Activator.CreateInstance<T>();
        }


        protected T DeserializeJObjectProperty<T>(JObject source, string propertyName)
        {
            var token = source[propertyName];
            if (token != null)
            {
                var json = token.ToString();
                return System.Text.Json.JsonSerializer.Deserialize<T>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? Activator.CreateInstance<T>();
            }
            return Activator.CreateInstance<T>();
        }



        protected List<SelectListItem> GetSelectList(JsonElement root, string propertyName, string valueKey = "id", string textKey = "name")
        {
            if(!root.TryGetProperty(propertyName, out var arr) || arr.ValueKind != JsonValueKind.Array)
                return new List<SelectListItem>();

            return arr.EnumerateArray()
                .Select(item =>
                {
                    if (!item.TryGetProperty(valueKey, out var valueEl))
                        return null;

                    if (!item.TryGetProperty(textKey, out var textEl))
                        return null;

                    var value = valueEl.ValueKind == JsonValueKind.String
                        ? valueEl.GetString()
                        : valueEl.GetInt32().ToString();

                    var text = textEl.GetString();

                    return new SelectListItem { Value = value, Text = text };

                })
                .Where(x => x != null)
                .OrderBy(x => x!.Text)
                .ToList()!;
        }
    }
}
