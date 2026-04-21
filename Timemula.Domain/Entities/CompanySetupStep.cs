using Timemula.Domain.Abstracts;

namespace Timemula.Domain.Entities;

public class CompanySetupStep : IAuditEntity
{
    public long Id { get; set; }
    public bool? Step1 { get; set; } = false;
    public bool? Step2 { get; set; } = false;
    public bool? Step3 { get; set; } = false;
    public bool? Step4 { get; set; } = false;
    public bool? Step5 { get; set; } = false;
    public bool? Step6 { get; set; } = false;
    public bool? Step7 { get; set; } = false;
    public bool? Step8 { get; set; } = false;
    public bool? Step9 { get; set; } = false;

    public Company Company { get; set; }

    public void UpdateStep(int step)
    {
        if (step < 1 || step > 9)
        {
            throw new ArgumentOutOfRangeException(nameof(step), "Step number must be between 1 and 9.");
        }

        typeof(CompanySetupStep).GetProperty($"Step{step}")?.SetValue(this, true);
    }
}
