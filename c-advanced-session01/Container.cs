using System;
using System.Collections.Generic;
using System.Text;

namespace c_advanced_session01
{
    public class Container<T>
    {
        private List<T> values = new List<T>();
        public void Add(T value)
        {
            values.Add(value);
        }

        public T Get(int index)
        {
            return values[index];
        }

        

        public T FindMax()
        {
            if (values.Count == 0)
                throw new InvalidOperationException("Container is empty");

            Comparer<T> comparer = Comparer<T>.Default;
            T max = values[0];
            foreach (T value in values)
            {
                if(comparer.Compare(value,max)>0)
                {
                    max = value;
                }
            }
            return max;
        }
    }
}

