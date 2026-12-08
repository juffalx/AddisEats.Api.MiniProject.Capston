using System.Net;
using System.Text.RegularExpressions;

namespace AddisEats.Api.MiniProject.Capston.Notifications;



public class TemplateRenderer : ITemplateRenderer
{
    private static readonly Regex Placeholder = new(@"\{\{(\w+)\}\}", RegexOptions.Compiled);
    private static readonly Regex Tags = new(@"<[^>]*>", RegexOptions.Compiled);
    private static readonly Regex Control = new(@"[\x00-\x1F\x7F]", RegexOptions.Compiled);

    public string RenderHtml(string name, string culture, IReadOnlyDictionary<string, string> values) =>
    Fill(Load(name, culture, "html"), values, v => WebUtility.HtmlEncode(Control.Replace(v, " ")));

    public string RenderText(string name, string culture, IReadOnlyDictionary<string, string> values) =>
        Fill(Load(name, culture, "txt"), values, v => Control.Replace(Tags.Replace(v, string.Empty), " "));

    private static string Load(string name, string culture, string extension) =>
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Templates", $"{name}.{culture}.{extension}"));

    private static string Fill(string template, IReadOnlyDictionary<string, string> values, Func<string, string> clean) =>
        Placeholder.Replace(template, m =>
            values.TryGetValue(m.Groups[1].Value, out var value) ? clean(value) : string.Empty);
}