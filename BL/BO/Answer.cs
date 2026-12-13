namespace BO;

public class Answer
{
    public int Id { get; init; }
    public int QuestionId { get; set; }          // לאיזו שאלה היא שייכת
    public string? AnswerContent { get; set; }   // תוכן התשובה
    public bool CorrectAns { get; set; }
    public override string ToString() => this.ToStringProperty();
}