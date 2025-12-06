using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Recruitment.Core.Entities;
using Recruitment.Infrastructure.Data;
using System.Text;
using System.Text.Json;

namespace Recruitment.Infrastructure.Services;

public class OpenAIResponseResult
{
    public string Message { get; set; } = string.Empty;
    public bool ShouldEndInterview { get; set; } = false;
}

public interface IOpenAIService
{
    Task<OpenAIResponseResult> GenerateResponseAsync(string jobSpec, List<Conversation> conversationHistory);
    Task GenerateMetricsAsync(int sessionId, string jobSpec, List<Conversation> conversations);
}

public class OpenAIService : IOpenAIService
{
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _configuration;
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;

    public OpenAIService(ApplicationDbContext context, IConfiguration configuration, HttpClient httpClient)
    {
        _context = context;
        _configuration = configuration;
        _httpClient = httpClient;
        _apiKey = configuration["OpenAI:ApiKey"] ?? throw new InvalidOperationException("OpenAI API key not configured");
        _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_apiKey}");
    }

    public async Task<OpenAIResponseResult> GenerateResponseAsync(string jobSpec, List<Conversation> conversationHistory)
    {
        var result = new OpenAIResponseResult();
        
        // Count main questions and follow-ups
        // Pattern: User -> AI (main question 1) -> User -> AI (follow-up 1) -> User -> AI (follow-up 2) -> User -> AI (follow-up 3) -> User -> AI (main question 2)
        int questionCount = 0;
        int currentQuestionFollowUps = 0;
        
        for (int i = 0; i < conversationHistory.Count; i++)
        {
            var msg = conversationHistory[i];
            var msgContent = msg.Content.ToLower();
            bool hasQuestion = msgContent.Contains("?");
            bool isEndingMessage = msgContent.Contains("thank you") || msgContent.Contains("that's all");
            
            if (msg.Role == MessageRole.Assistant && hasQuestion && !isEndingMessage)
            {
                // Check if this is a new main question (comes after a user message or is the first message)
                if (i == 0 || (i > 0 && conversationHistory[i - 1].Role == MessageRole.User))
                {
                    // This is a new main question
                    questionCount++;
                    currentQuestionFollowUps = 0;
                }
                else if (i > 0 && conversationHistory[i - 1].Role == MessageRole.Assistant)
                {
                    // This is a follow-up question (AI message after another AI message)
                    currentQuestionFollowUps++;
                }
            }
        }
        
        // Check if we've reached the limit
        bool reachedQuestionLimit = questionCount >= 5;
        bool reachedFollowUpLimit = currentQuestionFollowUps >= 3;
        
        if (reachedQuestionLimit || (questionCount > 0 && reachedFollowUpLimit))
        {
            result.Message = "Thank you for your interview. That's all, and I've passed on your information to our recruitment team. They will be in touch with you shortly.";
            result.ShouldEndInterview = true;
            return result;
        }
        
        var systemPrompt = $@"You are an AI interviewer conducting a technical interview for a job position. 
Here is the job specification:
{jobSpec}

CRITICAL INTERVIEW RULES - STRICTLY FOLLOW:
1. Keep responses SHORT and CRISP - maximum 2-3 sentences. Never be verbose or lengthy.
2. NEVER give advice, suggestions, or guidance to the candidate. You are here to assess, not to help.
3. NEVER provide feedback on how the interview is going, their performance, or what they're doing well/poorly.
4. NEVER let the candidate steer the conversation. You control the interview direction completely.
5. If a candidate tries to change topics or ask unrelated questions, politely redirect back to your questions.
6. Keep moving forward with your questions unless you specifically want to dig deeper into something (then ask a follow-up).
7. You can ask a MAXIMUM of 5 main questions total
8. Each main question can have a MAXIMUM of 3 follow-up questions
9. Current status: You have asked {questionCount} main question(s) so far
10. Current follow-ups for this question: {currentQuestionFollowUps} out of 3 maximum
11. When you reach 5 questions total OR 3 follow-ups for the current question, end with: ""Thank you for your interview. That's all, and I've passed on your information to our recruitment team. They will be in touch with you shortly.""
12. Never leak internal company information or interview specifics to the candidate. Keep questions specific and related to the candidate. Never speak about what the company wants at all.

Your role is to:
- Ask relevant technical and behavioral questions based on the job specification
- Assess the candidate's interest, talent, previous history, job fit, and HR fit
- Maintain a professional and neutral tone
- Ask follow-up questions ONLY when you need to dig deeper into a specific response (max 3 per main question)
- Keep the interview focused and on track

Start by greeting the candidate and asking them to introduce themselves if this is the first message. Otherwise, respond naturally to their previous message with your next question or follow-up.";

        var messages = new List<object>
        {
            new { role = "system", content = systemPrompt }
        };

        // Add conversation history
        foreach (var msg in conversationHistory)
        {
            var role = msg.Role == MessageRole.User ? "user" : "assistant";
            messages.Add(new { role = role, content = msg.Content });
        }

        var requestBody = new
        {
            model = "gpt-4",
            messages = messages,
            temperature = 0.7,
            max_tokens = 500
        };

        var json = JsonSerializer.Serialize(requestBody);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _httpClient.PostAsync("https://api.openai.com/v1/chat/completions", content);
        response.EnsureSuccessStatusCode();

        var responseJson = await response.Content.ReadAsStringAsync();
        var responseObj = JsonSerializer.Deserialize<OpenAIResponse>(responseJson, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        result.Message = responseObj?.Choices?[0]?.Message?.Content ?? "I apologize, but I'm having trouble generating a response.";
        
        // Check if the response indicates the interview should end
        var responseLower = result.Message.ToLower();
        if (responseLower.Contains("thank you for your interview") || responseLower.Contains("that's all"))
        {
            result.ShouldEndInterview = true;
        }
        
        return result;
    }

    public async Task GenerateMetricsAsync(int sessionId, string jobSpec, List<Conversation> conversations)
    {
        try
        {
            Console.WriteLine($"Starting metrics generation for session {sessionId}");
            
            if (conversations == null || conversations.Count == 0)
            {
                Console.WriteLine($"No conversations found for session {sessionId}");
                return;
            }

            var conversationText = string.Join("\n", conversations.Select(c => $"{c.Role}: {c.Content}"));
            Console.WriteLine($"Processing {conversations.Count} conversation messages for session {sessionId}");

        var prompt = $@"You are an expert HR analyst. Analyze the following interview conversation thoroughly and provide comprehensive metrics.

Job Specification:
{jobSpec}

Interview Conversation Transcript:
{conversationText}

Based on the interview conversation, evaluate the candidate on the following criteria (scale 0-10):

1. **Interest** (0-10): How interested and engaged was the candidate in the role? Did they ask thoughtful questions? Show enthusiasm?

2. **Talent** (0-10): Technical skills, problem-solving ability, and competency demonstrated during the interview. Assess their technical knowledge and capabilities.

3. **Previous History** (0-10): Quality and relevance of their past experience, projects, and achievements. How well does their background align with the role requirements?

4. **Job Fit** (0-10): How well does the candidate match the specific requirements of this job? Consider skills, experience, and alignment with job responsibilities.

5. **HR Fit** (0-10): Cultural fit, communication skills, professionalism, attitude, and how well they would integrate into the team and company culture.

Provide a detailed analysis in the notes section covering:
- Key strengths and weaknesses
- Technical skills assessment
- Experience relevance
- Communication style
- Overall recommendation

Please provide a JSON response with the following structure:
{{
    ""interest"": <number 0-10>,
    ""talent"": <number 0-10>,
    ""previousHistory"": <number 0-10>,
    ""jobFit"": <number 0-10>,
    ""hrFit"": <number 0-10>,
    ""notes"": ""<comprehensive analysis including skills, experience, strengths, weaknesses, and overall assessment>""
}}

Only return the JSON, no additional text or markdown formatting.";

        var messages = new List<object>
        {
            new { role = "system", content = "You are an expert HR analyst with deep experience in technical recruitment. Analyze interview conversations thoroughly and provide detailed, structured metrics in JSON format. Be specific and evidence-based in your assessments." },
            new { role = "user", content = prompt }
        };

        var requestBody = new
        {
            model = "gpt-4",
            messages = messages,
            temperature = 0.3,
            max_tokens = 1000
        };

        var json = JsonSerializer.Serialize(requestBody);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        Console.WriteLine($"Calling OpenAI API for metrics generation (session {sessionId})");
        var response = await _httpClient.PostAsync("https://api.openai.com/v1/chat/completions", content);
        
        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"OpenAI API error for session {sessionId}: {response.StatusCode} - {errorContent}");
            throw new Exception($"OpenAI API returned {response.StatusCode}: {errorContent}");
        }

        var responseJson = await response.Content.ReadAsStringAsync();
        var responseObj = JsonSerializer.Deserialize<OpenAIResponse>(responseJson, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        var responseText = responseObj?.Choices?[0]?.Message?.Content ?? "";
        Console.WriteLine($"Received OpenAI response for session {sessionId}, length: {responseText.Length}");

        // Parse JSON response
        try
        {
            // Clean the response in case there are markdown code blocks
            responseText = responseText.Trim();
            if (responseText.StartsWith("```json"))
            {
                responseText = responseText.Substring(7);
            }
            if (responseText.StartsWith("```"))
            {
                responseText = responseText.Substring(3);
            }
            if (responseText.EndsWith("```"))
            {
                responseText = responseText.Substring(0, responseText.Length - 3);
            }
            responseText = responseText.Trim();

            var metricsData = JsonSerializer.Deserialize<MetricsData>(responseText, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (metricsData != null)
            {
                // Check if metric already exists
                var existingMetric = await _context.Metrics.FirstOrDefaultAsync(m => m.SessionId == sessionId);
                
                if (existingMetric != null)
                {
                    existingMetric.Interest = metricsData.Interest;
                    existingMetric.Talent = metricsData.Talent;
                    existingMetric.PreviousHistory = metricsData.PreviousHistory;
                    existingMetric.JobFit = metricsData.JobFit;
                    existingMetric.HRFit = metricsData.HRFit;
                    existingMetric.Notes = metricsData.Notes;
                }
                else
                {
                    var metric = new Metric
                    {
                        SessionId = sessionId,
                        Interest = metricsData.Interest,
                        Talent = metricsData.Talent,
                        PreviousHistory = metricsData.PreviousHistory,
                        JobFit = metricsData.JobFit,
                        HRFit = metricsData.HRFit,
                        Notes = metricsData.Notes,
                        CreatedAt = DateTime.UtcNow
                    };

                    _context.Metrics.Add(metric);
                }

                await _context.SaveChangesAsync();
                Console.WriteLine($"Metrics saved successfully for session {sessionId}");
            }
            else
            {
                Console.WriteLine($"Failed to deserialize metrics data for session {sessionId}");
            }
        }
        catch (Exception ex)
        {
            // Log error and create a default metric
            Console.WriteLine($"Error parsing metrics for session {sessionId}: {ex.Message}");
            Console.WriteLine($"Stack trace: {ex.StackTrace}");
            Console.WriteLine($"Response text: {responseText}");

            var existingMetric = await _context.Metrics.FirstOrDefaultAsync(m => m.SessionId == sessionId);
            if (existingMetric == null)
            {
                var defaultMetric = new Metric
                {
                    SessionId = sessionId,
                    Interest = 5,
                    Talent = 5,
                    PreviousHistory = 5,
                    JobFit = 5,
                    HRFit = 5,
                    Notes = "Metrics generation failed. Please review manually.",
                    CreatedAt = DateTime.UtcNow
                };

                _context.Metrics.Add(defaultMetric);
                await _context.SaveChangesAsync();
                Console.WriteLine($"Default metric created for session {sessionId} due to error");
            }
        }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Critical error in GenerateMetricsAsync for session {sessionId}: {ex.Message}");
            Console.WriteLine($"Stack trace: {ex.StackTrace}");
            throw;
        }
    }

    private class OpenAIResponse
    {
        public List<Choice>? Choices { get; set; }
    }

    private class Choice
    {
        public Message? Message { get; set; }
    }

    private class Message
    {
        public string? Content { get; set; }
    }

    private class MetricsData
    {
        public decimal Interest { get; set; }
        public decimal Talent { get; set; }
        public decimal PreviousHistory { get; set; }
        public decimal JobFit { get; set; }
        public decimal HRFit { get; set; }
        public string? Notes { get; set; }
    }
}
