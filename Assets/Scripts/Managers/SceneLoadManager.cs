using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SceneLoadManager : MonoBehaviour
{
    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }
    private void Start()
    {
        if (!string.IsNullOrEmpty(GameManager.Instance.pendingLoadSlot))
        {
            GameManager.Instance.Load(GameManager.Instance.pendingLoadSlot);
            GameManager.Instance.pendingLoadSlot = null;
        }
        else if (GameManager.Instance.startNewGame)
        {
            GameManager.Instance.startNewGame = false;
        }
    }
}


