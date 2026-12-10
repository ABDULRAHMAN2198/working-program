using System;
using Xunit;

public class SmokeTests
{
    [Fact]
    public void ArithmeticStillWorks() => Assert.Equal(4, 2 + 2);

    [Fact]
    public void RunsOnWindows() => Assert.True(OperatingSystem.IsWindows(), "the runner must be Windows");
}
