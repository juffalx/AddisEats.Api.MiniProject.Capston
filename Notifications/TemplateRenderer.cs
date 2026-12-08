using System.Text.RegularExpressions;

namespace AddisEats.Api.MiniProject.Capston.Notifications;

public interface ITemplateRenderer
{
    string RenderHtml(string name, string culture, IReadOnlyDictionary<string, string> values);
    string RenderText(string name, string culture, IReadOnlyDictionary<string, string> values);
}

public class TemplateRenderer : ITemplateRenderer
{
    private static readonly Regex Placeholder = new(@"\{\{(\w+)\}\}", RegexOptions.Compiled);

    public string RenderHtml(string name, string culture, IReadOnlyDictionary<string, string> values) =>
        Fill(Load(name, culture, "html"), values, v => v);

    public string RenderText(string name, string culture, IReadOnlyDictionary<string, string> values) =>
        Fill(Load(name, culture, "txt"), values, v => v);

    private static string Load(string name, string culture, string extension) =>
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Templates", $"{name}.{culture}.{extension}"));

    private static string Fill(string template, IReadOnlyDictionary<string, string> values, Func<string, string> clean) =>
        Placeholder.Replace(template, m =>
            values.TryGetValue(m.Groups[1].Value, out var value) ? clean(value) : string.Empty);
}