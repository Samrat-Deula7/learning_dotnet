using System.Text.Json;

namespace CookieCookBook.DataAccess
{
    public class StringJsonRepository : StringRepository
    {
        private static readonly string Separator = Environment.NewLine;

        protected override string StringToText(List<string> strings)
        {
            return JsonSerializer.Serialize(strings);
        }

        protected override List<string> TextToStrings(string fileContents)
        {
            return JsonSerializer.Deserialize<List<string>>(fileContents);
        }
    }



}