using FluentEmail.Core;
using FluentEmail.MailKitSmtp;

Email.DefaultSender = new MailKitSender(new SmtpClient("smtp.gmail.com", 587, "your_email@gmail.com", "your_password"));

var email = Email
    .From("your_email@gmail.com")
    .To("recipient@example.com")
    .Subject("Test Email")
    .Body("Hello, this is a test email!")
    .Send();
