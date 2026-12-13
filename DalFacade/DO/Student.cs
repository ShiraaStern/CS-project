namespace DO;

public record Student
(
    int Id,
    string Name,
    int TestId,
    int Score,
    int Code = 0
)
{
    public Student() : this(0, "", 0, 0)
    {
    }
}