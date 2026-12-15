using System;
using System.Collections.Generic;
using System.Text;

namespace c_advanced_session01
{
    public class Pair <TKey, TValue>
    {

        public TKey Key { get; set; }
        public TValue Value { get; set; }

        public Pair(TKey key, TValue value)
        {
            Key = key;
            Value = value;
        }

        public static void Swap<T> (ref T a , ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
        }

    }
}
