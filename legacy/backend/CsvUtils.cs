using System.Text;

namespace api.Helpers;

public static class CsvUtils
{
    public static string RemoveSpecialCharacters(string str) {
        if (str == null)
        {
            return "";
        }
        StringBuilder sb = new StringBuilder();
        foreach (char c in str) {
            if ((c >= '0' && c <= '9') || (c >= 'A' && c <= 'Z') 
                                       || (c >= 'a' && c <= 'z') 
                                       || c == '.' || c == '_'
                                       || c == ' ' || c == 'á'||c == 'é'||c == 'í'||c == 'ó'||c == 'ú'
                                       || c == 'Á'||c == 'É'||c == 'Í'||c == 'Ó'||c == 'Ú'
                                       ) {
                sb.Append(c);
            }
        }
        return sb.ToString();
    }
}