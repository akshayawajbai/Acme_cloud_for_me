namespace AcMECloud.Unified.Tests.MailService
{
    /// <summary>
    /// Tests for <see cref="MailContents.LegacyPasswordReset"/>: the existing system's password reset mail, its subject unchanged, the user name
    /// and the new password HTML-encoded in the legacy text.
    /// </summary>
    public sealed class MailContentsLegacyPasswordResetTests
    {
        [Fact]
        public void LegacyPasswordReset_UserAndPassword_IsTheLegacyText()
        {
            string body = MailContents.LegacyPasswordReset("alex", "bc1@*#$xyz");

            Assert.Contains("<b>Dear  alex , </b>", body, StringComparison.Ordinal);
            Assert.Contains("Welcome to Acme.erp Portal.", body, StringComparison.Ordinal);
            Assert.Contains("Your Password has been reset successfully. You can login to the portal by using following details.", body, StringComparison.Ordinal);
            Assert.Contains("Username: <b>alex</b><br/><br/> Password: bc1@*#$xyz<br/><br/>", body, StringComparison.Ordinal);
            Assert.Contains("Acme.erp Team", body, StringComparison.Ordinal);
        }

        [Fact]
        public void LegacyPasswordReset_Markup_IsEncoded()
        {
            string body = MailContents.LegacyPasswordReset("<b>x</b>", "a&b");

            Assert.Contains("&lt;b&gt;x&lt;/b&gt;", body, StringComparison.Ordinal);
            Assert.Contains("Password: a&amp;b", body, StringComparison.Ordinal);
        }

        [Fact]
        public void LegacyPasswordResetSubject_IsTheLegacySubject()
        {
            Assert.Equal("Password Reset Success for Acme.erp Portal", MailContents.LegacyPasswordResetSubject);
        }
    }
}
