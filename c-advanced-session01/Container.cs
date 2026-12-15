using System;
using System.Collections.Generic;
using System.Text;

namespace c_advanced_session01
{
    public class Container <T>
    {
        private List<T> values = new List<T>();
        public void Add (T value)
        {
            values.Add(value);
        }

        public T Get(int index)
        {
            return values[index];
        }
    }
}
