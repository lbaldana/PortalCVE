using DataEntry.Application.DTOs;
using DataEntry.Client.Application.Interfaces;
using DataEntry.Client.Application.Services;
using DataEntry.Identity.Application.Interfaces;
using DataEntry.Identity.Application.Services;
using DataEntry.Identity.Domain.ValueObjects;
using DataEntry.Shared.Common.Interfaces;
using DataEntry.Shared.Common.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Net.Mail;

namespace DataEntry.Presentation.MVC.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class NotificationController : ControllerBase
    {
        private readonly INotificationService _service;
        private readonly IUserSystemProfileService _userSystemProfileService;
        private readonly MailManager _mailManager;
        private readonly IConfiguration _configuration;
        private readonly IClientService _clientService;

        public NotificationController(INotificationService service, IUserSystemProfileService userSystemProfileService, MailManager mailManager, IConfiguration configuration, IClientService clientService)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
            _userSystemProfileService = userSystemProfileService;
            _mailManager = mailManager;
            _configuration = configuration;
            _clientService = clientService;
        }

        string mailTemplate = @"
<!DOCTYPE html>
<html lang='en'>
	<head>
		<meta content='text/html; charset=utf-8' http-equiv='Content-Type'>
		<meta content='width=device-width, initial-scale=1' name='viewport'>
		<meta content='telephone=no' name='format-detection'>
		<meta content='IE=edge' http-equiv='X-UA-Compatible'>
		<title>
			Deloitte
		</title><!--[if mso]><style>body,table tr,table td,a,span,table.MsoNormalTable {font-family:verdana,arial,sans-serif!important !important;}</style><!==<![endif]-->

		<style type='text/css'>
		            @import url(http://fonts.googleapis.com/css?family=Open+Sans:400,700);
		            .ExternalClass{width:100%;}
		            .ExternalClass,
		            .ExternalClass p,
		            .ExternalClass span,
		            .ExternalClass font,
		            .ExternalClass td,
		            .ExternalClass div{line-height:100%;}
		            .ReadMsgBody{width:100%;background-color:#ebebeb;}
		            .yshortcuts a{border-bottom:none!important;}

		            body{margin:0;Margin:0;padding:0;-ms-text-size-adjust:100%;-webkit-text-size-adjust:100%;background-color:#f3f3f3;font-family:'Open Sans',verdana,arial,sans-serif!important;font-weight:400;font-size:14px;}
		            img{-ms-interpolation-mode:bicubic;outline:none;border-style:none;display:block;}
		            table{border-collapse:collapse;border-spacing:0;mso-table-lspace:0pt;mso-table-rspace:0pt;}
		            table td{border-collapse:collapse;}
		            a{color:#00a3e0;text-decoration:none;font-weight:700;outline:0;}
		            a:hover{color:#000;text-decoration:underline;}
		            p,h1,h2,h3{margin-top:0;Margin-top:0;}
		            p{line-height:20px;}
		            h2{font-size:24px;}
		            h3{font-size:18px;}
		                h2 a,
		                h3 a{color:#000;}
		            .preheader p{font-size:0px;color:#000000;margin-top:-20px;}
		            .preheader{font-size:0px;color:#000000;margin-top:-20px;}
		            .block--black h2 a,
		            .block--black h3 a{color:#fff;}
		            .content{background-color:#f3f3f3;height:100%;}
		            .header{background-color:#000000;}
		                .header__webversion{color:#000000;border-bottom:0 solid #f3f3f3;font-size:12px;line-height:14px;padding:10px 10px;text-align:center;}
		                .header__content{color:#ffffff;font-size:16px;line-height:22px;padding:30px 10px;text-align:left;}
		                .header__title{font-size:29px;line-height:34px;margin-bottom:4px;Margin-bottom:4px;font-weight:700;}
		                .header__subtitle{margin-bottom:0;Margin-bottom:0;font-size:29px;line-height: 34px;}
		                .header__date{margin-bottom:0;Margin-bottom:0;color:#D0D0CE;font-size:12px;line-height:12px;}
		                .header__webversion__text{margin-bottom:0;Margin-bottom:0;color:#D0D0CE;font-size:10px;line-height:12px;}
		                .header__webversion__text a{color:#D0D0CE;text-decoration:underline;}

		                .header__image{margin-bottom:0px;Margin-bottom:10px;height: auto;}
		                .header__footer{background-color:#f3f3f3;}
		                .header__footer .header__image{margin:0;Margin:0;}
		            .footer{}
		                .footer__content{font-size:12px;line-height:16px;color:#aaaaaa;}

		            .section__heading{}
		                .section__heading__content{padding-top:30px;padding-bottom:30px;line-height:1em;}
		                .section__heading__title{margin:0;}

		            .col-3 .block__title,
		            .col-2 .block__title,
		            .block__articles .block__title{margin-bottom:10px;Margin-bottom:10px;}
		            .col-3 p{margin-bottom:0;Margin-bottom:0;}

		            .block,
		            .block--white{background-color:#fff;}
		                .block__content{color:#000;}
		            .block--black{background-color:#000;}
		                .block--black .block__content,
		                .block--black a:hover{color:#fff;}

		                .block__content{padding:20px;border-top:3px solid #f3f3f3;text-align:left;}
		                    .block__content__left{padding:10px 0 20px 20px;}
		                    .block__image__right{padding-right:20px;height: auto;}
		                    .block__content__title{padding:20px 20px 0 20px;}
		                        .block__content__title .block__title{margin-bottom:0;Margin-bottom:0;}
		                    .block__type{color:#aaa;font-weight:700;font-size:12px;margin-bottom:7px;Margin-bottom:7px;}
		                    .block__intro{font-size:17px;line-height:22px;}
		                    .block__more{text-transform:uppercase;margin-bottom:0;Margin-bottom:0;}

		            .articles .block__intro{margin-bottom:30px;Margin-bottom:30px;}
		            .block__articles{padding-bottom:0;}
		            .block__article{padding-bottom:0px;}
		                .block__article__left{padding-right:20px;padding-bottom:20px;}
		                .block__article__image{padding-bottom:20px;}

		            .quote{color:#43B02A;font-size:20px;line-height:30px;}
		                .quote__cite{color:#43B02A;font-weight:700;margin-bottom:0;Margin-bottom:0;}

		            .border--green{border-top:3px solid #86bc25;}
		            .border--blue{border-top:3px solid #00a3e0;}

		            .block__icon__content{color:#00a3e0;padding-left:20px;}
		                .block__icon__content a{font-weight:normal;text-decoration:underline;}
		                .block__icon__content p{margin-bottom:0;Margin-bottom:0;}

		            .share__button{display:block;color:#fff;text-align:center;border-radius:3px;padding:10px;font-size:12px;text-transform:uppercase;}
		                .share__colleague{background-color:#86bc25;}
		                .share__twitter{background-color:#00a3e0;}
		                .share__facebook{background-color:#012169;}
		                .share a{color:#fff;font-weight: normal;text-transform: none;}

		            .social{}
		                .social__button{padding:0 10px;}

		            .button{background-color:#00a3e0;text-align:center;border-radius:3px;padding:16px 20px;color:#fff;font-weight:700;}
		                .button a{color:#fff;}
		                .button a:hover{color:#000;}

		            @media only screen and (max-width: 675px) {
		                .mobile-full{width:100%;display:block;float:none;height: auto;}
		                .mobile-padded{padding-left:10px;padding-right:10px;}
		                .mobile-hidden {display:none;}
		                .share {width:100%;}
		                    .share__button{width:auto;}

		                .mobile-half{width:49%;}
		                .mobile-half-spacer{display:none;}

		                .mobile-third{width:32%;}
		                .mobile-third-spacer{display:block;width:2%;}

		                .mobile-left{text-align:left;padding-top:20px;}
		                .block__article__left{width:66%;}
		                .block__article__image{width:33%;height: auto;}

		            }
		            @media only screen and (max-width: 400px) {
		                .mobile-article,
		                .mobile-half,
		                .mobile-third{width:100%;}
		                .mobile-article,
		                .mobile-half-spacer,
		                .mobile-third-spacer{display:block;}
		                .mobile-left-logo{display:block;width:100%;}
		                .mobile-left-text{text-align:left;padding-top:20px;display:block;width:100%;}
		                .mobile-left-text-web{text-align:left;padding-top:0px;display:block;width:100%;}

		                .header__title{font-size:25px;line-height:29px;}
		                .header__subtitle{font-size:25px;line-height:29px;}
		                .block__intro{font-size:16px;line-height:21px;}
		                .header__content{padding:22px 10px;}
		                .quote{font-size:17px;line-height:26px;}
		                h2{font-size:22px;}
		            }
		</style>
	</head>
	<body style=
	'margin-top:0;margin-bottom:0;margin-right:0;margin-left:0;Margin:0;padding-top:0;padding-bottom:0;padding-right:0;padding-left:0;-ms-text-size-adjust:100%;-webkit-text-size-adjust:100%;background-color:#f3f3f3;font-family:'Open Sans',verdana,arial,sans-serif!important;font-weight:400;font-size:14px;'>
	<!-- Standard header -->

		<table border='0' cellpadding='0' cellspacing='0' class='header' style='border-collapse:collapse;border-spacing:0;mso-table-lspace:0pt;mso-table-rspace:0pt;background-color:#000000;' width='100%'>
			<tr>
				<td align='center' style='border-collapse:collapse;'>
					<table border='0' cellpadding='0' cellspacing='0' class='block--black mobile-full' style=
					'border-collapse:collapse;border-spacing:0;mso-table-lspace:0pt;mso-table-rspace:0pt;background-color:#000;' width='90%'>
						<tr>
							<td align='left' class='header__content' style=
							'border-collapse:collapse;color:#ffffff;font-size:16px;line-height:22px;padding-top:15px;padding-bottom:15px;padding-right:10px;padding-left:10px;text-align:left;'>
								<table border='0' cellpadding='0' cellspacing='0' style='border-collapse:collapse;border-spacing:0;mso-table-lspace:0pt;mso-table-rspace:0pt;' width='100%'>
									<tr>
										<td align='left' class='mobile-full' style='border-collapse:collapse;' valign='bottom'>
											<img alt='Deloitte' class='header__logo' height='35' src='https://portaldeclientes.deloitte.com.br/img/email-template-deloitte-logo.png' style='-ms-interpolation-mode:bicubic;outline-style:none;border-style:none;display:block;' width='175'>
										</td>
									</tr>
								</table>
							</td>
						</tr>
					</table>
				</td>
			</tr>
		</table>
		<!-- Preheader text -->
		<!-- Web version block -->

		<table border='0' cellpadding='0' cellspacing='0' class='header' style='border-collapse:collapse;border-spacing:0;mso-table-lspace:0pt;mso-table-rspace:0pt;background-color:#f3f3f3;' width='100%'>
			<tr>
				<td align='center' style='border-collapse:collapse;'>
					<table border='0' cellpadding='0' cellspacing='0' class='block--spacer mobile-full' style=
					'border-collapse:collapse;border-spacing:0;mso-table-lspace:0pt;mso-table-rspace:0pt;background-color:#f3f3f3;' width='90%'>
						<tr>
							<td align='left' class='header__webversion' style=
							'border-collapse:collapse;color:#000000;border-bottom-width:0 ;border-bottom-style:solid;border-bottom-color:#75787B;font-size:12px;line-height:14px;padding-top:10px;padding-bottom:10px;padding-right:10px;padding-left:10px;text-align:center;'>
							<table border='0' cellpadding='0' cellspacing='0' style='border-collapse:collapse;border-spacing:0;mso-table-lspace:0pt;mso-table-rspace:0pt;' width='100%'>
									<tr>
										<td align='left' class='mobile-left-text-web' style='border-collapse:collapse;' valign='bottom'>
											<p class='header__webversion__text' style='margin-top:0;Margin-top:0;margin-bottom:0;Margin-bottom:0;color:#000;font-size:10px;line-height:12px;'>
                                                <a href='https://www.deloitte.com/' style='color:#000; text-decoration:none;'>Brasil</a>   |  <a href='https://portaldeclientes.deloitte.com.br'  style='color:#000;text-decoration:none;'>Portal</a>  
											</p>
										</td>
									</tr>
								</table>
							</td>
						</tr>
					</table>
				</td>
			</tr>
		</table>
		<!-- Start email -->
		<!-- Header block 1 300px image -->

		<table border='0' cellpadding='0' cellspacing='0' class='content' style='border-collapse:collapse;border-spacing:0;mso-table-lspace:0pt;mso-table-rspace:0pt;background-color:#f3f3f3;height:100%;'
		width='100%'>
			<tr>
				<td align='center' class='mobile-padded' style='border-collapse:collapse;'>
					<!-- 1 column -->
					<!-- Align block -->

					<table border='0' cellpadding='0' cellspacing='0' class='header__footer' style='border-collapse:collapse;border-spacing:0;mso-table-lspace:0pt;mso-table-rspace:0pt;background-color:#f3f3f3;'
					width='100%'>
						<tr>
							<td align='center' style='border-collapse:collapse;'>
								<!-- Align -->

								<table border='0' cellpadding='0' cellspacing='0' class='block--white mobile-full col-1' style=
								'border-collapse:collapse;border-spacing:0;mso-table-lspace:0pt;mso-table-rspace:0pt;background-color:#fff;' width='90%'>
									<tr>
										<td class='block__content' style=
										'border-collapse:collapse;color:#000;padding-top:20px;padding-bottom:20px;padding-right:20px;padding-left:20px;border-top-width:3px;border-top-style:solid;border-top-color:#f3f3f3;text-align:left;'>
										<h2 class='block__title' style='margin-top:0;Margin-top:0;font-size:24px;'>
												[#TITULO]
											</h2>

											<div class='block__intro' style='font-size:17px;line-height:22px;'>
												<p style='margin-top:0;Margin-top:0;line-height:20px;'>
													[#CONTEUDO]
												</p>
											</div>

											
											</p>
										</td>
									</tr>
								</table>
							</td>
						</tr>
					</table>
					<br>
					<!-- 1 column -->
					 <!-- Align block -->
				</td>
			</tr>
		</table>
		
		<!-- Legal -->
		 <!-- Align block -->

		<table border='0' cellpadding='0' cellspacing='0' class='header__footer' style='border-collapse:collapse;border-spacing:0;mso-table-lspace:0pt;mso-table-rspace:0pt;background-color:#f3f3f3;' width=
		'100%'>
			<tr>
				<td align='center' style='border-collapse:collapse;'>
					<!-- Align -->

					
				</td>
			</tr>
		</table>
		<br>
	</body>
</html>

";

        //[HttpGet]
        //[AllowAnonymous]
        //public async void Test()
        //{
        //    try
        //    {

        //        //Dictionary<string, string> UserSystemProfileDtoList = _userSystemProfileService.GetAllBySystemProfileWithInfoAsync("Central de Cadastro").Result.ToDictionary(s => s.User.Email, s => s.User.Name);
        //        //string a = "b";

        //        // _service.SendChangeClientStatusAsync(0, new Dictionary<string, string> { { "pnakakoge@deloitte.com", "Paulo" } }, null);
        //        // _service.SendChangeClientStatusAsync(1, new Dictionary<string, string> { { "pnakakoge@deloitte.com", "Paulo" } }, null);
        //        // _service.SendChangeClientStatusAsync(2, new Dictionary<string, string> { { "pnakakoge@deloitte.com", "Paulo" } }, null);
        //        // _service.SendChangeClientStatusAsync(3, new Dictionary<string, string> { { "pnakakoge@deloitte.com", "Paulo" } }, null);
        //        // _service.SendChangeClientStatusAsync(4, new Dictionary<string, string> { { "pnakakoge@deloitte.com", "Paulo" } }, null);
        //        //_service.SendChangeClientStatusAsync(3, "RegistrationCentral", null);

        //        _service.SendChangeClientStatusAsync(2, "RegistrationCentral", null, "pnakakoge@deloitte.com");
        //        _service.SendChangeClientStatusAsync(4, "RegistrationCentral", null, "pnakakoge@deloitte.com");
        //        _service.SendChangeClientStatusAsync(7, "RegistrationCentral", null, "pnakakoge@deloitte.com");

        //    }
        //    catch (Exception ex)
        //    {
        //        string a = ex.Message;
        //    }
        //}


   //     [HttpGet]
   //     [AllowAnonymous]
   //     public async void SendRPAMail(string email, string taxId, string entityName, string documentType = "CNPJ/CPF")
   //     {

   //         var collection = new MailAddressCollection();
			//collection.Add(new MailAddress(email, email));

   //         string subject = "Portal De Clientes - Cadastro do Cliente Validado com Sucesso.";
   //         _mailManager.SendMail(
   //                      from: "portaldeclientes@deloitte.com",
   //                      toList: collection,
   //                      subject: subject,
   //                      body: mailTemplate.Replace("[#TITULO]", "Cadastro do Cliente Validado com Sucesso.").Replace("[#CONTEUDO]",
   //                      @$"Olá,<br/><br/>
			//				Sua conta foi validada com sucesso pela Central de Cadastro. Agora, você já pode realizar a criação da oportunidade.
   //                         <br/><br/>
   //                         <ul>
   //                         <li>{documentType}:{taxId}</li>
   //                         <li>Nome do cliente: {entityName}</li>
   //                         </ul>
   //                         <p style='margin-top:0;Margin-top:0;line-height:20px;'></p>
			//				<p style='margin-top:0;Margin-top:0;line-height:20px;'>
   //                         Você poderá acompanhar o status diretamente no Portal, através do link abaixo:<br/><br/>
	  //                      <a href='https://portaldeclientes.deloitte.com.br/' target=""_blank"">https://portaldeclientes.deloitte.com.br/</a>
   //                         <br/>

			//				<br>Atenciosamente
			//				<br/>
   //                         <b>Equipe do Portal</b>
						
			//				<br>
			//				Deloitte Touche Tohmatsu.
   //                         "),
   //                      priority: MailPriority.Normal,
   //                      isBodyHtml: true
   //                      );
   //     }


        [HttpGet("sendrejectmail")]
        [AllowAnonymous]
        public async Task<IActionResult> SendRejectMail(string email, string documentType, string taxId, string entityName, string reasonComments)
        {
            var collection = new MailAddressCollection();
            collection.Add(new MailAddress(email, email));

            string subject = "Portal De Clientes - Cadastro do Cliente REPROVADO";
            _mailManager.SendMail(
                         from: "portaldeclientes@deloitte.com",
                         toList: collection,
                         subject: subject,
                         body: mailTemplate.Replace("[#TITULO]", "Cadastro do Cliente REPROVADO").Replace("[#CONTEUDO]",
                         @$"Olá,<br/><br/>
							Sua conta foi analisada pela Central de Cadastro e foi REPROVADA.
							<br/><br/>
                            <ul>
                            <li>{documentType}:{taxId}</li>
                            <li>Nome do Cliente: {entityName}</li>
							<li>Motivo da Reprovação: {reasonComments}</li>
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

            return Ok("E-mail enviado com sucesso.");
        }

		[HttpGet("sendfixmail")]
		[AllowAnonymous]
		public async Task<IActionResult> SendFixMail(string executiveName, string appSettingsKey, string documentType, string taxId, string entityName, string reasonComments)
		{
			MailAddressCollection? collection = null;
			if (string.IsNullOrEmpty(appSettingsKey) == false)
			{
				collection = GetAppSettingsContactList(appSettingsKey);
			}

			string subject = "Portal De Clientes - Cadastro do Cliente - Solicitação de Ajuste";
			_mailManager.SendMail(
						 from: "portaldeclientes@deloitte.com",
						 toList: collection,
						 subject: subject,
						 body: mailTemplate.Replace("[#TITULO]", "Cadastro do Cliente - Solicitação de Ajuste").Replace("[#CONTEUDO]",
						 @$"Olá,<br/><br/>
							Solicitação de ajuste para o cadastro de cliente
							<br/><br/>
                            <ul>
							<li>Nome do Solicitante: {executiveName}</li>
                            <li>{documentType}:{taxId}</li>
                            <li>Nome do Cliente: {entityName}</li>
							<li>Solicitação de Ajuste: {reasonComments}</li>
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

			return Ok("E-mail enviado com sucesso.");
		}

        [HttpGet("sendListResearchersForApproval")]
        [AllowAnonymous]
        public async Task<IActionResult> SendListResearchersForApprovalMail(string email, string documentType, string taxId, string entityName)
        {
            var collection = new MailAddressCollection();
            collection.Add(new MailAddress(email, email));

            string subject = "Portal De Clientes - Cadastro do Cliente - Aprovação de Pesquisados do BCK";
            _mailManager.SendMail(
                         from: "portaldeclientes@deloitte.com",
                         toList: collection,
                         subject: subject,
                         body: mailTemplate.Replace("[#TITULO]", "Cadastro do Cliente - Aprovação de Pesquisados do BCK").Replace("[#CONTEUDO]",
                         @$"Olá,<br/><br/>
							Sua conta necessita de aprovação da lista de pesquisados do BCK.
							<br/><br/>
                            <ul>
                            <li>{documentType}:{taxId}</li>
                            <li>Nome do Cliente: {entityName}</li>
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

            return Ok("E-mail enviado com sucesso.");
        }

        [HttpGet("listresearchersapproved")]
        [AllowAnonymous]
        public async Task<IActionResult> ListResearchersApproved(string executiveName, string registrationCenterUserEmail, string documentType, string taxId, string entityName)
        {
            var collection = new MailAddressCollection();
            collection.Add(new MailAddress(registrationCenterUserEmail, registrationCenterUserEmail));

            string subject = "Portal De Clientes - Cadastro do Cliente - Lista de Pesquisados do BCK - Aprovada";
            _mailManager.SendMail(
                         from: "portaldeclientes@deloitte.com",
                         toList: collection,
                         subject: subject,
                         body: mailTemplate.Replace("[#TITULO]", "Cadastro do Cliente - Lista de Pesquisados do BCK - Aprovada").Replace("[#CONTEUDO]",
                         @$"Olá,<br/><br/>
							Lista de pesquisados do BCK foi aprovada pelo Executivo: {executiveName}
							<br/><br/>
                            <ul>
                            <li>{documentType}:{taxId}</li>
                            <li>Nome do Cliente: {entityName}</li>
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

            return Ok("E-mail enviado com sucesso.");
        }

        [HttpGet("listresearchersrejected")]
        [AllowAnonymous]
        public async Task<IActionResult> ListResearchersRejected(string executiveName, string registrationCenterUserEmail, string documentType, string taxId, string entityName, string reasonRejected)
        {
            var collection = new MailAddressCollection();
            collection.Add(new MailAddress(registrationCenterUserEmail, registrationCenterUserEmail));

            string subject = "Portal De Clientes - Cadastro do Cliente - Lista de Pesquisados do BCK - Reprovada";
            _mailManager.SendMail(
                         from: "portaldeclientes@deloitte.com",
                         toList: collection,
                         subject: subject,
                         body: mailTemplate.Replace("[#TITULO]", "Cadastro do Cliente - Lista de Pesquisados do BCK - Reprovada").Replace("[#CONTEUDO]",
                         @$"Olá,<br/><br/>
							Lista de pesquisados do BCK foi reprovada pelo Executivo: {executiveName}
							<br/><br/>
                            <ul>
                            <li>{documentType}:{taxId}</li>
                            <li>Nome do Cliente: {entityName}</li>
							<li>Motivo da Reprovação: {reasonRejected}</li>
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

            return Ok("E-mail enviado com sucesso.");
        }


        private MailAddressCollection GetAppSettingsContactList(string key)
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
    }
}

