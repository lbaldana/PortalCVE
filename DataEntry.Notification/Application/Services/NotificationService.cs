using DataEntry.Notification.Domain.Entities;
using DataEntry.Notification.Domain.Enums;
using DataEntry.Notification.Domain.Extensions;
using DataEntry.Notification.Domain.Interfaces.Services;
using DataEntry.Shared.Common.Interfaces;
using DataEntry.Shared.Common.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using System.IO;
using System.Net.Mail;
using System.Text.Json;
using System.Xml.Linq;

namespace DataEntry.Notification.Application.Services
{
    /// <summary>
    /// Implementação do serviço de notificação
    /// Bridge entre a interface comum e os serviços específicos do Notification
    /// </summary>
    public class NotificationService : INotificationService
    {
        private readonly IEmailMessageDomainService _emailMessageService;
        private readonly IEmailTemplateDomainService _emailTemplateService;
        private readonly MailManager _mailManager;
        private readonly IConfiguration _configuration;
        private string _basePath;



        public NotificationService(

            IEmailMessageDomainService emailMessageService,
            IEmailTemplateDomainService emailTemplateService, MailManager mailManager, IConfiguration configuration)
        {
            _emailMessageService = emailMessageService;
            _emailTemplateService = emailTemplateService;
            _mailManager = mailManager;
            _configuration = configuration;
            _basePath = configuration["EmailTemplates:BasePath"];
        }





        public async Task SendEmailAsync(string toEmail, string subject, string body, string? toName = null)
        {
            var email = CreateBaseEmail(toEmail, subject, body, toName, EmailType.SystemNotification, EmailPriority.Normal);
            await _emailMessageService.AddAsync(email);
        }

        public async Task SendEmailFromTemplateAsync(string templateCode, string toEmail, object variables, string? toName = null)
        {
            // Validar se é template do sistema (type safety)
            var enumCode = EmailTemplateCodeExtensions.FromStringCode(templateCode);
            var isSystemTemplate = enumCode.HasValue;

            var template = new EmailTemplate()
            {
                EmailType = EmailType.Transactional,
                TemplateId = 1
            };
            //await _emailTemplateService.GetByCodeAsync(templateCode);
            //if (template == null)
            //{
            //    var templateType = isSystemTemplate ? "do sistema" : "customizado";
            //    throw new InvalidOperationException($"Template {templateType} '{templateCode}' não encontrado ou inativo");
            //}

            var email = new EmailMessage
            {
                ToEmail = toEmail,
                ToName = toName,
                TemplateId = template.TemplateId,
                TemplateVariables = JsonSerializer.Serialize(variables),
                EmailType = template.EmailType,
                Priority = template.DefaultPriority,
                Status = EmailStatus.Pending,
                FromEmail = template.FromEmail ?? "portaldataentry@deloitte.com",
                FromName = template.FromName ?? "DataEntry System",
                SmtpServer = "appmail.atrame.deloitte.com",
                MaxRetries = GetMaxRetriesForType(template.EmailType),
                CreatedDate = DateTime.UtcNow,
                ModifiedDate = DateTime.UtcNow
            };



            await _emailMessageService.AddAsync(email);
        }

        public async Task SendTransactionalEmailAsync(string toEmail, string subject, string body, string? toName = null)
        {
            var email = CreateBaseEmail(toEmail, subject, body, toName, EmailType.Transactional, EmailPriority.High);
            await _emailMessageService.AddAsync(email);
        }

        public async Task SendSecurityAlertAsync(string toEmail, string subject, string body, string? toName = null)
        {
            var email = CreateBaseEmail(toEmail, subject, body, toName, EmailType.SecurityAlert, EmailPriority.Critical);
            await _emailMessageService.AddAsync(email);
        }

        public async Task ScheduleEmailAsync(string toEmail, string subject, string body, DateTime scheduledDate, string? toName = null)
        {
            var email = CreateBaseEmail(toEmail, subject, body, toName, EmailType.SystemNotification, EmailPriority.Normal);
            email.ScheduledDate = scheduledDate;
            await _emailMessageService.AddAsync(email);
        }

        public async Task SendBulkEmailAsync(IEnumerable<string> toEmails, string subject, string body)
        {
            var emails = toEmails.Select(email =>
                CreateBaseEmail(email, subject, body, null, EmailType.Marketing, EmailPriority.Low));

            foreach (var email in emails)
            {
                await _emailMessageService.AddAsync(email);
            }
        }

        private EmailMessage CreateBaseEmail(string toEmail, string subject, string body, string? toName, EmailType emailType, EmailPriority priority)
        {
            return new EmailMessage
            {
                ToEmail = toEmail,
                ToName = toName,
                Subject = subject,
                HtmlBody = body,
                EmailType = emailType,
                Priority = priority,
                Status = EmailStatus.Pending,
                FromEmail = "portaldataentry@deloitte.com",
                FromName = "DataEntry System",
                SmtpServer = "appmail.atrame.deloitte.com",
                MaxRetries = GetMaxRetriesForType(emailType),
                CreatedDate = DateTime.UtcNow,
                ModifiedDate = DateTime.UtcNow
            };
        }

        private int GetMaxRetriesForType(EmailType emailType)
        {
            return emailType switch
            {
                EmailType.SecurityAlert => 5,
                EmailType.Transactional => 3,
                EmailType.SystemNotification => 3,
                EmailType.Marketing => 1,
                _ => 2
            };
        }


        public MailAddressCollection GetAppSettingsContactList(string key)
        {
            var collection = new MailAddressCollection();

            var contatosSection = _configuration.GetSection($"{key}:ContactList");

            foreach (var contato in contatosSection.GetChildren())
            {
                string email = null;
                string nome = null;

                foreach (var campo in contato.GetChildren())
                {
                    if (campo.Key.Equals("Email", StringComparison.OrdinalIgnoreCase))
                        email = campo.Value;
                    else if (campo.Key.Equals("Nome", StringComparison.OrdinalIgnoreCase))
                        nome = campo.Value;
                }

                if (!string.IsNullOrWhiteSpace(email))
                {
                    collection.Add(new MailAddress(email, nome ?? string.Empty));
                }
            }

            return collection;
        }

        public async Task SendChangeClientStatusAsync(int templateCode, MailAddressCollection collection, object variables, string currentEmail)
        {
            Dictionary<int, string> subjectList = new Dictionary<int, string>();
            subjectList.Add(2, "Cadastro do Cliente - aguardando aprovação da Central de Cadastro.");
            subjectList.Add(4, "Cadastro do Cliente Validado com Sucesso.");
            //subjectList.Add(6, "Análise de risco em andamento.");
            subjectList.Add(7, "Cadastro do Cliente - Realizar o desbloqueio da conta.");

            string regNumber = "";
            string taxId = "";
            string entityName = "";
            string documentType = "";

            if (variables is Dictionary<string, string> dict)
            {
                dict.TryGetValue("regNumber", out regNumber);
                dict.TryGetValue("taxId", out taxId);
                dict.TryGetValue("entityName", out entityName);
                dict.TryGetValue("documentType", out documentType);

                // Agora você pode usar regNumber, taxId e entityName
                // Eles serão null se a chave não existir
            }



            

            MailAddressCollection mailAddresses = new MailAddressCollection();

            if (variables is Dictionary<string, string> dict1)
            {
                foreach (var kvp in dict1)
                {
                    string email = kvp.Key?.Trim();
                    string name = kvp.Value?.Trim();

                    if (!string.IsNullOrWhiteSpace(email))
                    {
                        try
                        {
                            // Se nome for vazio ou nulo, o MailAddress vai usar só o e-mail
                            mailAddresses.Add(new MailAddress(email, name));
                        }
                        catch (FormatException ex)
                        {
                            // Você pode logar ou ignorar emails inválidos
                            //Console.WriteLine($"Email inválido: {email} - {ex.Message}");
                        }
                    }
                }
            }




            string templateDescription = Enum.GetName(typeof(EmailTemplateCode), templateCode + 1000);
            string subject = subjectList[templateCode];

            collection = collection ?? new MailAddressCollection();
            if (templateCode == 2) //central e a pessoa
            {
                
                    
                    collection.Add(new MailAddress(currentEmail, currentEmail));


                    _mailManager.SendMail(
                          from: "portaldeclientes@deloitte.com",
                          toList: collection,
                          subject: "Portal De Clientes - " + subject,
                          body: _mailManager.LoadTemplate(EmailTemplateCodeExtensions.GetTemplatePath(templateDescription, _basePath)).Replace("[#TITULO]", subject).Replace("[#CONTEUDO]",
                          @$"Olá,<br/><br/>
                            Sua solicitação foi enviada com sucesso e está em processo de validação pela Central de Cadastro.
                            <br/><br/>
                            <ul>
                            <li>{documentType}:{taxId}</li>
                            <li>Nome do cliente: {entityName}</li>
                            </ul>
                            <p style='margin-top:0;Margin-top:0;line-height:20px;'></p>
							<p style='margin-top:0;Margin-top:0;line-height:20px;'>
                            Você poderá acompanhar o status diretamente no Portal, através do link abaixo:<br/><br/>
	                        <a href='https://portaldeclientes.deloitte.com.br/' target=""_blank"">https://portaldeclientes.deloitte.com.br/</a>
                            <br/>

							<br>Atenciosamente
							<br/>
                            <b>Equipe do Portal</b>
						
							<br>
							Deloitte Touche Tohmatsu.
                            "),
                          priority: MailPriority.Normal,
                          isBodyHtml: true
                          );
            }
            else if (templateCode == 4) // pessoa responsavel e a pessoal que validou
            {
                //Pessoas responsaveis
                foreach (var address in mailAddresses)
                {
                    collection.Add(address);
                }

                //Email atual
                collection.Add(new MailAddress(currentEmail, currentEmail));

                _mailManager.SendMail(
                          from: "portaldeclientes@deloitte.com",
                          toList: collection,
                          subject: "Portal De Clientes - " + subject,
                          body: _mailManager.LoadTemplate(EmailTemplateCodeExtensions.GetTemplatePath(templateDescription, _basePath)).Replace("[#TITULO]", subject).Replace("[#CONTEUDO]",
                          @$"Olá,<br/><br/>
                            Sua conta foi validada com sucesso pela Central de Cadastro.
                            <ul>
                            <li>{documentType}:{taxId}</li>
                            <li>Nome do cliente:{entityName}</li>
                            </ul>
                            <p style='margin-top:0;Margin-top:0;line-height:20px;'></p>
							<p style='margin-top:0;Margin-top:0;line-height:20px;'>
							 Você poderá acompanhar o status diretamente no Portal, através do link abaixo:<br/><br/>
	                        <a href='https://portaldeclientes.deloitte.com.br/' target=""_blank"">https://portaldeclientes.deloitte.com.br/</a>
                            <br/>

							<br>Atenciosamente
							<br/>
                            <b>Equipe do Portal</b>
							<br>
							Deloitte Touche Tohmatsu.
                            "),
                          priority: MailPriority.Normal,
                          isBodyHtml: true
                      );
            }
            else if (templateCode == 7) // time de faturamento e a pessoa que validou
            {

                
                _mailManager.SendMail(
                          from: "portaldeclientes@deloitte.com",
                          toList: collection,
                          subject: "Portal De Clientes - " + subject,
                          body: _mailManager.LoadTemplate(EmailTemplateCodeExtensions.GetTemplatePath(templateDescription, _basePath)).Replace("[#TITULO]", subject).Replace("[#CONTEUDO]", 
                          @$"Olá,<br/><br/>
                            Sua solicitação foi validada com sucesso pelo time da central de cadastro. Para realizar o desbloqueio da conta segue as informações abaixo:
                            <ul>
                            <li>RegNumber: {regNumber}</li>
                            <li>{documentType}: {taxId}</li>
                            <li>Nome do cliente: {entityName}</li>
                            </ul>
                            <p style='margin-top:0;Margin-top:0;line-height:20px;'></p>
                            <p style='margin-top:0;Margin-top:0;line-height:20px;'>
                            <br>Atenciosamente
                            <br/>
                            <b>Equipe do Portal</b>
                            <a href='https://portaldeclientes.deloitte.com.br/' target=""_blank"">https://portaldeclientes.deloitte.com.br/</a>
                            <br>
                            Deloitte Touche Tohmatsu.
                            "),
                                                      priority: MailPriority.Normal,
                          isBodyHtml: true
                      );

                //collection = new MailAddressCollection();
                //collection.Add(new MailAddress(currentEmail, currentEmail));
                //_mailManager.SendMail(
                //          from: "portaldataentry@deloitte.com",
                //          toList: collection,
                //          subject: "Portal DataEntry - " + subject,
                //          body: _mailManager.LoadTemplate(EmailTemplateCodeExtensions.GetTemplatePath(templateDescription, _basePath)).Replace("[#TITULO]", subject).Replace("[#CONTEUDO]", "Olá, \r\n\r\nVocê possui atualizações em sua área no Portal.\r\nAcesse agora para mais detalhes: [https://portaldeclientes.deloitte.com.br]\r\n\r\n— Equipe do Portal\r\n "),
                //          priority: MailPriority.Normal,
                //          isBodyHtml: true
                //      );
            }
        }

        public Task SendChangeClientStatusAsync(int templateCode, string appSettingsKey, object variables, string currentEmail)
        {
            MailAddressCollection? collection = null;
            if (string.IsNullOrEmpty(appSettingsKey) == false)
            {
                collection = GetAppSettingsContactList(appSettingsKey);
            }
            return SendChangeClientStatusAsync(templateCode, collection, variables, currentEmail);
        }

        public Task SendChangeClientStatusAsync(int templateCode, Dictionary<string, string> emails, object variables, string currentEmail)
        {
            var collection = new MailAddressCollection();
            emails.Select(x => new MailAddress(x.Key, x.Value)).ToList().ForEach(mail => collection.Add(mail));
            return SendChangeClientStatusAsync(templateCode, collection, variables, currentEmail);
        }
    }
}