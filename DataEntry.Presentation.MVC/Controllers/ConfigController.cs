using AutoMapper.Features;
using DataEntry.Client.Application.DTOs;
using DataEntry.Client.Application.Interfaces;
using DataEntry.Client.Application.Options;
using DataEntry.Client.Domain.Entities;
using DataEntry.Presentation.MVC.Helpers;
using DataEntry.Presentation.MVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.Identity.Abstractions;
using Newtonsoft.Json;
using System.Diagnostics.Metrics;
using System.Net.Http;
using System.Text.Json;

namespace DataEntry.Presentation.MVC.Controllers
{
    public class ConfigController : BaseController
    {
        private readonly FeatureOptions _features;

        public ConfigController(
                    LoggedUserHelper loggedUserHelper,
                    DownstreamApiHelper downstreamApiHelper,
                    ILogger<ConfigController> logger,
                    IOptions<FeatureOptions> options
                ) : base(loggedUserHelper, downstreamApiHelper, api: null, logger)
        {
            _features = options.Value;
        }


        [AllowAnonymous]
        [HttpGet]
        public IActionResult Get()
        {
            return Json(new
            {
                permitirCnpjAlfanumerico = _features.PermitirCnpjAlfanumerico,
                mockAPIReceita = _features.MockAPIReceita
            });
        }
    }
}
