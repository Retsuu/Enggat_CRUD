using Enggat_Crud.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Enggat_Crud.Interface
{
    public interface IStudentRepository
    {
        DataTable GetAll(string search = "");
        bool Add(Student s);
        bool Update(Student s);
        bool Delete(int id);
    }
}
