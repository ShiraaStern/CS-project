using DalApi;
using DO;
using System.Linq;
using System.Reflection;
using Tools;
namespace Dal;

internal class QuestionForStudentImplementation : IQuestionForStudent
{
    public int Create(QuestionForStudent item)
    {
        string project = MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!;
        string func = MethodBase.GetCurrentMethod()!.Name;
        LogManager.WriteLog(project, func, "Start");

        if (DataSource.QuestionForStudents.Any(s =>
                s?.StudentId == item.StudentId &&
                s?.TestId == item.TestId &&
                s?.QuestionId == item.QuestionId))
        {
            LogManager.WriteLog(project, func, "Item already exists");
            throw new DalAlreadyExistsException(
                $"QuestionForStudent with StudentId {item.StudentId}, TestId {item.TestId}, QuestionId {item.QuestionId} already exists.");
        }

        DataSource.QuestionForStudents.Add(item);

        LogManager.WriteLog(project, func, "End");
        return item.StudentId;
    }

    public QuestionForStudent? Read(int id)
    {

        string project = MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!;
        string func = MethodBase.GetCurrentMethod()!.Name;

        LogManager.WriteLog(project, func, "Start");


        QuestionForStudent? result = DataSource.QuestionForStudents.FirstOrDefault(s => s?.StudentId == id);

        if (result == null)
            LogManager.WriteLog(project, func, $"Item with id {id} was not found");

        LogManager.WriteLog(project, func, "End");
        return result;

    }

    public List<QuestionForStudent?> ReadAll(Func<QuestionForStudent, bool>? filter = null)
    {
        string project = MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!;
        string func = MethodBase.GetCurrentMethod()!.Name;
        LogManager.WriteLog(project, func, "Start");


        List<QuestionForStudent?> result = filter == null
          ? DataSource.QuestionForStudents.Select(item => item).ToList()
          : DataSource.QuestionForStudents.Where(item => item != null && filter(item)).ToList();

        LogManager.WriteLog(project, func, "End");
int x=0;
        return result;

    }

    public QuestionForStudent? Read(Func<QuestionForStudent, bool> filter)
    {
        return DataSource.QuestionForStudents.FirstOrDefault(filter);
    }

    public void Update(QuestionForStudent item)
    {
        string project = MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!;
        string func = MethodBase.GetCurrentMethod()!.Name;
        LogManager.WriteLog(project, func, "Start");

        QuestionForStudent? existing = DataSource.QuestionForStudents.FirstOrDefault(s =>
            s?.StudentId == item.StudentId &&
            s?.TestId == item.TestId &&
            s?.QuestionId == item.QuestionId);

        if (existing == null)
        {
            LogManager.WriteLog(project, func, "Item does not exist");

            throw new DalDoesNotExistException(
                $"QuestionForStudent with StudentId {item.StudentId}, TestId {item.TestId}, QuestionId {item.QuestionId} does not exist.");
        }

        DataSource.QuestionForStudents.Remove(existing);
        DataSource.QuestionForStudents.Add(item);
        LogManager.WriteLog(project, func, "End");

    }

    public void Delete(int id)
    {
        throw new DalDeletionImpossibleException("QuestionForStudent cannot be deleted");
    }
}
