 

namespace PromiseGroupTask.Category
{
    public class MyCategory
    {
        public int Id { get; set; }
        public string? CategotoryName { get; set; }
        public int? ParentId { get; set; } 
        public List<MyCategory> ChildrenCategotory { get; set; } = new();
    }
}
