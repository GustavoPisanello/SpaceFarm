namespace GS_C_.Domain.Entities
{
    public class Alert
    {
        public int Id { get; private set; }

        public int ReadingId { get; private set; }

        public string Message { get; private set; }

        public DateTime CreatedAt { get; private set; }

        public bool isResolved { get; private set; }

        public Alert(int readingId, string message)
        {
            ReadingId = readingId;
            Message = message;
            CreatedAt = DateTime.UtcNow;
            isResolved = false;
        }

        public void Resolve() => isResolved = true;
    }
}
