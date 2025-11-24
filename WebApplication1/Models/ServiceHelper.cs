using Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Mail;
using System.Net.Mime;
using System.Threading.Tasks;

namespace PMS.Models
{
    public class ServiceHelper
    {
        public async static Task SendSMS(CallPickupModel cpmodel, string base_url , string ticketID)
        {
           // string baseUrl = "http://172.16.0.10/leop";
            string baseUrl = base_url;

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Add("API_KEY", "5b82300b95cf3e47ad28dae49f1824d1");

                SmsLogModel smsModel = new SmsLogModel();
                smsModel.Host = "telenor";
                smsModel.UserName = "cms";
                smsModel.Password = "a";

                smsModel.Message = $@"Dear {cpmodel.CP_Name}, A Ticket #{ticketID} has been generated against PICKUP request and will be processed at the earliest. Please contact us on 021-111-300-786 for any further Help.";

                smsModel.MobileNo = cpmodel.CP_Cell.Replace("-", "");

                var myContent = JsonConvert.SerializeObject(smsModel);
                var buffer = System.Text.Encoding.UTF8.GetBytes(myContent);
                var byteContent = new ByteArrayContent(buffer);
                byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");

                var rs = await client.PostAsync("leop/api/Sms/SendSms", byteContent);
            }
        }

        public async static Task SendEmail(string emailAddress, string html, string subject = null, AlternateView alternateViewHtml = null, Attachment file = null, string bccmails = null, string ccemails = null)
        {

            MailMessage mail = new MailMessage();
            mail.To.Add(emailAddress);
            mail.From = new MailAddress("noreply@leopardscourier.com");
            mail.Subject = string.IsNullOrEmpty(subject) ? "Email From PMS" : subject;

            if (!string.IsNullOrEmpty(bccmails))
            {
                if (bccmails.Contains(","))
                {
                    bccmails.Split(',').ToList().ForEach(x =>
                    {
                        mail.Bcc.Add(new MailAddress(x));
                    });
                }
                else
                {
                    mail.Bcc.Add(new MailAddress(bccmails));
                }
            }

            if (!string.IsNullOrEmpty(ccemails))
            {
                if (ccemails.Contains(","))
                {
                    ccemails.Split(',').ToList().ForEach(x =>
                    {
                        mail.CC.Add(new MailAddress(x));
                    });
                }
                else
                {
                    mail.CC.Add(new MailAddress(ccemails));
                }
            }

            mail.IsBodyHtml = true;
            SmtpClient smtp = new SmtpClient();
            smtp.Host = "mail.leopardscourier.com";
            smtp.Credentials = new NetworkCredential
                 ("noreply@leopardscourier.com", "gwa8!EnDk5");
            smtp.Port = 587;
            // smtp.Port = 25;
            if (alternateViewHtml != null) mail.AlternateViews.Add(alternateViewHtml);
            if (file != null) mail.Attachments.Add(file);

            string body = html;
            mail.Body = body;
            smtp.EnableSsl = false;

            try
            {
                await smtp.SendMailAsync(mail);
            }
            catch (Exception)
            {
                throw;
            }
        }

    }
}
