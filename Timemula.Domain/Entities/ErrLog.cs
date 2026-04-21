using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Timemula.Domain.Entities;

    public class ErrLog
    {
        [Column("LogId"), Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long LogId { get; set; }
        public DateTime CreatedAt { get; set; }
        public string LogText { get; set; }
        public string LogType { get; set; }
    }