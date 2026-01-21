using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class Extensions
{
    public static T Random<T>(this IEnumerable<T> collection)
    {
        if (collection == null)
        {
            return default(T);
        }

        int count = collection.Count();
        if(count == 0)
        {
            return default(T);
        }
        
        return collection.ElementAt(UnityEngine.Random.Range(0, collection.Count()));

    }


}
