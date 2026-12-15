using System;
using System.Collections.Generic;
using System.Text;

namespace c_advanced_session01
{
    internal interface IRepository <T>
    {
        void Add(T item);
        T GetById(int id);
        List<T> GetAll();
        void Delete(int id);
    }
}
