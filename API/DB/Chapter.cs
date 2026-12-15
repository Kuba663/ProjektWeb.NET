namespace API.DB
{
    public class Chapter
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public UInt16 Number { get; set; }
        public UInt16 Volume { get; set; }
        public Guid ParentNovelId { get; set; }
        public Novel ParentNovel { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? LastEdit { get; set; }
        public string Content { get; set; }
        public List<ChapterRevision> Revisions { get; set; }

    }
    public class ChapterRevision
    {
        public Guid Id { get; set; }
        public Guid ChapterId { get; set; }
        public string? Name { get; set; }
        public string? ContentDelta { get; set; }
    }
}
