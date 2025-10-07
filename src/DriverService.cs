using System;
using System.Net;
using System.Text;
using System.IO;

namespace TrnServiceWrapper
{
    public class DriverService : IDisposable
    {
        private readonly string _username;
        private readonly string _password;
        private readonly WebClient _webClient;
        private string _endpointUrl = "https://bar.rmto.ir/Service2/TRNServiceV02.svc";

        public DriverService(string username, string password, bool ignoreSslErrors = false, string endpointUrl = null)
        {
            _username = username ?? throw new ArgumentNullException(nameof(username));
            _password = password ?? throw new ArgumentNullException(nameof(password));
            if (!string.IsNullOrEmpty(endpointUrl)) _endpointUrl = endpointUrl;

            if (ignoreSslErrors)
            {
                ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
            }

            _webClient = new WebClient();
            _webClient.Headers.Add("Content-Type", "text/xml; charset=utf-8");
            _webClient.Headers.Add("SOAPAction", "http://tempuri.org/ITRNService/GetDriverByNational_ID");
        }

        public string GetDriverByNational_ID(string nationalId)
        {
            if (string.IsNullOrWhiteSpace(nationalId))
                throw new ArgumentException("nationalId is required", nameof(nationalId));

            string envelope = BuildSoapEnvelope(nationalId);
            try
            {
                byte[] responseBytes = _webClient.UploadData(_endpointUrl, "POST", Encoding.UTF8.GetBytes(envelope));
                return Encoding.UTF8.GetString(responseBytes);
            }
            catch (WebException ex)
            {
                using (var reader = new StreamReader(ex.Response.GetResponseStream()))
                {
                    return "Error: " + reader.ReadToEnd();
                }
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }

        private string BuildSoapEnvelope(string nationalId)
        {
            return $@"<?xml version=""1.0"" encoding=""utf-8""?>
<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
  <s:Header>
    <Security xmlns=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd"">
      <UsernameToken>
        <Username>{System.Security.SecurityElement.Escape(_username)}</Username>
        <Password>{System.Security.SecurityElement.Escape(_password)}</Password>
      </UsernameToken>
    </Security>
  </s:Header>
  <s:Body>
    <GetDriverByNational_ID xmlns=""http://tempuri.org/"">
      <nationalID>{System.Security.SecurityElement.Escape(nationalId)}</nationalID>
    </GetDriverByNational_ID>
  </s:Body>
</s:Envelope>";
        }

        public void Dispose()
        {
            _webClient?.Dispose();
        }
    }
}
