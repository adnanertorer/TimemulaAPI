using Microsoft.Extensions.Configuration;
using System.Net.Mail;
using System.Net;
using System.Threading.Tasks;
using System;
using Timemula.Application.Dtos;
using Timemula.Domain.Wrappers;

namespace Timemula.WebApi.Tools;

public class MailService(IConfiguration configuration)
{
    private readonly IConfiguration _configuration = configuration;

    public async Task<BaseResponse<StatusResource>> SendPasswordResetEmailAsync(string recipientEmail, string resetLink)
    {
        try
        {
            var smtpServer = _configuration["EmailSettings:SmtpServer"];
            if (string.IsNullOrWhiteSpace(smtpServer))
            {
                return new BaseResponse<StatusResource>
                {
                    ClientMessage = "E-posta yapılandırması hatalı: SMTP sunucusu eksik.",
                    DynamicClass = null,
                    Message = "E-posta yapılandırması hatalı: SMTP sunucusu eksik.",
                    Success = false
                };
            }

            if(_configuration["EmailSettings:Port"] == null)
            {
                return new BaseResponse<StatusResource>
                {
                    ClientMessage = "E-posta yapılandırması hatalı: Port bilgisi eksik.",
                    DynamicClass = null,
                    Message = "E-posta yapılandırması hatalı: Port bilgisi eksik.",
                    Success = false
                };
            }

            if(_configuration["EmailSettings:SenderEmail"] == null || _configuration["EmailSettings:SenderPassword"] == null)
            {
                return new BaseResponse<StatusResource>
                {
                    ClientMessage = "E-posta yapılandırması hatalı: Gönderen e-posta veya şifre bilgisi eksik.",
                    DynamicClass = null,
                    Message = "E-posta yapılandırması hatalı: Gönderen e-posta veya şifre bilgisi eksik.",
                    Success = false
                };
            }
            var port = int.Parse(_configuration["EmailSettings:Port"]!.ToString());
            var senderEmail = _configuration["EmailSettings:SenderEmail"];
            var senderPassword = _configuration["EmailSettings:SenderPassword"];
            var enableSsl = bool.Parse(_configuration["EmailSettings:EnableSSL"]!.ToString());

            if(senderEmail == null || senderPassword == null)
            {
                return new BaseResponse<StatusResource>
                {
                    ClientMessage = "E-posta yapılandırması hatalı: Gönderen e-posta veya şifre bilgisi eksik.",
                    DynamicClass = null,
                    Message = "E-posta yapılandırması hatalı: Gönderen e-posta veya şifre bilgisi eksik.",
                    Success = false
                };
            }

            var mail = new MailMessage
            {
                From = new MailAddress(senderEmail),
                Subject = "Timemula İçin Parola Sıfırlama Talebi",
                Body = $"Merhaba,\n\nTimemula parolanızı sıfırlamak için aşağıdaki bağlantıya tıklayın:\n\n{resetLink}\n\nEğer bu işlemi siz yapmadıysanız, lütfen bu e-postayı dikkate almayın.",
                IsBodyHtml = false
            };
            mail.To.Add(recipientEmail);

            using (var smtpClient = new SmtpClient(smtpServer, port))
            {
                smtpClient.UseDefaultCredentials = false;
                smtpClient.Credentials = new NetworkCredential(senderEmail, senderPassword);
                smtpClient.EnableSsl = enableSsl;

                smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;

                await smtpClient.SendMailAsync(mail);
            }

            return new BaseResponse<StatusResource>
            {
                ClientMessage = "Belirttiğiniz e-posta adresinize bir parola sıfırlama bağlantısı gönderildi.",
                DynamicClass = null,
                Message = "Belirttiğiniz e-posta adresinize bir parola sıfırlama bağlantısı gönderildi.",
                Success = true
            };
        }
        catch(Exception ex)
        {
            return new BaseResponse<StatusResource>
            {
                ClientMessage = "E-posta gönderilirken bir hata oluştu.",
                DynamicClass = null,
                Message = ex.Message,
                Success = false
            };
        }
        
    }
}
