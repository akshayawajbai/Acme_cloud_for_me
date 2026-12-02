namespace AcMECloud.Unified
{
    /// <summary>
    /// Conversions that fit text into a limited field: a value cut to a length and two parts joined into one line (an address, a name).
    /// </summary>
    public static partial class ConversionHelper
    {
        /// <summary>
        /// Trims a text and cuts it to a maximum length.
        /// </summary>
        /// <param name="value">The text; null or blank gives null.</param>
        /// <param name="maxLength">The longest length to keep; the text is cut at this length and trimmed again, so the result never ends with a space.</param>
        /// <returns>The trimmed text of at most maxLength characters, or null when nothing is left.</returns>
        public static string? LimitText(string? value, int maxLength)
        {
            string text = (value ?? string.Empty).Trim();
            if (text.Length > maxLength)
            {
                text = text[..Math.Max(maxLength, 0)].TrimEnd();
            }

            return text.Length == 0 ? null : text;
        }

        /// <summary>
        /// Joins two optional parts into one line, leaving out a part that is blank.
        /// </summary>
        /// <param name="first">The first part, for example the first address line.</param>
        /// <param name="second">The second part, for example the second address line.</param>
        /// <param name="separator">The text written between the two parts when both are present, for example ", ".</param>
        /// <returns>The trimmed parts joined with the separator, or null when both are blank.</returns>
        public static string? JoinText(string? first, string? second, string separator)
        {
            string head = (first ?? string.Empty).Trim();
            string tail = (second ?? string.Empty).Trim();
            if (head.Length == 0 && tail.Length == 0)
            {
                return null;
            }

            return head.Length == 0 ? tail : tail.Length == 0 ? head : head + separator + tail;
        }

        /// <summary>
        /// Reads the first value of a separated list, as the existing system does (Bosco.Utility CommonMethod.GetFirstValue): the text before the
        /// first separator, or the whole text when there is none. Nothing is trimmed.
        /// </summary>
        /// <param name="list">The list, for example "a@x.org,b@x.org" or the legacy "2,1" (identifier and status); null gives an empty string.</param>
        /// <param name="separator">The separator, for example a comma.</param>
        /// <returns>The first value.</returns>
        public static string FirstListValue(string? list, char separator)
        {
            string text = list ?? string.Empty;
            int position = text.IndexOf(separator, StringComparison.Ordinal);
            return position < 0 ? text : text[..position];
        }

        /// <summary>
        /// Reads every value after the first of a separated list, as the existing system does (Bosco.Utility CommonMethod.RemoveFirstValue): the text
        /// after the first separator, or an empty string when there is no separator. Nothing is trimmed.
        /// </summary>
        /// <param name="list">The list, for example "a@x.org,b@x.org"; null gives an empty string.</param>
        /// <param name="separator">The separator, for example a comma.</param>
        /// <returns>The remaining values, still separated, or an empty string.</returns>
        public static string RemainingListValues(string? list, char separator)
        {
            string text = list ?? string.Empty;
            int position = text.IndexOf(separator, StringComparison.Ordinal);
            return position < 0 ? string.Empty : text[(position + 1)..];
        }
    }
}
