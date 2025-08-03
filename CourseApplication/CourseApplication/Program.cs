

using CourseApplication.Controller;
using Service.Services.Helpers.Constants;
using Service.Services.Helpers.Enums;

GroupController groupcontroller  = new GroupController();
StudentController studentcontroller = new StudentController();

while (true)
{
    Menues();

    Operation: string operationstr = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(operationstr))
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(ValidationMessages.Required);
        Console.ResetColor();
    }

    else if(int.TryParse(operationstr, out int operation))
    {
        switch (operation) 
        {
            case (int)Operations.CreateDatas:
                groupcontroller.Create();
                break;
            case (int)Operations.GetDatasById:
                groupcontroller.GetById();
                break;
            case (int)Operations.DleteDatasById:
                groupcontroller.Delete();
                break;
            case (int)Operations.GetAllDatas:
                groupcontroller.GetAll();
                break;
            case (int)Operations.GetAllDatasByRoom:
                groupcontroller.GetAllGroupsByRoom();
                break;
            case (int)Operations.GetAllDatasByTeacher:
                groupcontroller.GetAllGroupsByTeacher();
                break;
            case (int)Operations.CreateStudents:
                studentcontroller.CreateStudent();
                break;
            case (int)Operations.GetAllStudents:
                studentcontroller.GetAllStudents();
                break;
            case (int)Operations.DeleteStudent:
                studentcontroller.DeleteStudent();
                break;
            case (int)Operations.SearchStudentsByNameOrSurname:
                studentcontroller.GetStudentsByNameOrSurname();
                break;
            case (int)Operations.GetStudentsByGroupName:
                studentcontroller.GetStudentsByGroupName();
                break;
            case (int)Operations.GetStudentsByGroupId:
                studentcontroller.GetStudentsByGroupId();
                break;
            case (int)Operations.UpdateGroups:
                groupcontroller.Update();
                break;
            case (int)Operations.UpdateStudents:
                studentcontroller.UpdateStudent();
                break;
            default:
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("please, enter right operation:");
                Console.ResetColor();
                break;
        }

    }
    else
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(ValidationMessages.FormatWrong);
        Console.ResetColor();
        goto Operation;
    }
}

void Menues()
{
    Console.ForegroundColor = ConsoleColor.Yellow;

    Console.WriteLine("------------------------------------------------------------------------------------------------------------");
    Console.WriteLine("| Selecet one group operation:                                                                             |");
    Console.WriteLine("| 1 - CreateGroup, 2 - FindById, 3 - Delete, 4 - GetAll, 5 - GetAllGroupsByRoom, 6 - GetAllGroupsByTeacher |");
    Console.WriteLine("| 13 - Update groups                                                                                       |");
    Console.WriteLine("------------------------------------------------------------------------------------------------------------");
    Console.WriteLine("| Select one Student operation:                                                                            |");
    Console.WriteLine("| 7 - Create students, 8 - GetAllStudents, 9 - DeleteStudent, 10 - SearchStudentsByNameOrSurname,          |");
    Console.WriteLine("| 11 - GetStudentsByGroupName, 12 - GetStudentsByGroupId, 14 - update students                             |");
    Console.WriteLine("------------------------------------------------------------------------------------------------------------");


    Console.ResetColor();
}