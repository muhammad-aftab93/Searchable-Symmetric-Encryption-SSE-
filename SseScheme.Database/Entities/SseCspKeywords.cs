using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SseScheme.Database.Entities
{
    [Table("SseCspKeywords")]
    public class SseCspKeywords
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long CspKeywordsId { get; set; }
        [StringLength(120)]
        public string CspKeywordsAddress { get; set; } = null!;
        [StringLength(120)]
        public string CspKeywordValue { get; set; } = null!;
    }
}

