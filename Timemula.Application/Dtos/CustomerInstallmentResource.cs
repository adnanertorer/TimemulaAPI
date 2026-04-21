using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;
using System;

namespace Timemula.WebApi.Domain.Resources
{
    public class CustomerInstallmentResource
    {
        public int Id { get; set; }
        [DataMember]
        public int CustomerId { get; set; }
        [Required, DataMember]
        public int TotalInstallment { get; set; } // taksit sayısı
        [Required, DataMember]
        public int DayNumber { get; set; }
        [Required, DataMember]
        public decimal Interest { get; set; } // vade farkı yüzde oran
        [Required, DataMember]
        public bool IsPackage { get; set; }
        [Required, DataMember]
        public int ServiceId { get; set; }
        [Required, DataMember]
        public decimal Amount { get; set; }
        [DataMember]
        public bool IsManuel { get; set; }
        [DataType(DataType.DateTime), DataMember]
        public DateTime? PaymentDate { get; set; }
        [Required, DataType(DataType.DateTime), DataMember]
        public DateTime CreatedAt { get; set; }
        [Required, DataMember]
        public long? CreatedBy { get; set; }
        [DataMember]
        public string RelatingId { get; set; }
        [DataMember]
        public decimal? OldDebt { get; set; }
    }
}
