

using CourseApplication.Controller;
using Service.Services.Helpers.Constants;
using Service.Services.Helpers.Enums;

GroupController groupcontroller  = new GroupController();

while (true)
{
    Menues();

    Operation: string operationstr = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(operationstr))
    {
        Console.WriteLine(ValidationMessages.Required);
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
            default:
                Console.WriteLine("please, enter right operation:");
                break;
        }

    }
    else
    {
        Console.WriteLine(ValidationMessages.FormatWrong);
        goto Operation;
    }
}

void Menues()
{
    Console.WriteLine("Select one operation: 1 - CreateGroup, 2 - FindById, 3 - Delete, 4 - GetAll, 5 - GetAllGroupsByRoom");
}