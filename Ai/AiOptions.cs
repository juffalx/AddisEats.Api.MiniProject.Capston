namespace AddisEats.Api.MiniProject.Capston.Ai;

public class AiOptions
{
    public bool Enabled { get; set; } = false;
    public string BaseUrl { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;
    public string Model { get; set; } = "small-fast-model";
    public int TimeoutSeconds { get; set; } = 10;
    public int MaxTokens { get; set; } = 60;
}