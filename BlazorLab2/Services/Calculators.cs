namespace BlazorLab2.Services;

public class Calculators
{
    public Task<double> CalculateAsync(double a, double b) => Task.FromResult(a + b);
}
