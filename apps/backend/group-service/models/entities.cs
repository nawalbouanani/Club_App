namespace GroupService.Models
{
    public class Group
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Biography { get; set; }
        public string Image { get; set; }
        public string Type { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class Member
    {
        public string Id { get; set; }
        public string GroupId { get; set; }
        public string Type { get; set; }
    }

    public class Goal
    {
        public string Id { get; set; }
        public string Description { get; set; }
        public string Type { get; set; }
        public string GroupId { get; set; }
        public string ExternalId { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class Progress
    {
        public string Id { get; set; }
        public string GroupId { get; set; }
        public string UserId { get; set; }
        public string Status { get; set; }
    }

    public class Message
    {
        public string Id { get; set; }
        public string UserId { get; set; }
        public string GroupId { get; set; }
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}