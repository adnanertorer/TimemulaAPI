using Timemula.Domain.Abstracts;

namespace Timemula.Domain.Entities;

    public class CashBoxType : IAuditEntity
    {
        public int Id { get; set; }
        public string CashBoxTypeName { get; set; }

        public Company Company { get; set; }
}

