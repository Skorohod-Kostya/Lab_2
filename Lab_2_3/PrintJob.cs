namespace Lab2_Task3
{
    public class PrintJob
    {
        public string User { get; set; }
        public string Document { get; set; }
        public int Priority { get; set; }

        public PrintJob(string user, string document, int priority)
        {
            User = user;
            Document = document;
            Priority = priority;
        }

        public override string ToString()
        {
            return $"Користувач: {User}, Документ: {Document}, Пріоритет: {Priority}";
        }
    }
}