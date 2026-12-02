namespace AcMECloud.Unified.Enums
{
    /// <summary>
    /// Data types used to describe database parameters and columns, with the MySQL 8 type each one maps to. The numeric values are fixed (they may be stored
    /// or exchanged), so never renumber a member; add new members at the end.
    /// </summary>
    public enum DbDataType
    {
        /// <summary>64-bit integer (MySQL BIGINT).</summary>
        BigInt = 0,

        /// <summary>True or false (MySQL TINYINT(1), also written BOOLEAN).</summary>
        Boolean = 1,

        /// <summary>Unsigned 8-bit integer (MySQL TINYINT UNSIGNED).</summary>
        Byte = 2,

        /// <summary>Fixed-length text (MySQL CHAR(n), utf8mb4).</summary>
        Char = 3,

        /// <summary>Calendar date without time (MySQL DATE).</summary>
        Date = 4,

        /// <summary>Date and time (MySQL DATETIME(6), stored in UTC).</summary>
        DateTime = 5,

        /// <summary>Date and time with minute precision (MySQL DATETIME(0); MySQL has no separate small type).</summary>
        SmallDateTime = 6,

        /// <summary>Exact decimal number (MySQL DECIMAL(p,s)).</summary>
        Decimal = 7,

        /// <summary>Double-precision floating-point number (MySQL DOUBLE).</summary>
        Double = 8,

        /// <summary>Currency amount (MySQL DECIMAL(18,2); MySQL has no money type).</summary>
        Money = 9,

        /// <summary>Integer (MySQL INT).</summary>
        Int = 10,

        /// <summary>16-bit integer (MySQL SMALLINT).</summary>
        Int16 = 11,

        /// <summary>32-bit integer (MySQL INT).</summary>
        Int32 = 12,

        /// <summary>64-bit integer (MySQL BIGINT).</summary>
        Int64 = 13,

        /// <summary>Signed 8-bit integer (MySQL TINYINT).</summary>
        SByte = 14,

        /// <summary>Single-precision floating-point number (MySQL FLOAT).</summary>
        Single = 15,

        /// <summary>Text (MySQL VARCHAR(n), utf8mb4).</summary>
        String = 16,

        /// <summary>Time interval (MySQL TIME).</summary>
        TimeSpan = 17,

        /// <summary>Unsigned 16-bit integer (MySQL SMALLINT UNSIGNED).</summary>
        UInt16 = 18,

        /// <summary>Unsigned 32-bit integer (MySQL INT UNSIGNED).</summary>
        UInt32 = 19,

        /// <summary>Unsigned 64-bit integer (MySQL BIGINT UNSIGNED).</summary>
        UInt64 = 20,

        /// <summary>Binary data as a byte array (MySQL VARBINARY(n)).</summary>
        ByteArray = 21,

        /// <summary>Variable-length text (MySQL VARCHAR(n)).</summary>
        VarChar = 22,

        /// <summary>Variable-length Unicode text (MySQL VARCHAR(n) in utf8mb4; MySQL has no separate national type).</summary>
        NVarChar = 23,

        /// <summary>No type.</summary>
        None = 24,

        /// <summary>Long text (MySQL MEDIUMTEXT).</summary>
        Memo = 25,

        /// <summary>Large binary object (MySQL LONGBLOB).</summary>
        Blob = 26,

        /// <summary>Long text (MySQL TEXT).</summary>
        Text = 27,

        /// <summary>XML document (stored as MySQL LONGTEXT; MySQL has no XML type).</summary>
        Xml = 28,

        /// <summary>Single bit (MySQL BIT(1); prefer Boolean, TINYINT(1)).</summary>
        Bit = 29,

        /// <summary>Long Unicode text (MySQL LONGTEXT in utf8mb4).</summary>
        NText = 30,

        /// <summary>JSON document (MySQL JSON).</summary>
        Json = 31
    }
}
