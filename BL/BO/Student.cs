namespace BO;

public class Student
{
    public int Id { get; init; }
    public string Name { get; set; } = "";
    public int TestId { get; set; }
    public int Score { get; set; }
    public List<QuestionForStudent> Questions { get; set; } = new();
    public override string ToString() => this.ToStringProperty();
}