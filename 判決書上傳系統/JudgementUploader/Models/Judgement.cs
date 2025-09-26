using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JudgementUploader.Models
{
    public class Judgement
    {
        public string Jid { get; set; } = default!;
        public string Jyear { get; set; } = default!;
        public string Jcase { get; set; } = default!;
        public string Jno { get; set; } = default!;
        public DateTime Jdate { get; set; }
        public string Jtitle { get; set; } = default!;
        public string Jfull { get; set; } = default!;
        public string Jpdf { get; set; } = default!;
        public string? FolderDate { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
