using System.Runtime.Intrinsics.X86;

namespace API.DB
{
    public class Tag
    {
        public Guid Id { get; set; }  
        public string Name { get; set; }
        public IList<Novel> TaggedNovels { get; set; }
        public IList<NovelTag> NovelTags { get; set; }
    }

    public class NovelTag
    {
        public Guid TagId { get; set; }
        public Guid NovelId { get; set; }
        public int VotesFor { get; set; }
        public int VotesAgainst { get; set; }
    }
}
