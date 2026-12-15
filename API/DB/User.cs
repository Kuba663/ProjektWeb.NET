using API.Services.User;

namespace API.DB
{
    public class User
    {
        public Guid Id { get; set; }
        public string Handle { get; set; }
        public string Username { get; set; }
        public byte[] PasswordHash { get; set; }
        public string EMail { get; set; }
        public IList<User> Related { get; set; }
        public IList<UserRelationship> UserRelationships { get; set; }

        public IList<Novel> WrittenNovels { get; set; }
        public IList<Novel> EditedNovels { get; set; }
    }

    public class UserRelationship
    {
        public Guid FromUserId { get; set; }
        public Guid ToUserId { get; set; }

        public UserRelationshipType Relationship { get; set; }
    }
}
