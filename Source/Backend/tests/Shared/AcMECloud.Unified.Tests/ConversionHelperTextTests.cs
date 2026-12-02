namespace AcMECloud.Unified.Tests
{
    /// <summary>
    /// Tests for the text-fitting conversions of <see cref="ConversionHelper"/>: cutting a text to a limit and joining two parts into one line.
    /// </summary>
    public class ConversionHelperTextTests
    {
        [Theory]
        [InlineData("abc", 5, "abc")]
        [InlineData("  abc  ", 5, "abc")]
        [InlineData("abcdef", 3, "abc")]
        [InlineData("ab cdef", 3, "ab")]
        [InlineData("abc", 3, "abc")]
        [InlineData("", 3, null)]
        [InlineData("   ", 3, null)]
        [InlineData(null, 3, null)]
        [InlineData("abc", 0, null)]
        public void LimitText_Value_IsTrimmedAndCut(string? value, int maxLength, string? expected)
        {
            Assert.Equal(expected, ConversionHelper.LimitText(value, maxLength));
        }

        [Theory]
        [InlineData("1 Main Street", "Suite 2", ", ", "1 Main Street, Suite 2")]
        [InlineData(" 1 Main Street ", " Suite 2 ", ", ", "1 Main Street, Suite 2")]
        [InlineData("1 Main Street", null, ", ", "1 Main Street")]
        [InlineData("1 Main Street", "  ", ", ", "1 Main Street")]
        [InlineData(null, "Suite 2", ", ", "Suite 2")]
        [InlineData("", "", ", ", null)]
        [InlineData(null, null, ", ", null)]
        public void JoinText_TwoParts_LeavesOutABlankPart(string? first, string? second, string separator, string? expected)
        {
            Assert.Equal(expected, ConversionHelper.JoinText(first, second, separator));
        }

        [Theory]
        [InlineData("2,1", "2")]
        [InlineData("a@x.org,b@x.org,c@x.org", "a@x.org")]
        [InlineData("a@x.org", "a@x.org")]
        [InlineData(",b", "")]
        [InlineData("", "")]
        [InlineData(null, "")]
        public void FirstListValue_List_IsTheTextBeforeTheFirstSeparator(string? list, string expected)
        {
            Assert.Equal(expected, ConversionHelper.FirstListValue(list, ','));
        }

        [Theory]
        [InlineData("2,1", "1")]
        [InlineData("a@x.org,b@x.org,c@x.org", "b@x.org,c@x.org")]
        [InlineData("a@x.org", "")]
        [InlineData("a,", "")]
        [InlineData(null, "")]
        public void RemainingListValues_List_IsTheTextAfterTheFirstSeparator(string? list, string expected)
        {
            Assert.Equal(expected, ConversionHelper.RemainingListValues(list, ','));
        }
    }
}
