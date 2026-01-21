using System.Collections;
using System.Collections.Generic;
#if UNITY_EDITOR
using UnityEditor.Experimental.Licensing;
#endif
using UnityEngine;

public static class SaveManager
{
    public struct LoadResult<T>
    {
        public enum EStatus
        {
            NONE,
            SUCCESS,
            ERROR
        }
        public T loadedObject;
        public EStatus status;
        public System.Exception exception;
    }
    private static string FolderPath => System.IO.Path.Combine(Application.persistentDataPath, "Saves");

    private static string Extension => ".save";

    public static bool Save<T>(T obj, string fileName)
    {
        try
        {
            string filePath = System.IO.Path.Combine(FolderPath, fileName + Extension);

            if (!System.IO.Directory.Exists(FolderPath))
            {
                System.IO.Directory.CreateDirectory(FolderPath);
            }

            string jsonData = JsonUtility.ToJson(obj);

            System.IO.File.WriteAllText(filePath, jsonData);
            return true;

        }
        catch (System.Exception e)
        {
            Debug.LogException(e);
            return false;
        }

    }

    public static LoadResult<T> Load<T>(string fileName)
    {
        try
        {
            string filePath = System.IO.Path.Combine(FolderPath, fileName + Extension);

            if (!System.IO.File.Exists(filePath))
                {
                    return new LoadResult<T>()
                {
                    exception = new System.Exception("File doesn't exist"),
                    status = LoadResult<T>.EStatus.ERROR,
                    loadedObject = default(T),

                };
            }

            string jsonData = System.IO.File.ReadAllText(filePath);
            T loadedObj = JsonUtility.FromJson<T>(jsonData);

            return new LoadResult<T>
            {
                exception = null,
                loadedObject = loadedObj,
                status = LoadResult<T>.EStatus.SUCCESS,
            };

        }
        catch (System.Exception e)
        {
            Debug.LogException(e);
            return new LoadResult<T>
            {
                exception = e,
                status = LoadResult<T>.EStatus.ERROR,
                loadedObject = default(T),
            };
        }
    }
}
