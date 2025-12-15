using System;

namespace BlogPlatform.Data.DTOs
{
    public class CommentDTO
    {
        public int Id { get; set; }
        public string Content { get; set; } = string.Empty;
        public bool IsApproved { get; set; }
        public int ArticleId { get; set; }
        public int UserId { get; set; }
        public int? ParentId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string ArticleTitle { get; set; } = string.Empty;
    }

    public class CreateCommentDTO
    {
        public string Content { get; set; } = string.Empty;
        public int ArticleId { get; set; }
        public int UserId { get; set; }
        public int? ParentId { get; set; }
    }

    public class UpdateCommentDTO
    {
        public string? Content { get; set; }
        public bool? IsApproved { get; set; }
    }
}