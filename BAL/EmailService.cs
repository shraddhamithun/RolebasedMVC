using System.Net.Mail;

public class EmailService
{
    public void SendExamLink(string toEmail, string employeeName, string examName, string formLink)
    {
        string subject = $"New Exam Assigned: {examName}";
        string body = $@"
            Hi {employeeName},<br/><br/>
            You have been assigned an exam: <strong>{examName}</strong>.<br/>
            Click below to start the exam:<br/>
            <a href='{formLink}'>Start Exam</a><br/><br/>
            Please complete it within the given time.<br/><br/>
            Thanks,<br/>
            HR Team
        ";

        MailMessage mail = new MailMessage();
        mail.From = new MailAddress("saykersc@gmail.com", "HR Team");
        mail.To.Add(toEmail);
        mail.Subject = subject;
        mail.Body = body;
        mail.IsBodyHtml = true;

        SmtpClient smtp = new SmtpClient("smtp.gmail.com");
        smtp.Port = 587;
        smtp.Credentials = new System.Net.NetworkCredential("saykersc@gmail.com", "fwmhlheofwfeuzcq");
        smtp.EnableSsl = true;

        smtp.Send(mail);
    }

    public void SendOfferLetter(string toEmail, string candidateName)
    {
        string subject = "Congratulations! Offer Letter from Our Company";

        string body = $@"
        Dear {candidateName},<br/><br/>

        Congratulations! 🎉<br/>
        We are pleased to inform you that you have been <strong>selected</strong> for the position.<br/><br/>

        Please find your offer details below:<br/>
        Position: Software Developer<br/>
        Joining Date: 1st March 2026<br/><br/>

        Kindly reply to this mail to confirm your acceptance.<br/><br/>

        Regards,<br/>
        HR Team
    ";

        MailMessage mail = new MailMessage();
        mail.From = new MailAddress("saykersc@gmail.com", "HR Team");
        mail.To.Add(toEmail);
        mail.Subject = subject;
        mail.Body = body;
        mail.IsBodyHtml = true;

        SmtpClient smtp = new SmtpClient("smtp.gmail.com");
        smtp.Port = 587;
        smtp.Credentials = new System.Net.NetworkCredential("saykersc@gmail.com", "fwmhlheofwfeuzcq");
        smtp.EnableSsl = true;

        smtp.Send(mail);
    }

}
