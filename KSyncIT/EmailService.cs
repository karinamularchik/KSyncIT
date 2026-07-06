using System.Net;
using System.Net.Mail;

public class EmailService
{
    public async Task SendEmailAsync(string email, string subject, string message)
    {
        var client = new SmtpClient("smtp.gmail.com", 587) // Для Gmail
        {
            EnableSsl = true,
            Credentials = new NetworkCredential("твой_email@gmail.com", "пароль_приложения")
        };

        await client.SendMailAsync(new MailMessage("твой_email@gmail.com", email, subject, message));
    }
}