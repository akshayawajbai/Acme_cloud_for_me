namespace AcMECloud.Core.Extension
{
    /// <summary>
    /// An extra column of a MySQL log table (see <see cref="MySqlLogSink"/>): the Serilog event property it stores and its size.
    /// </summary>
    public sealed class MySqlLogColumn
    {
        /// <summary>
        /// Creates a column definition.
        /// </summary>
        /// <param name="columnName">Column name: snake_case, lower case letters, digits and underscores, starting with a letter (for example user_id).</param>
        /// <param name="propertyName">Name of the Serilog event property stored in the column (a Constant.LogProperty member).</param>
        /// <param name="maxLength">Maximum number of characters (VARCHAR(n)), or null for unlimited text (LONGTEXT). Longer values are cut to this length.</param>
        /// <exception cref="ArgumentException">The column name is not a lower case snake_case identifier, the property name is blank, or the length is not positive.</exception>
        public MySqlLogColumn(string columnName, string propertyName, int? maxLength)
        {
            MySqlLogSink.ThrowIfNotSnakeCase(columnName, nameof(columnName));
            ArgumentException.ThrowIfNullOrWhiteSpace(propertyName);
            if (maxLength is <= 0)
            {
                throw new ArgumentException(ExceptionMessages.LogColumnLengthInvalid, nameof(maxLength));
            }

            ColumnName = columnName;
            PropertyName = propertyName;
            MaxLength = maxLength;
        }

        /// <summary>
        /// Column name in the log table (snake_case).
        /// </summary>
        public string ColumnName { get; }

        /// <summary>
        /// Name of the Serilog event property stored in the column.
        /// </summary>
        public string PropertyName { get; }

        /// <summary>
        /// Maximum number of characters (VARCHAR(n)), or null for LONGTEXT.
        /// </summary>
        public int? MaxLength { get; }

        /// <summary>
        /// The MySQL type of the column: VARCHAR(n) or LONGTEXT.
        /// </summary>
        public string SqlType => MaxLength is int length ? $"VARCHAR({length.ToString(CultureInfo.InvariantCulture)})" : "LONGTEXT";
    }
}
