using Xunit;

public class ProgressCalculatorTests
{
    [Theory]
    [InlineData(0.0, 0)]
    [InlineData(0.5, 15)]
    [InlineData(1.0, 30)]
    public void RenderUsesExpectedBar(double progress, int filled)
    {
        var output = ProgressCalculator.Render(progress, DateTimeOffset.UnixEpoch);
        Assert.Equal(filled, output.Count(c => c == '█'));
        Assert.Equal(30 - filled, output.Count(c => c == '▁'));
    }

    [Fact]
    public void UpdateReadmePreservesContentOutsideMarkers()
    {
        var result = ProgressCalculator.UpdateReadme("before\n<!-- PROGRESS:START -->\nold\n<!-- PROGRESS:END -->\nafter\n", "new");
        Assert.Contains("before\n", result);
        Assert.Contains("\nafter\n", result);
        Assert.Contains("\nnew\n", result);
    }
}
