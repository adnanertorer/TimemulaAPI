using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Xunit;

namespace Timemula.Tests.Architecture;

public class WebApiDependencyTests
{
    private static readonly HashSet<string> AllowedControllerDependencies =
    [
        "ActualCustomerLessonController.cs",
        "CashBoxTransactionController.cs",
        "CustomerLessonController.cs",
        "CustomerLessonTempController.cs",
        "EducatorLessonCostController.cs",
        "LessonController.cs"
    ];

    [Fact]
    public void Controllers_ShouldNotAddNewDirectDomainDependencies()
    {
        var controllerDirectory = Path.Combine(FindRepositoryRoot(), "Timemula.WebApi", "Controllers");

        var offenders = Directory
            .EnumerateFiles(controllerDirectory, "*.cs")
            .Select(path => new
            {
                FileName = Path.GetFileName(path),
                HasDomainDependency = File.ReadAllLines(path).Any(line =>
                    line.Contains("using Timemula.Domain.Entities", StringComparison.Ordinal) ||
                    line.Contains("using Timemula.Domain.BusinessDtos", StringComparison.Ordinal) ||
                    line.Contains("using Timemula.Domain.BusinessResults", StringComparison.Ordinal) ||
                    line.Contains("using Timemula.Domain.Wrappers", StringComparison.Ordinal) ||
                    line.Contains("Timemula.Domain.", StringComparison.Ordinal))
            })
            .Where(item => item.HasDomainDependency)
            .Select(item => item.FileName)
            .OrderBy(name => name)
            .ToArray();

        Assert.Equal(AllowedControllerDependencies.OrderBy(name => name), offenders);
    }

    private static string FindRepositoryRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);

        while (directory is not null)
        {
            if (Directory.Exists(Path.Combine(directory.FullName, "Timemula.WebApi")) &&
                Directory.Exists(Path.Combine(directory.FullName, "Timemula.Tests")))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        throw new DirectoryNotFoundException("Repository root could not be located from test output path.");
    }
}
