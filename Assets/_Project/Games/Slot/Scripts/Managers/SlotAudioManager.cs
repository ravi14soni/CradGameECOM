using UnityEngine;

public class SlotAudioManager : MonoBehaviour
{
    [SerializeField]
    internal AudioSource buttonClick, SpinSound, ReelStopSound, BGM, StartSpinSound, WinSound;

    internal void PlayButtonClickAudio()
    {
        buttonClick?.Play();
    }
    
    
}
