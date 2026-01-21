using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeathPanelButtons : MonoBehaviour
{
    [SerializeField] private GameObject fadeOutToMenu;
    [SerializeField] private GameObject fadeOutWaveLoad;
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private GameObject pausePanel;
    private WaveManager waveManager;
    private GameUI gameUI;


    public void Start()
    {
        waveManager = GameObject.FindObjectOfType<WaveManager>();
        gameUI = GameObject.FindObjectOfType<GameUI>();
    }

    public void OnBackToMenuButtonClicked()
    {
        gameUI.gameIsPaused = false;
        pausePanel.SetActive(false);
        fadeOutToMenu.SetActive(true);
    }

    public void OnSave1ButtonClicked()
    {
        GameManager.Instance.Save("Save1");
    }
    public void OnSave2ButtonClicked()
    {
        GameManager.Instance.Save("Save2");
    }
    public void OnSave3ButtonClicked()
    {
        GameManager.Instance.Save("Save3");
    }
    public void OnLoad1ButtonClicked()
    {
        GameManager.Instance.Load("Save1");
    }
    public void OnLoad2ButtonClicked()
    {
        GameManager.Instance.Load("Save2");
    }
    public void OnLoad3ButtonClicked()
    {
        GameManager.Instance.Load("Save3");
    }
    public void OnContinueButtonClicked()
    {
        waveManager.isVictorious = false;
        victoryPanel.SetActive(false); 
    }
}
