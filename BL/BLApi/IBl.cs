namespace BlApi;

public interface IBl
{
    IQuestion Question { get; }
    ITest Test { get; }
    IStudent Student { get; }
}