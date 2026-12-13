using DO;
using DalApi;
using Tools;
using System.Reflection;

namespace Dal;

internal class StudentImplementation : IStudent
{
    public int GetCode(int id, int testId)
    {
        return (id % 10000) * 1000 + testId;
    }
    public int Create(Student item)
    {
        string project = MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!;
        string func = MethodBase.GetCurrentMethod()!.Name;

        LogManager.WriteLog(project, func, $"Start, id = {item.Id}");

        int code = GetCode(item.Id, item.TestId);

        if (DataSource.Students.Any(s => s?.Code == code))
        {
            LogManager.WriteLog(project, func, $"Student with code {code} already exists");
            throw new DalAlreadyExistsException($"Student with code {code} already exists.");
        }
        DataSource.Students.Add(item with { Code = code });

        LogManager.WriteLog(project, func, $"End, student created with code {code}");

        return code;

    }

    public void Delete(int id)
    {
        string project = MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!;
        string func = MethodBase.GetCurrentMethod()!.Name;

        LogManager.WriteLog(project, func, $"Start, id = {id}");

        Student? existing = Read(id);

        if (existing == null)
        {
            LogManager.WriteLog(project, func, $"Student with id {id} does not exist");
            throw new DalDoesNotExistException($"Student with id {id} does not exist.");
        }

        DataSource.Students.Remove(existing);

        LogManager.WriteLog(project, func, $"End, student {id} deleted");
    }

    public Student? Read(int id)
    {
        string project = MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!;
        string func = MethodBase.GetCurrentMethod()!.Name;

        LogManager.WriteLog(project, func, $"Start, id = {id}");

        Student? result = DataSource.Students.FirstOrDefault(s => s?.Code == id);

        if (result == null)
            LogManager.WriteLog(project, func, $"Student with id {id} was not found");

        LogManager.WriteLog(project, func, "End");

        return result;
    }

    public List<Student?> ReadAll(Func<Student, bool>? filter = null)
    {
        string project = MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!;
        string func = MethodBase.GetCurrentMethod()!.Name;

        LogManager.WriteLog(project, func, "Start");

        List<Student?> result = filter == null
       ? DataSource.Students.Select(item => item).ToList()
       : DataSource.Students.Where(item => item != null && filter(item)).ToList();

        LogManager.WriteLog(project, func, $"End, {result.Count} items returned");

        return result;
    }

    public Student? Read(Func<Student, bool> filter)
    {
        return DataSource.Students.FirstOrDefault(filter);
    }

    

public void Update(Student item)
    {
        string project = MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!;
        string func = MethodBase.GetCurrentMethod()!.Name;

        int code = GetCode(item.Id, item.TestId);

        LogManager.WriteLog(project, func, $"Start, code = {code}");

        Student? existing = Read(code);

        if (existing == null)
        {
            LogManager.WriteLog(project, func, $"Student with code {code} does not exist");
            throw new DalDoesNotExistException($"Student with code {code} does not exist.");
        }

        DataSource.Students.Remove(existing);
        DataSource.Students.Add(item with { Code = code });

        LogManager.WriteLog(project, func, $"End, student {code} updated");
    }
    }