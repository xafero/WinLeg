using System;
using System.Collections;
using System.Collections.Generic;
using Jurassic;
using Jurassic.Library;

namespace WinLeg.Core
{
    public static class JavaScript
    {
        public static ArrayInstance ToArray<T>(this ScriptEngine engine, ICollection<T> coll, Func<T, IDictionary> f)
        {
            var items = new object[coll.Count];
            var i = 0;
            foreach (var entry in coll)
            {
                var item = engine.Object.Construct();
                var dict = f(entry);
                foreach (var key in dict.Keys)
                {
                    var val = dict[key];
                    item[key] = val;
                }
                items[i++] = item;
            }
            return engine.Array.New(items);
        }
    }
}