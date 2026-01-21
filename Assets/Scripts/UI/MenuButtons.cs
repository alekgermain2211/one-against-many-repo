using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.IO;
using TMPro;

public class MenuButtons : MonoBehaviour
{
    [SerializeField] private GameObject mainMenuButtonsGroup;
    [SerializeField] private GameObject loadButtonsGroup;
    [SerializeField] private GameObject fadeObject;
    [SerializeField] private ColorBlock slot1;
    [SerializeField] private GameObject slot1Sprite;
    [SerializeField] private GameObject slot2Sprite;
    [SerializeField] private GameObject slot3Sprite;

    private void Start()
    {
        string savePath1 = Path.Combine(Application.persistentDataPath, "Saves", "Save1.save");
        string savePath2 = Path.Combine(Application.persistentDataPath, "Saves", "Save2.save");
        string savePath3 = Path.Combine(Application.persistentDataPath, "Saves", "Save3.save");

        slot1Sprite.SetActive(File.Exists(savePath1));
        slot2Sprite.SetActive(File.Exists(savePath2));
        slot3Sprite.SetActive(File.Exists(savePath3));
    }


    public void OnNewGameClicked()
    {
        StartGameSound();
        fadeObject.SetActive(true);
    }
    public void OnLoadGameClicked()
    {
        ClickSound();
        mainMenuButtonsGroup.SetActive(false);
        loadButtonsGroup.SetActive(true);
    }
    public void OnQuitGameClicked()
    {
        ClickSound();
        Application.Quit();
    }

    public void OnBackButtonClicked()
    {
        ClickSound();
        mainMenuButtonsGroup.SetActive(true);
        loadButtonsGroup.SetActive(false);
    }
    private void StartGameSound()
    {
        AudioSystem.GetInstance().PlaySound(ESound.ON_GAME_START_CLICKED, transform.position);
    }
    private void ClickSound()
    {
        AudioSystem.GetInstance().PlaySound(ESound.ON_BUTTON_CLICKED, transform.position);
    }

    public void OnNewGameSlot1Clicked()
    {
        ClickSound();
        GameManager.Instance.pendingLoadSlot = null;
        GameManager.Instance.startNewGame = true;
        GameManager.Instance.pendingLoadSlot = "Save1";
        fadeObject.SetActive(true);
    }
    public void OnNewGameSlot2Clicked()
    {
        ClickSound();
        GameManager.Instance.pendingLoadSlot = null;
        GameManager.Instance.startNewGame = true;
        GameManager.Instance.pendingLoadSlot = "Save2";
        fadeObject.SetActive(true);
    }
    public void OnNewGameSlot3Clicked()
    {
        ClickSound();
        GameManager.Instance.pendingLoadSlot = null;
        GameManager.Instance.startNewGame = true;
        GameManager.Instance.pendingLoadSlot = "Save3";
        fadeObject.SetActive(true);
    }

    public void OnDeleteSave1()
    {
        ClickSound();
        GameManager.Instance.DeleteSave("Save1");
        slot1Sprite.SetActive(false);
    }
    public void OnDeleteSave2()
    {
        ClickSound();
        GameManager.Instance.DeleteSave("Save2");
        slot2Sprite.SetActive(false);
    }
    public void OnDeleteSave3()
    {
        ClickSound();
        GameManager.Instance.DeleteSave("Save3");
        slot3Sprite.SetActive(false);
    }
}
