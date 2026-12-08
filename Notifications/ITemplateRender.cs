namespace AddisEats.Api.MiniProject.Capston.Notifications;


public interface ITemplateRenderer
{
    string RenderHtml(string name, string culture, IReadOnlyDictionary<string, string> values);
    string RenderText(string name, string culture, IReadOnlyDictionary<string, string> values);

}