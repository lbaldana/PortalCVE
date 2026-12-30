using DataEntry.Audit.Application.Interfaces;
using DataEntry.Audit.Application.Services;
using DataEntry.Audit.Domain.Interfaces.Repositories;
using DataEntry.Audit.Domain.Interfaces.Services;
using DataEntry.Audit.Domain.Services;
using DataEntry.Client.Application.Interfaces;
using DataEntry.Client.Application.Options;
using DataEntry.Client.Application.Services;
using DataEntry.Client.Domain.Interfaces.Repositories;
using DataEntry.Client.Domain.Interfaces.Services;
using DataEntry.Client.Domain.Services;
using DataEntry.HUB.Application;
using DataEntry.Identity.Application.Interfaces;
using DataEntry.Identity.Application.Services;
using DataEntry.Identity.Domain.Interfaces.Repositories;
using DataEntry.Identity.Domain.Interfaces.Services;
using DataEntry.Identity.Domain.Repositories;
using DataEntry.Identity.Domain.Services;
using DataEntry.Infrastructure.Interceptors;
using DataEntry.Infrastructure.Persistence.Contexts;
using DataEntry.Infrastructure.Repositories;
using DataEntry.Infrastructure.Repositories.HUB;
using DataEntry.Infrastructure.Services;
using DataEntry.Infrastructure.UnitOfWork;
using DataEntry.Integration.Domain.Interfaces.Repositories;
using DataEntry.Integration.Domain.Interfaces.Services;
using DataEntry.Integration.Domain.Services;
using DataEntry.Notification.Application.Services;
using DataEntry.Notification.Domain.Interfaces.Repositories;
using DataEntry.Notification.Domain.Interfaces.Services;
using DataEntry.Notification.Domain.Services;
using DataEntry.Opportunity.Application.Interfaces;
using DataEntry.Opportunity.Application.Services;
using DataEntry.Opportunity.Domain.Entities.HUB;
using DataEntry.Opportunity.Domain.Interfaces.Repositories;
using DataEntry.Opportunity.Domain.Interfaces.Repositories.HUB;
using DataEntry.Opportunity.Domain.Interfaces.Services;
using DataEntry.Opportunity.Domain.Services;
using DataEntry.Shared.Common.Interfaces;
using DataEntry.Shared.Common.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.CookiePolicy;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Web;

namespace DataEntry.Presentation.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Configuração de Logging
            builder.Logging.ClearProviders();
            builder.Logging.AddConsole();
            builder.Logging.AddDebug();

            // Configurações do SMTP
            builder.Services.Configure<SmtpSettings>(builder.Configuration.GetSection("SmtpSettings"));
            builder.Services.AddTransient<MailManager>();

            // Add services to the container.
            builder.Services.AddControllers();
            // GetAssemblies() só retorna assemblies já carregados; carrega explicitamente os DataEntry.* para achar os Profiles
            var mapperAssemblies = Directory.GetFiles(AppContext.BaseDirectory, "DataEntry.*.dll")
                .Select(System.Reflection.Assembly.LoadFrom)
                .Concat(AppDomain.CurrentDomain.GetAssemblies())
                .Distinct()
                .ToArray();
            builder.Services.AddAutoMapper(cfg => { }, mapperAssemblies);

            builder.Services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssemblies(
                    typeof(ApplicationLayer).Assembly,
                    typeof(Program).Assembly
                );
                cfg.AddOpenBehavior(typeof(DataEntry.HUB.Behaviors.ValidationBehavior<,>));
            });

            // HUB
            foreach (var validatorType in typeof(ApplicationLayer).Assembly.GetTypes()
                         .Where(t => t is { IsClass: true, IsAbstract: false } && t.BaseType is { IsGenericType: true }
                                     && t.BaseType.GetGenericTypeDefinition() == typeof(FluentValidation.AbstractValidator<>)))
            {
                var requestType = validatorType.BaseType!.GetGenericArguments()[0];
                builder.Services.AddScoped(typeof(FluentValidation.IValidator<>).MakeGenericType(requestType), validatorType);
            }
            builder.Services.AddScoped<ICurrentUser, DataEntry.Presentation.Common.HttpCurrentUser>();
            // Uma instância por requisição para as duas interfaces: o perfil é conferido no cadastro uma vez só
            builder.Services.AddScoped<DataEntry.Presentation.Common.HttpPerfilUsuario>();
            builder.Services.AddScoped<DataEntry.HUB.Application.IPerfilUsuario>(sp => sp.GetRequiredService<DataEntry.Presentation.Common.HttpPerfilUsuario>());
            builder.Services.AddScoped<IHUBVisaoTotal>(sp => sp.GetRequiredService<DataEntry.Presentation.Common.HttpPerfilUsuario>());
            builder.Services.AddScoped<DataEntry.HUB.Application.IDiretorioPessoas, DataEntry.Presentation.Common.DiretorioPessoas>();
            builder.Services.AddScoped<DataEntry.HUB.Application.IClienteCadastro, DataEntry.Presentation.Common.ClienteCadastro>();
            builder.Services.AddScoped<DataEntry.HUB.Features.Opportunity.GravacaoOportunidade>();
            builder.Services.AddSingleton(TimeProvider.System);
            builder.Services.Configure<Microsoft.AspNetCore.Mvc.MvcOptions>(options =>
                options.Filters.Add<DataEntry.Presentation.Common.DomainExceptionFilter>());

            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

            builder.WebHost.ConfigureKestrel(serverOptions =>
            {
                serverOptions.Limits.MaxConcurrentConnections = 100;
                serverOptions.Limits.MaxConcurrentUpgradedConnections = 100;

                serverOptions.ConfigureHttpsDefaults(httpsOptions =>
                {
                    httpsOptions.SslProtocols =
                        System.Security.Authentication.SslProtocols.Tls12 |
                        System.Security.Authentication.SslProtocols.Tls13;
                });

            });

            ThreadPool.SetMinThreads(100, 100);

            // Domain Layer Services
            builder.Services.AddScoped<IIntegrationControlDomainService, IntegrationControlDomainService>();
            builder.Services.AddScoped<ICNPJInfoDomainService, CNPJInfoDomainService>();
            builder.Services.AddScoped<IClientManagementDomainService, ClientManagementDomainService>();
            builder.Services.AddScoped<IUserDomainService, UserDomainService>();
            builder.Services.AddScoped<IUserPrivacyPolicyAcceptDomainService, UserPrivacyPolicyAcceptDomainService>();
            builder.Services.AddScoped<IPrivacyPolicyDomainService, PrivacyPolicyDomainService>();
            builder.Services.AddScoped<IUserDomainService, UserDomainService>();
            builder.Services.AddScoped<IPermissionDomainService, PermissionDomainService>();
            builder.Services.AddScoped<ISystemProfileDomainService, SystemProfileDomainService>();
            builder.Services.AddScoped<IUserSystemProfileDomainService, UserSystemProfileDomainService>();
            builder.Services.AddScoped<ISystemProfilePermissionDomainService, SystemProfilePermissionDomainService>();
            builder.Services.AddScoped<IUserAlertNotificationDomainService, UserAlertNotificationDomainService>();

            // Notification Services - Email System
            builder.Services.AddScoped<IEmailMessageDomainService, EmailMessageDomainService>();
            builder.Services.AddScoped<IEmailTemplateDomainService, EmailTemplateDomainService>();

            // Client Services
            builder.Services.AddScoped<IClientDomainService, ClientDomainService>();
            builder.Services.AddScoped<IClientService, ClientService>();
            builder.Services.AddScoped<IAddressService, AddressService>();

            // Client Domain Services - Novos
            builder.Services.AddScoped<IBCKDomainService, BCKDomainService>();
            builder.Services.AddScoped<IContactDomainService, ContactDomainService>();
            builder.Services.AddScoped<IOptionsDomainService, OptionsDomainService>();
            builder.Services.AddScoped<IResponsiblePersonnelDomainService, ResponsiblePersonnelDomainService>();
            builder.Services.AddScoped<IClientStatusDomainService, ClientStatusDomainService>();
            builder.Services.AddScoped<ITaxonomyCNAEDomainService, TaxonomyCNAEDomainService>();
            builder.Services.AddScoped<IEconomicGroupDomainService, EconomicGroupDomainService>();
            builder.Services.AddScoped<IBusinessGroupSAPDomainService, BusinessGroupSAPDomainService>();
            builder.Services.AddScoped<ICountrySAPDomainService, CountrySAPDomainService>();
            builder.Services.AddScoped<ICountryStatesSAPDomainService, CountryStatesSAPDomainService>();
            builder.Services.AddScoped<IBCKApprovalHistoryDomainService, BCKApprovalHistoryDomainService>();
            builder.Services.AddScoped<IFaixasCEPDomainService, FaixasCEPDomainService>();
            builder.Services.AddScoped<ILogFaixaCEPDomainService, LogFaixaCEPDomainService>();

            // Identity Layer Services
            builder.Services.AddScoped<IIntegrationControlService, IntegrationControlService>();
            builder.Services.AddScoped<ICNPJInfoService, CNPJInfoService>();
            builder.Services.AddScoped<IClientManagementService, ClientManagementService>();
            builder.Services.AddScoped<IUserPrivacyPolicyAcceptService, UserPrivacyPolicyAcceptService>();
            builder.Services.AddScoped<IPrivacyPolicyService, PrivacyPolicyService>();
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<IPermissionService, PermissionService>();
            builder.Services.AddScoped<ISystemProfileService, SystemProfileService>();
            builder.Services.AddScoped<IUserSystemProfileService, UserSystemProfileService>();
            builder.Services.AddScoped<ISystemProfilePermissionService, SystemProfilePermissionService>();
            builder.Services.AddScoped<IUserAlertNotificationService, UserAlertNotificationService>();
            builder.Services.AddScoped<IDocumentsTypeService, DocumentsTypeService>();
            builder.Services.AddScoped<IContactsTypeService, ContactsTypeService>();

            // Identity Domain Services
            builder.Services.AddScoped<IDocumentsTypeDomainService, DocumentsTypeDomainService>();
            builder.Services.AddScoped<IContactsTypeDomainService, ContactsTypeDomainService>();

            // Identity Repositories
            builder.Services.AddScoped<ICNPJInfoRepository, CNPJInfoRepository>();
            builder.Services.AddScoped<IClientManagementRepository, ClientManagementRepository>();
            builder.Services.AddScoped<IPrivacyPolicyRepository, PrivacyPolicyRepository>();
            builder.Services.AddScoped<IUserPrivacyPolicyAcceptRepository, UserPrivacyPolicyAcceptRepository>();
            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<IPermissionRepository, PermissionRepository>();
            builder.Services.AddScoped<ISystemProfileRepository, SystemProfileRepository>();
            builder.Services.AddScoped<IUserSystemProfileRepository, UserSystemProfileRepository>();
            builder.Services.AddScoped<ISystemProfilePermissionRepository, SystemProfilePermissionRepository>();
            builder.Services.AddScoped<IDocumentsTypeRepository, DocumentsTypeRepository>();
            builder.Services.AddScoped<IContactsTypeRepository, ContactsTypeRepository>();
            builder.Services.AddScoped<IClientAddressRepository, ClientAddressRepository>();

            // HUB Opportunity Repositories
            builder.Services.AddScoped<IHUBOpportunityRepository, HUBOpportunityRepository>();
            builder.Services.AddScoped<IHUBListasRepository, HUBListasRepository>();
            builder.Services.AddScoped<IHUBAnexoRepository, HUBAnexoRepository>();
            builder.Services.AddScoped<IHUBComentarioRepository, HUBComentarioRepository>();
            builder.Services.AddScoped<IHUBGupHistoryRepository, HUBGupHistoryRepository>();

            // Client Domain Services
            builder.Services.AddScoped<IClientAddressDomainService, ClientAddressDomainService>();
            builder.Services.AddScoped<IBCKDomainService, BCKDomainService>();

            // Client Application Services
            builder.Services.AddScoped<IAddressService, AddressService>();
            builder.Services.AddScoped<IBCKPersonService, BCKPersonService>();
            builder.Services.AddScoped<IResponsiblePersonnelService, ResponsiblePersonnelService>();
            builder.Services.AddScoped<ITaxonomyCNAEService, TaxonomyCNAEService>();
            builder.Services.AddScoped<IEconomicGroupService, EconomicGroupService>();
            builder.Services.AddScoped<IBusinessGroupSAPService, BusinessGroupSAPService>();
            builder.Services.AddScoped<ICountrySAPService, CountrySAPService>();
            builder.Services.AddScoped<ICountryStatesSAPService, CountryStatesSAPService>();
            builder.Services.AddScoped<IBCKApprovalHistoryService, BCKApprovalHistoryService>();
            builder.Services.AddScoped<IFaixasCEPService, FaixasCEPService>();
            builder.Services.AddScoped<ILogFaixaCEPService, LogFaixaCEPService>();

            // Opportunity Domain Service
            //builder.Services.AddScoped<IOpportunityClientDataDomainService, OpportunityClientDataDomainService>();
            //builder.Services.AddScoped<IOpportunityDetailsDomainService, OpportunityDetailsDomainService>();
            builder.Services.AddScoped<IOpportunityDomainService, OpportunityDomainService>();
            builder.Services.AddScoped<IOpportunityDashboardDomainService, OpportunityDashboardDomainService>();
            builder.Services.AddScoped<IOpportunitySecurityAccessDomainService, OpportunitySecurityAccessDomainService>();
            //builder.Services.AddScoped<IOpportunityHoursForecastDomainService, OpportunityHoursForecastDomainService>();
            //builder.Services.AddScoped<IOpportunityManagementDataDomainService, OpportunityManagementDataDomainService>();
            //builder.Services.AddScoped<IOpportunityScopeDomainService, OpportunityScopeDomainService>();

            // Opportunity Service
            //builder.Services.AddScoped<IOpportunityClientDataService, OpportunityClientDataService>();
            //builder.Services.AddScoped<IOpportunityDetailsService, OpportunityDetailsService>();
            builder.Services.AddScoped<IOpportunityService, OpportunityService>();
            builder.Services.AddScoped<IOpportunityDashboardService, OpportunityDashboardService>();
            builder.Services.AddScoped<IOpportunitySecurityAccessService, OpportunitySecurityAccessService>();
            //builder.Services.AddScoped<IOpportunityHoursForecastService, OpportunityHoursForecastService>();
            //builder.Services.AddScoped<IOpportunityManagementDataService, OpportunityManagementDataService>();
            //builder.Services.AddScoped<IOpportunityScopeService, OpportunityScopeService>();

            // Interface comum para outros bounded contexts usarem
            builder.Services.AddScoped<INotificationService, NotificationService>();

            // Infrastructure Layer - Repositories
            builder.Services.AddScoped(typeof(IRepository<>), typeof(GenericRepository<>));

            // Identity Repositories
            builder.Services.AddScoped<IClientManagementRepository, ClientManagementRepository>();
            builder.Services.AddScoped<IPrivacyPolicyRepository, PrivacyPolicyRepository>();
            builder.Services.AddScoped<IUserPrivacyPolicyAcceptRepository, UserPrivacyPolicyAcceptRepository>();
            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<IPermissionRepository, PermissionRepository>();
            builder.Services.AddScoped<ISystemProfileRepository, SystemProfileRepository>();
            builder.Services.AddScoped<IUserSystemProfileRepository, UserSystemProfileRepository>();
            builder.Services.AddScoped<ISystemProfilePermissionRepository, SystemProfilePermissionRepository>();
            builder.Services.AddScoped<IUserAlertNotificationRepository, UserAlertNotificationRepository>();

            // Opportunity Repositories
            //builder.Services.AddScoped<IOpportunityClientDataRepository, OpportunityClientDataRepository>();
            //builder.Services.AddScoped<IOpportunityDetailsRepository, OpportunityDetailsRepository>();
            builder.Services.AddScoped<IOpportunityRepository, OpportunityRepository>();
            builder.Services.AddScoped<IOpportunityDashboardRepository, OpportunityDashboardRepository>();
            builder.Services.AddScoped<IOpportunitySecurityAccessRepository, OpportunitySecurityAccessRepository>();

            //builder.Services.AddScoped<IOpportunityHoursForecastRepository, OpportunityHoursForecastRepository>();
            //builder.Services.AddScoped<IOpportunityManagementDataRepository, OpportunityManagementDataRepository>();
            //builder.Services.AddScoped<IOpportunityScopeRepository, OpportunityScopeRepository>();

            // Client Repositories
            builder.Services.AddScoped<IClientRepository, ClientRepository>();
            builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
            builder.Services.AddScoped<IClientProgramRepository, ClientProgramRepository>();
            builder.Services.AddScoped<IPrivateClientCategoryRepository, PrivateClientCategoryRepository>();
            builder.Services.AddScoped<ILocalizationRepository, LocalizationRepository>();
            builder.Services.AddScoped<IOrganizationTypeRepository, OrganizationTypeRepository>();
            builder.Services.AddScoped<IBCKPersonnelTypesRepository, BCKPersonnelTypesRepository>();
            builder.Services.AddScoped<IPersonRepository, PersonRepository>();
            builder.Services.AddScoped<IBCKPersonRepository, BCKPersonRepository>();
            builder.Services.AddScoped<IPersonContactRepository, PersonContactRepository>();
            builder.Services.AddScoped<IClientStatusRepository, ClientStatusRepository>();

            // Client Repositories - Novos
            builder.Services.AddScoped<IBCKRepository, BCKRepository>();
            builder.Services.AddScoped<IBCKTypesRepository, BCKTypesRepository>();
            builder.Services.AddScoped<IClientContactsRepository, ClientContactsRepository>();
            builder.Services.AddScoped<IClientResponsiblePersonnelRepository, ClientResponsiblePersonnelRepository>();
            builder.Services.AddScoped<IClientResponsiblePersonnelContactsRepository, ClientResponsiblePersonnelContactsRepository>();
            // builder.Services.AddScoped<IRoleRepository, RoleRepository>();
            builder.Services.AddScoped<ITaxonomyCNAERepository, TaxonomyCNAERepository>();
            builder.Services.AddScoped<IEconomicGroupRepository, EconomicGroupRepository>();
            builder.Services.AddScoped<IBusinessGroupSAPRepository, BusinessGroupSAPRepository>();
            builder.Services.AddScoped<ICountrySAPRepository, CountrySAPRepository>();
            builder.Services.AddScoped<ICountryStatesSAPRepository, CountryStatesSAPRepository>();
            builder.Services.AddScoped<IBCKApprovalHistoryRepository, BCKApprovalHistoryRepository>();
            builder.Services.AddScoped<IBCKBusinessTypesRepository, BCKBusinessTypesRepository>();
            builder.Services.AddScoped<IBCKMigradosRepository, BCKMigradosRepository>();
            builder.Services.AddScoped<IFaixasCEPRepository, FaixasCEPRepository>();
            builder.Services.AddScoped<ILogFaixaCEPRepository, LogFaixaCEPRepository>();

            // Integration Repositories - Workflow de Aprovação
            builder.Services.AddScoped<IIntegrationControlRepository, IntegrationControlRepository>();
            builder.Services.AddScoped<IIntegrationEntityTypeRepository, IntegrationEntityTypeRepository>();
            builder.Services.AddScoped<IIntegrationEventRepository, IntegrationEventRepository>();
            builder.Services.AddScoped<IIntegrationStatusRepository, IntegrationStatusRepository>();

            // Notification Repositories
            builder.Services.AddScoped<IEmailMessageRepository, EmailMessageRepository>();
            builder.Services.AddScoped<IEmailTemplateRepository, EmailTemplateRepository>();

            // Audit Services - Sistema de Auditoria
            builder.Services.AddScoped<IAuditDomainService, AuditDomainService>();
            builder.Services.AddScoped<IAuditEntryRepository, AuditEntryRepository>();
            builder.Services.AddScoped<IAuditReportDomainService, AuditReportDomainService>();
            builder.Services.AddScoped<IAuditReportService, AuditReportService>();

            // Integration Services - Sistema de Integração
            builder.Services.AddScoped<IIntegrationDomainService, IntegrationDomainService>();

            // Infrastructure Services - Orquestração (Clean Architecture + DDD)
            builder.Services.AddScoped<ClientWorkflowService>();

            // Unit of Work
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

            // Database Configuration
            builder.Services.AddDbContext<DataEntryDbContext>((serviceProvider, options) =>
            {
                string connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
                connectionString = new CryptUtil().Decrypt(connectionString);

                options.UseSqlServer(connectionString);

                // Adiciona o interceptor de auditoria (sem dependência circular)
                options.AddInterceptors(new AuditSaveChangesInterceptor());
            });

            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                   .AddMicrosoftIdentityWebApi(builder.Configuration.GetSection("AzureAd"));

            builder.Services.Configure<CookieAuthenticationOptions>(CookieAuthenticationDefaults.AuthenticationScheme, options =>
            {
                options.Cookie.SameSite = SameSiteMode.None;
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            });

            //// Autorização
            //builder.Services.AddAuthorization(options =>
            //{
            //    options.FallbackPolicy = options.DefaultPolicy;
            //});

            //builder.Services.AddSession(options =>
            //{
            //    options.IdleTimeout = TimeSpan.FromMinutes(30);
            //    options.Cookie.HttpOnly = true;
            //    options.Cookie.IsEssential = true;
            //});

            //// Configuração do OpenIdConnect
            //builder.Services.Configure<OpenIdConnectOptions>(OpenIdConnectDefaults.AuthenticationScheme, options =>
            //{
            //    options.Events = new OpenIdConnectEvents
            //    {
            //        OnTokenValidated = async context =>
            //        {
            //            var email = context.Principal.FindFirst(ClaimTypes.Email)?.Value
            //                     ?? context.Principal.FindFirst("preferred_username")?.Value;

            //            var userService = context.HttpContext.RequestServices.GetRequiredService<IUserService>();
            //            var user = userService.GetByEmail(email);

            //            if (user == null)
            //            {
            //                context.Fail("Usuário não encontrado.");
            //                return;
            //            }

            //            var userSystemProfileService = context.HttpContext.RequestServices.GetRequiredService<IUserSystemProfileService>();

            //            var identity = (ClaimsIdentity)context.Principal.Identity;

            //            //var frontPermissionsSerialized = JsonConvert.SerializeObject(userSystemProfileList);

            //            var userPrivacyPolicyAcceptService = context.HttpContext.RequestServices.GetRequiredService<IUserPrivacyPolicyAcceptService>();
            //            var hasAcceptedLastPrivacyPolicy = userPrivacyPolicyAcceptService.HasAcceptedLastPrivacyPolicy(user.UserID);

            //            var claims = new List<Claim>
            //             {
            //                new Claim("UserID", user.UserID.ToString()),
            //                new Claim("Email", email.ToString()),
            //                new Claim("HasAcceptedLastPrivacyPolicy",false.ToString()),
            //                new Claim("Function", user.Function)
            //             };

            //            identity.AddClaims(claims);

            //            //identity.AddClaim(new Claim("Profile", user.SystemProfile.Name));

            //        }

            //    };
            //});

            // CORS for React Frontend
            //var frontendUrl = builder.Configuration["AppSettings:FrontendUrl"] ?? "http://localhost:3000";
            //var backendUrl = builder.Configuration["AppSettings:BackendUrl"] ?? "https://localhost:7001";

            //builder.Services.AddCors(options =>
            //{
            //    options.AddPolicy("AllowReactApp", policy =>
            //    {
            //        if (builder.Environment.IsDevelopment())
            //        {
            //            // Desenvolvimento: permite localhost e domínios de desenvolvimento
            //            policy.WithOrigins(
            //                    "http://localhost:3000",
            //                    "https://localhost:3001",
            //                    "https://portaldeclientes.deloitte.com.br:60424",
            //                    "https://portaldeclientes.deloitte.com.br:5001",
            //                    "http://portaldeclientes.deloitte.com.br:60424",
            //                    "http://portaldeclientes.deloitte.com.br:5001",
            //                    "https://portaldeclientes.deloitte.com.br:25707",
            //                    "http://portaldeclientes.deloitte.com.br:25707",
            //                    "https://portaldeclientes.deloitte.com.br:5287",
            //                    "http://portaldeclientes.deloitte.com.br:5287",
            //                    frontendUrl
            //                  )
            //                  .AllowAnyMethod()
            //                  .AllowAnyHeader()
            //                  .AllowCredentials();
            //        }
            //        else
            //        {
            //            // Produção: usa URLs das variáveis de ambiente
            //            policy.WithOrigins(frontendUrl, backendUrl, "https://portaldeclientes.deloitte.com.br:60424", "https://dataentry.hml.deloitte.com.br:60424")
            //                  .AllowAnyMethod()
            //                  .AllowAnyHeader()
            //                  .AllowCredentials();
            //        }
            //    });
            //});

            // Logger Registration
            builder.Services.AddLogging();
            builder.Services.AddTransient(typeof(IDataEntryLogger<>), typeof(DataEntryLogger<>));

            builder.Logging.ClearProviders();
            builder.Logging.AddLog4Net("log4net.config");

            builder.Logging.AddFilter("Microsoft", LogLevel.Warning);
            builder.Logging.AddFilter("System", LogLevel.Warning);
            builder.Logging.AddFilter("Microsoft.AspNetCore", LogLevel.Warning);
            builder.Logging.AddFilter("System.Net.Http.HttpClient", LogLevel.Warning);

            builder.Logging.AddFilter("Microsoft.IdentityModel", LogLevel.Warning);
            builder.Logging.AddFilter("IdentityModel", LogLevel.Warning);
            builder.Logging.AddFilter("MSAL", LogLevel.Warning);
            builder.Logging.AddFilter("Microsoft.Identity", LogLevel.Error);
            builder.Logging.AddFilter("Microsoft.Identity.Web", LogLevel.Warning);
            builder.Logging.AddFilter("Microsoft.Identity.Web.TokenAcquisition", LogLevel.None);

            // Somente sua aplicação com nível Information
            builder.Logging.AddFilter("DataEntry", LogLevel.Information);

            // User Context Service
            builder.Services.AddHttpContextAccessor();
            builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

            // Background Services
            // Removed ClientDataSyncBackgroundService

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(c =>
            {
                // Nome completo do tipo: DTOs com o mesmo nome em projetos diferentes derrubavam o swagger.json
                c.CustomSchemaIds(t => t.FullName?.Replace('+', '.') ?? t.Name);
#if DEBUG
                c.OperationFilter<DataEntry.Presentation.API.Extensions.DebugUserHeaderFilter>();
#endif
            });

            //// Adiciona cache em memória para sessão
            //builder.Services.AddDistributedMemoryCache();
            //builder.Services.AddSession(options =>
            //{
            //    options.IdleTimeout = TimeSpan.FromMinutes(30);
            //    options.Cookie.HttpOnly = true;
            //    options.Cookie.IsEssential = true;
            //});

            builder.Services.AddAuthorization();
            builder.Services.AddControllers();

            builder.Services.Configure<OpenIdConnectOptions>(options =>
            {
                options.NonceCookie.SameSite = SameSiteMode.None;
                options.CorrelationCookie.SameSite = SameSiteMode.None;

                options.NonceCookie.SecurePolicy = CookieSecurePolicy.Always;
                options.CorrelationCookie.SecurePolicy = CookieSecurePolicy.Always;
            });

            // Configurações de Cookies - OSS
            builder.Services.Configure<CookiePolicyOptions>(options =>
            {
                options.MinimumSameSitePolicy = SameSiteMode.Lax;
                options.HttpOnly = HttpOnlyPolicy.Always;
                options.Secure = CookieSecurePolicy.Always;
            });

            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.Cookie.SameSite = SameSiteMode.Strict;
            });

            builder.Services.AddAntiforgery(options =>
            {
                options.Cookie.SameSite = SameSiteMode.Strict;
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            });

            // Insecure Transport: HSTS not Set
            builder.Services.AddHsts(options =>
            {
                options.MaxAge = TimeSpan.FromDays(365);
                options.IncludeSubDomains = true;
                options.Preload = true;
            });

            // Configurações de Features
            builder.Services.Configure<FeatureOptions>(
                builder.Configuration.GetSection("Features"));

            var app = builder.Build();

            //app.UseSession();

            // Static files configuration for SPA
            //app.UseDefaultFiles();
            //app.UseStaticFiles();

            // Configure the HTTP request pipeline.
            //if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            // Insecure Transport: HSTS not Set
            // Poor Error Handling: Unhandled Exception
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler(appError =>
                {
                    appError.Run(async context =>
                    {
                        var exceptionHandler = context.Features.Get<IExceptionHandlerFeature>();
                        var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();

                        if (exceptionHandler != null)
                        {
                            logger.LogError(exceptionHandler.Error, "Unhandled exception");
                        }

                        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                        context.Response.ContentType = "application/json";

                        await context.Response.WriteAsJsonAsync(new
                        {
                            message = "An unexpected error occurred.",
                            traceId = context.TraceIdentifier

                        });
                    });
                });

                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.UseCookiePolicy();

            // Use CORS
            app.UseCors("AllowReactApp");

            app.UseRouting();

            // Autenticação e Autorização
            app.UseAuthentication();
            app.UseAuthorization();

            // Map API controllers first
            app.MapControllers();

            // SPA Fallback - handles React Router routes
            app.MapFallbackToFile("/index.html").AllowAnonymous();

            // OSS : Insecure Deployment: HTTP Request Smuggling 
            app.Use(async (context, next) =>
            {
                var headers = context.Request.Headers;

                // Bloqueia conflito clássico do smuggling
                if (headers.ContainsKey("Transfer-Encoding") &&
                    headers.ContainsKey("Content-Length"))
                {
                    context.Response.StatusCode = StatusCodes.Status400BadRequest;
                    return;
                }

                // Permite apenas chunked válido
                if (headers.TryGetValue("Transfer-Encoding", out var te))
                {
                    if (!te.ToString().Equals("chunked", StringComparison.OrdinalIgnoreCase))
                    {
                        context.Response.StatusCode = StatusCodes.Status400BadRequest;
                        return;
                    }
                }

                await next();
            });

            app.MapGet("/", () => Results.Redirect("/swagger"));
            app.Run();
        }
    }
}
