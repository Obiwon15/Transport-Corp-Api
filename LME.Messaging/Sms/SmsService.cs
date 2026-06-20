using LME.Core.Extensions;
using LME.Core.Timing;
using LME.Messaging.Model;
using LME.Messaging.Sms.Model;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Net.Http;
using System;
using System.Net.Http.Headers;
using System.Text;


namespace LME.Messaging.Sms
{
    public class SMSService : ISMSService
    {
        public static IWebClient WebClientSource;

        public SMSService(IWebClient webClient)
        {
            WebClientSource = webClient;
        }

        public void SendSMSNow(string message, string sender = "", params string[] recipient)
        {
            var model = new SMSLiveModel
            {
                Message = message,
                Sender = sender,
                Recipient = recipient
            };

            //Task.WaitAll(KonnectKirusaSMS(model).SendSmsAsync());
            Task.WaitAll(OgoSMS(model).SendSmsAsync());
        }

        public SMSSenderModel OgoSMS(SMSLiveModel model)
        {
            var smsBody = model.Message;
            var recipient = model.Recipient.ArrayToCommaSeparatedString().UrlEncode();
            

            var url = "http://www.ogosms.com/dynamicapi/?username=LibraMotors&password=Libra123$&sender=LIBMOT.COM&numbers=" + recipient + "&message=" + smsBody;
            var senderModel = new SMSSenderModel
            {
                ApiUrl = url,
                Method = "GET"
            };
            return senderModel;
        }

        public SMSSenderModel KonnectKirusaSMS(SMSLiveModel model)
        {
            var url = "https://konnect.kirusa.com/api/v1/Accounts/ESTu+oOQqpnXkJGHxGrlMA==/Messages";
            var senderModel = new SMSSenderModel
            {
                ApiUrl = url,
                Method = "POST", 
                Body = JsonConvert.SerializeObject(new
                {
                    from= "23434565",
                    id = $"{Clock.Now.ToFileTimeUtc()}",
                    sender_mask = "LIBMOT",
                    to = model.Recipient,
                    body = model.Message,
                }),
                Headers = new Dictionary<string, string>()
                {
                    ["Authorization"] = "vuHX4LeAUpCvI2CCmTeAd27I1ZiIW0CdM859hQZqVaY="
                }
            };

            return senderModel;
        }


        public class KonnectAPI
        {
            private readonly HttpClient _httpClient;
            Response resp;
            string baseurl;
            /// <summary>
            /// Initialize constructor with authkey and accountid parameters. 
            /// </summary>
            /// <param name="authKey"></param>
            /// <param name="authId"></param>
            public KonnectAPI(string authKey, string accountId)
            {
                baseurl = $"https://konnect.kirusa.com/api/v1/Accounts/{accountId}/";
                _httpClient = new HttpClient();
                _httpClient.BaseAddress = new Uri(baseurl);
                _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                _httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", authKey);

            }

            public async Task<bool> SendSMS(RequestSMS request)
            {
                try
                {
                    var uri = baseurl + "Messages";
                    var content = JsonConvert.SerializeObject(request, Formatting.None, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });
                    var buffer = Encoding.UTF8.GetBytes(content);
                    var byteContent = new ByteArrayContent(buffer);
                    byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                    var response = await _httpClient.PostAsync(uri, byteContent);
                    var result = response.Content.ReadAsStringAsync().Result;
                    resp = JsonConvert.DeserializeObject<Response>(result);
                    if (resp.status == "ok")
                    {
                        return true;
                    }

                    return false;
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.ToString() + $"Error code returned: {resp.error_code} with reason {resp.error_reason}");
                }
                return false;
            }
        }


        public class Response
        {
            public string status { get; set; }
            public string error_code { get; set; }
            public string error_reason { get; set; }
        }


        public class RequestSMS
        {
            // Unique transaction id for the request
            public string id { get; set; }
            //The sender phone number. If not specified, the default sender id is used.
            public string from { get; set; }
            // The destination phone number, multiple phone numbers should be passed as a JSON array separated by comma.
            public List<string> to { get; set; }
            // The string to mask the sender.
            public string sender_mask { get; set; }
            // The full text of the message
            public string body { get; set; }

        }
    }
}