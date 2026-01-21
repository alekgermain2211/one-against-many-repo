using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameUI : MonoBehaviour
{
    [SerializeField] private GameObject reticle;
    [SerializeField] private GameObject player;
    [SerializeField] private Slider healthSlider;
    [SerializeField] private GameObject deathPanel;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private TextMeshProUGUI playerHealth;
    [SerializeField] private TextMeshProUGUI playerAttack;
    [SerializeField] private TextMeshProUGUI playerSpeed;
    private Entity playerEntity;
    public bool gameIsPaused;
    private Entity entity;

    private void Awake()
    {
        entity = player.GetComponent<Entity>();
        if (entity == null)
        {
            return;
        }
        entity.OnDamage += UpdateHealthValue;
    }


    void Start()
    {
        playerEntity = player.GetComponent<Entity>();
    }

    void Update()
    {
        PauseGame();
        PlayerStatsUpdate();
        AdjustedMousePosition.screenPosOffset();

        if (player == null)
        {
           deathPanel.SetActive(true);
        }
    }

    private void PlayerStatsUpdate()
    {
        playerHealth.text = "HEALTH: " + playerEntity.CurrentHealth;
        playerAttack.text = "ATTACK: " + playerEntity.Data.attack;
        playerSpeed.text = "SPEED: " + playerEntity.Data.speed;
    }

    private void UpdateHealthValue(float newValue)
    {
        healthSlider.value = newValue;
    }

    private void PauseGame()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            gameIsPaused = !gameIsPaused;
            pausePanel.SetActive(gameIsPaused);
        }
        if (!gameIsPaused)
        {
            Time.timeScale = 1;
        }
        if (gameIsPaused)
        {
            Time.timeScale = 0;
        }
    }
}
