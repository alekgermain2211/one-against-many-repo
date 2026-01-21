using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ESound
{
    GAME_MUSIC,
    MENU_MUSIC,
    WALK,
    MELEE_ATTACK,
    PROJECTILE_ATTACK,
    PLAYER_DAMAGE,
    ENEMY_DAMAGE,
    ON_GAME_START_CLICKED,
    ON_BUTTON_CLICKED,
    ON_SLAYER_ATTACK,
    ON_SLAYER_DEATH,
    ON_MUSH_ATTACK,
    ON_MUSH_DEATH,
    ON_SPIDER_ATTACK,
    ON_SPIDER_DEATH,
    ON_GIANT_ATTACK,
    ON_GIANT_DEATH,
    ON_GIANT_SPAWN,
    ON_ITEM_PICKUP

}
[System.Serializable]     
public struct SoundConfig
{
    public ESound key;
    public AudioClip clip;
}
public class AudioSystem : MonoBehaviour    
{
    private static AudioSystem m_Instance;

    private Dictionary<ESound, AudioClip> m_Sounds;

    [SerializeField] AudioPool m_AudioPool;
    [SerializeField] private List<SoundConfig> m_SoundList;

    private void Awake()
    {
        if (m_Instance == null)
        {
            m_Instance = this;
            DontDestroyOnLoad(gameObject);

            m_Sounds = new Dictionary<ESound, AudioClip>();

            foreach (SoundConfig config in m_SoundList)
            {
                m_Sounds.Add(config.key, config.clip);
            }
        }
        else { Destroy(gameObject); }
    }

    public static AudioSystem GetInstance()
    {
        return m_Instance;
    }

    public void PlaySound(ESound key, Vector3 position)
    {
        AudioClip clip = m_Sounds[key];
        AudioSource source = m_AudioPool.GetAvailableSource();

        source.clip = clip;
        source.transform.position = position;
        source.Play();
    }

    public void StopSound(ESound key, Vector3 position)
    {
        AudioClip clip = m_Sounds[key];
        AudioSource source = m_AudioPool.GetAvailableSource();

        source.clip = clip;
        source.transform.position = position;
        source.Stop();
    }
}
