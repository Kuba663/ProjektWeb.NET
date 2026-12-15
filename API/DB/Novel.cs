namespace API.DB
{
    public class Novel
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Synopsis { get; set; }

        public Guid AuthorID { get; set; }
        public User Author { get; set; }

        public IList<User> Editors { get; set; }

        public IList<Tag> Tags { get; set; }
        public IList<NovelTag> NovelTags { get; set; }
    }
}
