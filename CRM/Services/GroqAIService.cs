using Newtonsoft.Json;
using System.Text;

namespace CRM.Services
{
    public class GroqAIService
    {
        private readonly string _apiKey = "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";
        private readonly string _endpoint = "https://api.groq.com/openai/v1/chat/completions";

        public async Task<string> CallGroq(string systemPrompt, string userQuestion)
        {
            using var client = new HttpClient();
            client.DefaultRequestHeaders.Add("Authorization", $"Bearer {_apiKey}");

            var requestBody = new
            {
                model = "llama-3.3-70b-versatile",
                messages = new[] {
            new { role = "system", content = systemPrompt },
            new { role = "user", content = userQuestion }
        },
                temperature = 0.1
            };

            var content = new StringContent(JsonConvert.SerializeObject(requestBody), Encoding.UTF8, "application/json");
            var response = await client.PostAsync(_endpoint, content);
            var result = await response.Content.ReadAsStringAsync();

            // BƯỚC QUAN TRỌNG: Kiểm tra nếu yêu cầu thất bại
            if (!response.IsSuccessStatusCode)
            {
                // Trả về nội dung lỗi để bạn biết Groq đang báo gì (ví dụ: Invalid API Key)
                return "Lỗi từ Groq: " + result;
            }

            dynamic json = JsonConvert.DeserializeObject(result);

            // Kiểm tra xem cấu trúc JSON có đúng không trước khi truy cập
            if (json != null && json.choices != null && json.choices.Count > 0)
            {
                return json.choices[0].message.content.ToString();
            }

            return "Không nhận được phản hồi hợp lệ từ AI.";
        }
    }
}