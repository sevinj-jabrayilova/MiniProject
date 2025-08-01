using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Services.Helpers.Enums
{
    public enum Operations
    {
        CreateDatas = 1,
        GetDatasById,
        DleteDatasById,
        GetAllDatas,
        GetAllDatasByRoom,
        GetAllDatasByTeacher,
        CreateStudents,
        GetAllStudents,
        DeleteStudent,
        SearchStudentsByNameOrSurname,
        GetStudentsByGroupName,
        GetStudentsByGroupId,
        UpdateGroups,
        UpdateStudents
    }
}
