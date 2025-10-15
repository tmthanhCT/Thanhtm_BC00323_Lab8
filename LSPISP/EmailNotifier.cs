namespace LSPISP
{
    public class EmailNotifier : INontifier
    {
        public void Notify(string message)
        {
            // Implementation for sending email notification
            Console.WriteLine($"Email sent: {message}");
        }
    }
}