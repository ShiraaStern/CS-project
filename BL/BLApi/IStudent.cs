namespace BlApi;

public interface IStudent
{
    int Create(BO.Student item);
    BO.Student? Read(int id, int testId);
    BO.Student? Read(Func<BO.Student, bool> filter);
    List<BO.Student?> ReadAll(Func<BO.Student, bool>? filter = null);
    void Update(BO.Student item);
    void Delete(int id, int testId);

    List<BO.Test> GetTestsForStudent(int studentId);
    List<BO.Question> StartTest(BO.Student student);
    int CheckTest(BO.Student student);
}