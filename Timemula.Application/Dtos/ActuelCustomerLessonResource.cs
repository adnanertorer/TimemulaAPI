using System;
namespace Timemula.Application.Dtos;

public class ActuelCustomerLessonResource
{
    public long CustomerId { get; set; }
    public string CustomerName { get; set; }
    public string LessonName { get; set; }
    public string PackageName { get; set; }
    public DateTime StartAt { get; set; }
    public DateTime FinishAt { get; set; }
    public string Classroom { get; set; }
}