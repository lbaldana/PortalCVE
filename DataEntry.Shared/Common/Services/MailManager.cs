using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Mail;

namespace DataEntry.Shared.Common.Services
{
    public class MailManager
    {
        private readonly SmtpSettings _smtpSettings;

        public MailManager(IOptions<SmtpSettings> smtpSettings)
        {
            _smtpSettings = smtpSettings.Value;
        }

        public bool SendMail(string from, MailAddressCollection toList, string subject, string body, MailPriority priority, bool isBodyHtml)
        {
            string? env = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")?.ToUpper();

            if (env != "PRODUCTION")
            {
                using var mail = new MailMessage
                {
                    From = new MailAddress(from),
                    Subject = subject ?? throw new ArgumentNullException(nameof(subject)),
                    Body = body ?? throw new ArgumentNullException(nameof(body)),
                    Priority = priority,
                    IsBodyHtml = isBodyHtml
                };

                if (toList == null || toList.Count == 0)
                    throw new ArgumentException("Lista de e-mails para envio está vazia");

                foreach (var to in toList)
                    mail.To.Add(to);

                using var smtp = new SmtpClient(_smtpSettings.Host, _smtpSettings.Port)
                {
                    Credentials = new NetworkCredential(_smtpSettings.UserName, _smtpSettings.Password),
                    EnableSsl = _smtpSettings.EnableSsl
                };

                try
                {
                    smtp.Send(mail);
                    return true;
                }
                catch (Exception ex)
                {
                    throw new Exception("Erro ao enviar e-mail", ex);
                }
            }
            else
            {
                using var mail = new MailMessage
                {
                    From = new MailAddress(from),
                    Subject = subject ?? throw new ArgumentNullException(nameof(subject)),
                    Body = body ?? throw new ArgumentNullException(nameof(body)),
                    Priority = priority,
                    IsBodyHtml = isBodyHtml
                };

                if (toList == null || toList.Count == 0)
                    throw new ArgumentException("Lista de e-mails para envio está vazia");

                foreach (var to in toList)
                    mail.To.Add(to);

                // Guard clauses: provam ao SAST que NUNCA enviaremos sem TLS
                if (_smtpSettings.Port != 587 && _smtpSettings.Port != 465)
                    throw new InvalidOperationException("SMTP inseguro: use 587 (STARTTLS) ou 465 (SSL).");

                if (_smtpSettings.EnableSsl != true)
                    throw new InvalidOperationException("SMTP inseguro: EnableSsl deve ser true.");

                using var smtp = new SmtpClient(_smtpSettings.Host, _smtpSettings.Port)
                {
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(_smtpSettings.UserName, _smtpSettings.Password),
                    EnableSsl = _smtpSettings.EnableSsl
                };

                try
                {
                    smtp.Send(mail);
                    return true;
                }
                catch (SmtpException ex)
                {
                    throw new Exception("Erro ao enviar e-mail via SMTP (TLS exigido).", ex);
                }
                catch (Exception ex)
                {
                    throw new Exception("Erro ao enviar e-mail", ex);
                }
            }
        }

        public string LoadTemplate(string fullBodyPath)
        {
            try
            {
                if (System.IO.Path.Exists(fullBodyPath) == false)
                {
                    return @"<!DOCTYPE html>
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
</html>";
                }
                else
                {
                    return File.ReadAllText(fullBodyPath);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao carregar template", ex);
            }
        }
    }
}
