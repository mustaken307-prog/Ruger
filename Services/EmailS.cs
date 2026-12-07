using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace RC.Services
{
    public class EmailS
    {
        private readonly string _apiKey;
        private readonly HttpClient _httpClient;

        public EmailS(IConfiguration config)
        {
            _apiKey = config["Resend:ApiKey"] ?? "";
            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_apiKey}");
        }

        public async Task SendVerificationCode(string toEmail, string code)
        {
            var payload = new
            {
                from = "onboarding@resend.dev", // إيميل Resend التجريبي
                to = toEmail,
                subject = "كود التحقق الخاص بك - RUGER",
                html = $@"
                    <div style='font-family: Arial; text-align: center; background-color: #0a0a0a; color: white; padding: 20px;'>
                        <h2 style='color: #a855f7;'>مرحباً بك في RUGER</h2>
                        <p>كود التحقق الخاص بك هو:</p>
                        <h1 style='background: #1e3a8a; padding: 10px; display: inline-block; border-radius: 8px;'>{code}</h1>
                    </div>"
            };

            var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("https://api.resend.com/emails", content);
            
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Resend API Error: {error}");
            }
        }
    }
}
