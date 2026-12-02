namespace AcMECloud.Auth.Application.Tests.Support
{
    /// <summary>
    /// Hand-written ISmtpMailService that records each mail and answers <see cref="Sends"/>; nothing is sent.
    /// </summary>
    public sealed class FakeMailService: ISmtpMailService
    {
        /// <summary>
        /// One recorded mail.
        /// </summary>
        /// <param name="Subject">The subject.</param>
        /// <param name="Content">The body.</param>
        /// <param name="ToAddress">The recipient.</param>
        /// <param name="CcAddress">The copy address(es) asked for.</param>
        public sealed record SentMail(string Subject, string Content, string ToAddress, string CcAddress);

        /// <summary>Gets or sets a value indicating whether a send succeeds.</summary>
        public bool Sends { get; set; } = true;

        /// <summary>Gets the mails asked for, in order.</summary>
        public List<SentMail> Mails { get; } = [];

        /// <summary>
        /// Returns the content unchanged.
        /// </summary>
        /// <param name="mailContent">The content.</param>
        /// <returns>The content.</returns>
        public string FormatMailContent(string mailContent)
        {
            return mailContent;
        }

        /// <summary>
        /// Records the mail and answers <see cref="Sends"/>.
        /// </summary>
        /// <param name="mailSubject">The subject.</param>
        /// <param name="mailContent">The body.</param>
        /// <param name="toAddress">The recipient.</param>
        /// <param name="cCAddress">The copy address(es), recorded.</param>
        /// <param name="attachmentFile">Not used.</param>
        /// <param name="bCCAddress">Not used.</param>
        /// <param name="cancellationToken">Not used.</param>
        /// <returns><see cref="Sends"/>.</returns>
        public Task<bool> SendMailAsync(string mailSubject, string mailContent, string toAddress, string cCAddress = "", string attachmentFile = "", string bCCAddress = "", CancellationToken cancellationToken = default)
        {
            Mails.Add(new SentMail(mailSubject, mailContent, toAddress, cCAddress));
            return Task.FromResult(Sends);
        }
    }
}
