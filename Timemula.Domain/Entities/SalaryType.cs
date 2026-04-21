using Timemula.Domain.Abstracts;

namespace Timemula.Domain.Entities;

public class SalaryType : IAuditEntity
{
    public int Id { get; set; }
    public string SalaryTypeName {get; set;}
    public bool IsActive {get; set;}
    public Company Company  {get; set;}
    public ICollection<Staff> Staffs { get; set; }  = new HashSet<Staff>();
}