using OpenAI.Chat;
using UglyToad.PdfPig;

public class ResumeService : IResumeService
{
    private readonly ChatClient _chatClient;

    public ResumeService(ChatClient chatClient)
    {
        _chatClient = chatClient;
    }
    public async Task<string> AnalyzeAsync(IFormFile file)
    {
        string text = "";
        using (var stream = file.OpenReadStream())
        using (var pdf = PdfDocument.Open(stream))
        {
            foreach (var page in pdf.GetPages())
            {
                text += page.Text + "\n";
            }
        }
        return await CallOpenAI(text);
    }

    private async Task<string> CallOpenAI(string resumeText)
    {
        var prompt = $"Review this resume and give suggestions:\n{resumeText}";
        ChatCompletion completion = await _chatClient.CompleteChatAsync(prompt);
        return completion.Content[0].Text;
    }
}