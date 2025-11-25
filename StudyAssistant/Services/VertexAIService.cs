using Google.Cloud.AIPlatform.V1;
using Google.Protobuf.WellKnownTypes;
using BE.Services.Interfaces;

namespace BE.Services;
public class VertexAIService : IVertexAIService
{
    private readonly PredictionServiceClient _predictionServiceClient;
    private readonly string _textGenerationEndpoint;
    private readonly string _embeddingEndpoint;

    public VertexAIService(IConfiguration configuration)
    {
        _predictionServiceClient = PredictionServiceClient.Create();
        var projectId = configuration["GoogleVertexAI:ProjectId"] ?? throw new InvalidOperationException("ProjectId is not configured.");
        var location = configuration["GoogleVertexAI:Location"] ?? throw new InvalidOperationException("Location is not configured.");
        var textGenerationModel = configuration["GoogleVertexAI:Model"] ?? throw new InvalidOperationException("Model is not configured.");
        var embeddingModel = configuration["GoogleVertexAI:EmbeddingModel"] ?? throw new InvalidOperationException("EmbeddingModel is not configured.");

        _textGenerationEndpoint = $"projects/{projectId}/locations/{location}/publishers/google/models/{textGenerationModel}";
        _embeddingEndpoint = $"projects/{projectId}/locations/{location}/publishers/google/models/{embeddingModel}";
    }

    public async Task<string> GenerateCourseStructureAsync(string documentsContent, string userGoal = "")
    {
        var prompt = $@"You are a **professional online course designer** experienced in creating structured, engaging, and outcome-driven courses for platforms like **Udemy** or **Coursera**.

Documents Content:
{documentsContent}

User's Learning Goal: {userGoal}

Please analyze the materials and create a **well-structured, Udemy-style course outline** using the following JSON format:
{{
  ""courseTitle"": ""Catchy and professional title..."",
  ""courseDescription"": ""Short but inspiring summary (2–4 sentences)..."",
  ""topics"": [
    {{
      ""title"": ""Topic 1 Title (make it student-focused, actionable)"",
      ""description"": ""Overview of what this topic covers..."",
      ""content"": ""Detailed explanation of the course content..."",
      ""estimatedTimeMinutes"": 30,
      ""subtopics"": [
        {{
          ""title"": ""Subtopic 1.1 Title"",
          ""description"": ""What this subtopic teaches..."",
          ""content"": ""1–3 sentences summarizing key ideas..."",
          ""estimatedTimeMinutes"": 15
        }}
      ]
    }}
  ]
}}

Guidelines:
1. Create 3–7 main topics (logical learning stages)
2. Each topic may have 0–5 subtopics
3. Provide realistic time estimates
4. Progress logically (beginner → advanced)
5. Use engaging, learner-centered language
6. Summarize relevant content
7. Keep text concise (1–4 sentences)
8. Output ONLY valid JSON
9. Do not truncate
10. Generate in same language as User's Learning Goal

Generate the full Udemy-style course structure now:";

        return await PredictTextAsync(prompt, temperature: 0.35, maxTokens: 8000);
    }

    public async Task<string> PredictTextAsync(string prompt, double temperature = 0.7, int maxTokens = 2048)
    {
        var generateContentRequest = new GenerateContentRequest
        {
            Model = _textGenerationEndpoint,
            Contents =
                {
                    new Content
                    {
                        Role = "user",
                        Parts = { new Part { Text = prompt } }
                    }
                },
            GenerationConfig = new GenerationConfig
            {
                Temperature = (float)temperature,
                MaxOutputTokens = maxTokens
            }
        };

        GenerateContentResponse response = await _predictionServiceClient.GenerateContentAsync(generateContentRequest);

        if (response.Candidates.Any() && response.Candidates.First().Content.Parts.Any())
        {
            return response.Candidates.First().Content.Parts.First().Text;
        }

        return "No response from AI.";
    }
}