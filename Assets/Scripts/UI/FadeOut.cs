using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FadeOut : MonoBehaviour
{
    [SerializeField] private Image fadeObject;
    [SerializeField] private float delay;
    [SerializeField] private float endValue;
    [SerializeField] private GameObject fadeSource;
    [SerializeField] private int sceneToLoad;
    private AudioSource fadeSourceVolume;
    private float timer = 0;
    private bool isChangingScene;
    void Start()
    {
        if (fadeSourceVolume != null)
        {
            fadeSourceVolume = fadeSource.GetComponent<AudioSource>();
        }
    }

    void Update()
    {
        if (!isChangingScene)
        {
            isChangingScene = true;
            StartCoroutine(ImageFadeOutLerp());
            AudioFadeOutLerp();
        }
    }

    private IEnumerator ImageFadeOutLerp()
    {
        Time.timeScale = 1;
        float timer = 0;
        float startValue = fadeObject.color.a;

        while (timer < delay)
        {
            float newAlpha = Mathf.Lerp(startValue, endValue, timer / delay);
            fadeObject.color = new Color(fadeObject.color.r, fadeObject.color.g, fadeObject.color.b, newAlpha);
            timer += Time.deltaTime;
            yield return null;
        }
        fadeObject.color = new Color(fadeObject.color.r, fadeObject.color.g, fadeObject.color.b, endValue);
        SceneManager.LoadScene(sceneToLoad);

    }
    private void AudioFadeOutLerp()
    {
        if (fadeSource != null)
        {
            float volumeStartValue = 1;
            float volumeEndValue = 0;
            timer += Time.deltaTime;
            if (timer < delay)
            {
                fadeSourceVolume.volume = Mathf.Lerp(volumeStartValue, volumeEndValue, timer / delay);
            }
        }
    }
}
