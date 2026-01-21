using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Singleton<T> : MonoBehaviour where T : Singleton<T>
{
    [Header("Singleton")]
    [SerializeField] private bool dontDestroyOnLoad = true;

    private static bool isClosed = true;
    public static bool IsClosed => isClosed; 

    private static T instance;
    public static T Instance
    {
        get
        {
            if (instance == null)
            {
                string fullname = typeof(T).ToString();
                string[] split = fullname.Split('.');
                string className = split[split.Length - 1];

                T singleton = Resources.Load<T>(className);
                if (singleton == null)
                {
                    singleton = new GameObject(className).AddComponent<T>();
                }
            }
            return instance;
        }
    }

    protected virtual void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        isClosed = false;
        instance = (T)this;
        if (dontDestroyOnLoad)
        {
            DontDestroyOnLoad(gameObject);
        }
    }

    private void OnDestroy()
    {
        if(instance == (T)this)
        {
            isClosed = true;
        }
    }
}
