using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimAudio : MonoBehaviour
{
    public void PlaySound(ESound sound)
    {
        AudioSystem.GetInstance().PlaySound(sound, transform.position);
    }
}
