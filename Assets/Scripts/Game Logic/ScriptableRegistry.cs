using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;


public abstract class SerializedScriptableObject : ScriptableObject
{
    public string ID;
}


[CreateAssetMenu]
public class ScriptableRegistry : ScriptableObject
{

    [Serializable]
    public struct PairRegistry
    {
        public string key;
        public SerializedScriptableObject scriptableObject;
    }

    public List<PairRegistry> registries = new List<PairRegistry>();

#if UNITY_EDITOR
    [ContextMenu("LoadAllScriptables")]
    public void LoadAllScriptables()
    {
        registries.Clear();


        string[] guids = AssetDatabase.FindAssets("t:SerializedScriptableObject");
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            SerializedScriptableObject so = AssetDatabase.LoadAssetAtPath<SerializedScriptableObject>(path);

            registries.Add(new PairRegistry { key = so.ID, scriptableObject = so });
        }

        EditorUtility.SetDirty(this);
        AssetDatabase.SaveAssetIfDirty(this);
        AssetDatabase.Refresh();
    }
#endif

    public SerializedScriptableObject FindScriptableObject(string id)
    {
        return registries.FirstOrDefault(x => x.key == id).scriptableObject;
    }
}
