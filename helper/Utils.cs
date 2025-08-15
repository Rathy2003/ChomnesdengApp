namespace BlogApp.helper
{
    public static class Utils
    {
        private static readonly System.Globalization.CultureInfo km = System.Globalization.CultureInfo.GetCultureInfo("km");
        private static readonly string pattern = "dddd d MMMM yyyy";

        public static string ToKhmerDate(DateTime date)
        {
            return date.ToString(pattern, km );

        }
    }
}
