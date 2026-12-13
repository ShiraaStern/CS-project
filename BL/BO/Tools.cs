using System.Collections;

namespace BO;

internal static class Tools
{
    // הדפסה: עוברת על כל התכונות של האובייקט
    public static string ToStringProperty<T>(this T obj)
    {
        if (obj == null) return "";

        return string.Join("\n", obj.GetType().GetProperties().Select(p =>
        {
            object? value = p.GetValue(obj);

            // אם זו רשימה, מדפיסים את כל האיברים שלה
            if (value is IEnumerable list && value is not string)
                return $"{p.Name}:\n{string.Join("\n", list.Cast<object>())}";

            return $"{p.Name}: {value}";
        }));
    }

    // Test
    public static BO.Test ToBO(this DO.Test t) => new()
    {
        Id = t.Id,
        Subject = (BO.Subjects)t.Subject,
        Date = t.Date,
        NumQuestion = t.NumQuestion
    };

    public static DO.Test ToDO(this BO.Test t) =>
        new(t.Id, (DO.Subjects)t.Subject, t.Date, t.NumQuestion);

    // Student
    public static BO.Student ToBO(this DO.Student s) => new()
    {
        Id = s.Id,
        Name = s.Name,
        TestId = s.TestId,
        Score = s.Score
    };

    public static DO.Student ToDO(this BO.Student s) =>
        new(s.Id, s.Name, s.TestId, s.Score);

    // Question (את רשימת התשובות נמלא במימוש)
    public static BO.Question ToBO(this DO.Question q) => new()
    {
        Id = q.Id,
        Subject = (BO.Subjects)q.Subject,
        Content = q.Content,
        Correct = q.Correct
    };

    public static DO.Question ToDO(this BO.Question q) =>
        new(q.Id, (DO.Subjects)q.Subject, q.Content, q.Correct);

    // Answer (correctId = מזהה התשובה הנכונה של השאלה)
    public static BO.Answer ToBO(this DO.Answer a, int correctId) => new()
    {
        Id = a.Id,
        QuestionId = a.QuestionId,
        AnswerContent = a.AnswerContent,
        CorrectAns = a.Id == correctId
    };

    public static DO.Answer ToDO(this BO.Answer a) =>
        new(a.Id, a.QuestionId, a.AnswerContent);
}