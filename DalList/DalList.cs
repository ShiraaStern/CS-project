using DalApi;
namespace Dal;

internal sealed class DalList : IDal
{
    public IStudent Student => new StudentImplementation();
    public ITest Test => new TestImplementation();
    public IQuestion Question => new QuestionImplementation();
    public IAnswer Answer => new AnswerImplementation();
    public IQuestionForStudent QuestionForStudent => new QuestionForStudentImplementation();

    private static readonly DalList instance= new DalList();
    public static DalList Instance { get; } = instance;
    private DalList() { }
}