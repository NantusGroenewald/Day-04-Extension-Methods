using System.Text.RegularExpressions;

namespace TheFluentValidator
{
    public static class Extensions
    {
        public static string ToCurrency(this decimal amount)
        {
            string fromattedAmount = amount.ToString("N2");
            return "R " + fromattedAmount;
        }

        public static bool IsSensitive(this string data)
        {
            if (string.IsNullOrEmpty(data)) return false;
            if (data.Contains("Password",StringComparison.OrdinalIgnoreCase) || data.Contains("Secret", StringComparison.OrdinalIgnoreCase) || data.Contains("Key", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public static string Truncate(this string longString, int amount)
        {
            if (string.IsNullOrEmpty(longString)) return longString; 
            return longString.Length <= amount ? longString : longString.Substring(0, amount).TrimEnd() + "...";
        }

        public static string Slugify(this string title)
        {
            if (string.IsNullOrEmpty(title)) return ""; 
            title =  Regex.Replace(title, @"[^a-zA-Z0-9\s-]", "").ToLower(); 
            return title.Replace(" ", "-"); 
        }
    }
}
