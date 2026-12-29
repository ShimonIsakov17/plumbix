using System.Data;
using System.Globalization;

namespace PlumbixWS.PlumbixORM
{
    /// <summary>Converts between C# values and the way they are stored in Access.</summary>
    public static class DbConvert
    {
        public const string DateFormat = "yyyy-MM-dd";

        public static string GetText(this IDataReader reader, string column)
        {
            return Convert.ToString(reader[column]) ?? string.Empty;
        }

        public static int GetNumber(this IDataReader reader, string column)
        {
            return Convert.ToInt32(reader[column]);
        }

        public static int? GetNumberOrNull(this IDataReader reader, string column)
        {
            object value = reader[column];
            return value == DBNull.Value ? null : Convert.ToInt32(value);
        }

        // Dates are saved in Access as text, for example "2024-01-10".
        public static DateTime GetDate(this IDataReader reader, string column)
        {
            return DateTime.ParseExact(reader.GetText(column), DateFormat, CultureInfo.InvariantCulture);
        }

        public static string ToDbDate(this DateTime date)
        {
            return date.ToString(DateFormat, CultureInfo.InvariantCulture);
        }

        // Prices are whole numbers in Access. [WholeNumber] rejects anything else before this point.
        public static int ToDbNumber(this decimal amount)
        {
            return decimal.ToInt32(amount);
        }

        public static int? ToDbNumber(this decimal? amount)
        {
            return amount.HasValue ? decimal.ToInt32(amount.Value) : null;
        }
    }
}
