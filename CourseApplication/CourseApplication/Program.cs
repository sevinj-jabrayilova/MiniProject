

using CourseApplication.Controller;
using Service.Services.Helpers.Constants;
using Service.Services.Helpers.Enums;

GroupController groupcontroller  = new GroupController();

while (true)
{
    Menues();

    Operation: string operationstr = Console.ReadLine();

    if(int.TryParse(operationstr, out int operation))
    {
        switch (operation) 
        {
            case (int)Operations.CreateDatas:
                groupcontroller.Create();
                break;
            case (int)Operations.GetDatasById:
                groupcontroller.GetById();
                break;
            default:
                Console.WriteLine("Enter right operation:");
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
    Console.WriteLine("Select one operation: 1 - creategroup, 2 - findById");
}