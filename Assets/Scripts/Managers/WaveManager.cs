using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    [SerializeField] GameObject[] itemPrefabs;
    [SerializeField] GameObject[] enemyPrefabs;
    [SerializeField] GameObject bossPrefab;
    [SerializeField] float spawnDelay;
    [SerializeField] float delayBetweenWaves;
    [SerializeField] private float timer = 0;

    [SerializeField] Vector2 spawnAreaMin;
    [SerializeField] Vector2 spawnAreaMax;
    [SerializeField] private GameObject timeUpText;
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private GameObject waveOneText;
    [SerializeField] private TextMeshProUGUI waveText;
    [SerializeField] private TextMeshProUGUI waveSmallText;
    [SerializeField] private GameObject waveObject;
    [SerializeField] private GameObject enemySpawner;
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private float bossAmount;
    [SerializeField] private float bossTimer;
    [SerializeField] private float itemsDuringBossAmount;
    [SerializeField] private float minSpawnDelay;

    private GameObject bossInstance;

    private bool isBossTime;
    public bool isVictorious;
    private bool firstSpawnOfWave;
    public float waveTimer = 30f;
    [SerializeField] private int waveCount;
    private Coroutine nextWaveDelay;

    private void OnEnable()
    {
        GameManager.Instance.OnSave += SaveWaveState;
        GameManager.Instance.OnLoad += LoadWaveState;
    }

    private void OnDisable()
    {
        GameManager.Instance.OnSave -= SaveWaveState;
        GameManager.Instance.OnLoad -= LoadWaveState;
    }

    private void Start()
    {
        StartCoroutine(WaveTextRoutine());

    }

    private void Update()
    {

        WaveTimer();
        waveSmallText.text = "Wave " + waveCount.ToString();

        if (!firstSpawnOfWave)
        {
            SpawnItems();
            SpawnEnemies();
            firstSpawnOfWave = true;
        }
        if (waveTimer > 0)
        {
            timer += Time.deltaTime;

            if (timer >= spawnDelay)
            {
                if (waveCount % 5 != 0 && !isBossTime)
                {
                    SpawnEnemies();
                }

                SpawnItems();
                timer = 0;
            }
        }
        else
        {
            if (nextWaveDelay == null)
            {
                nextWaveDelay = StartCoroutine(DelayBeforeNextWave());
            }
        }
    }

    public void SpawnEnemies()
    {
        if (waveCount % 5 != 0)
        {
            Vector2 enemyPosition = new Vector2(
                Random.Range(spawnAreaMin.x, spawnAreaMax.x),
                Random.Range(spawnAreaMin.y, spawnAreaMax.y)
            );

            if (enemyPrefabs.Length > 0)
            {
                for (int i = 0; i < 3; i++)
                {
                    int enemyIndex = Random.Range(0, enemyPrefabs.Length);
                    Instantiate(enemyPrefabs[enemyIndex], enemyPosition, Quaternion.identity);
                }
            }
        }
    }

    public void SpawnItems()
    {
        Vector2 itemPosition = new Vector2(
            Random.Range(spawnAreaMin.x, spawnAreaMax.x),
            Random.Range(spawnAreaMin.y, spawnAreaMax.y)
        );

        if (itemPrefabs.Length > 0)
        {
            int itemIndex = Random.Range(0, itemPrefabs.Length);
            Instantiate(itemPrefabs[itemIndex], itemPosition, Quaternion.identity);
        }
    }


    public void SpawnBoss()
    {
        Vector2 randomPosition = new Vector2(
            Random.Range(spawnAreaMin.x, spawnAreaMax.x),
            Random.Range(spawnAreaMin.y, spawnAreaMax.y)
        );

        for (int i = 0; i < bossAmount; i++)
        {
            bossInstance = Instantiate(bossPrefab, randomPosition, Quaternion.identity);

            if (AudioSystem.GetInstance() != null)
            {
                AudioSystem.GetInstance().PlaySound(ESound.ON_GIANT_SPAWN, bossInstance.transform.position);
            }
        }

        for (int i = 0; i < itemsDuringBossAmount; i++)
        {
            SpawnItems();
        }
    }

    private void WaveTimer()
    {
        if (waveTimer > 0)
        {
            waveTimer -= Time.deltaTime;
            timerText.text = "Time Left : " + Mathf.Ceil(waveTimer);
        }
        else
        {
            GameObject[] objects = GameObject.FindObjectsOfType<GameObject>();
            foreach (GameObject obj in objects)
            {
                if (obj.layer == 6)
                {
                    Destroy(obj);
                }
            }
            if (isBossTime)
            {
                isBossTime = false;
                VictoryPanel();
            }
        }
    }

    private IEnumerator DelayBeforeNextWave()
    {
        firstSpawnOfWave = false;
        waveCount++;
        timeUpText.SetActive(true);
        yield return new WaitForSeconds(3);
        timeUpText.SetActive(false);
        StartCoroutine(WaveTextRoutine());
        yield return new WaitForSeconds(delayBetweenWaves);
        SpawnItems();
        SpawnEnemies();
        waveTimer = 30;


        if (waveCount % 5 == 0 && waveCount > 0)
        {
            waveTimer = 60;
            isBossTime = true;
            StartCoroutine(BossSpawn());
            bossAmount++;
        }

        if (spawnDelay > minSpawnDelay)
        {
            spawnDelay -= 1;
        }

        nextWaveDelay = null;
    }

    private IEnumerator BossSpawn()
    {
        yield return new WaitForSeconds(0.5f);
        SpawnBoss();
    }

    private IEnumerator WaveTextRoutine()
    {
        waveObject.SetActive(true);
        waveText.text = "Wave " + waveCount.ToString();
        yield return new WaitForSeconds(2.5f);
        waveObject.SetActive(false);
    }

    public void SaveWaveState(GameSave save)
    {
        save.waveCount = waveCount;
        save.waveTimer = waveTimer;
        save.isBossTime = isBossTime;
        save.spawnDelay = spawnDelay;
        save.delayBetweenWaves = delayBetweenWaves;
        save.bossAmount = bossAmount;
    }

    public void LoadWaveState(GameSave save)
    {
        waveCount = save.waveCount;
        waveTimer = save.waveTimer;
        isBossTime = save.isBossTime;
        spawnDelay = save.spawnDelay;
        delayBetweenWaves = save.delayBetweenWaves;
        bossAmount = save.bossAmount;
    }

    public void VictoryPanel()
    {
        victoryPanel.SetActive(true);
        isVictorious = true;
    }
}
