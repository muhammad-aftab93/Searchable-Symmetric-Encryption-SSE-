using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SseScheme.Database.Entities
{
    [Table("SseKeywords")]
    public class SseKeywords
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long SseKeywordsId { get; set; }
        [StringLength(120)]
        public string SseKeyword { get; set; } = null!;
        [StringLength(120)]
        public string SseKeywordNumFiles { get; set; } = null!;
        [StringLength(120)]
        public string SseKeywordNumSearch { get; set; } = null!;
    }
}

