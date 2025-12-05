using UnityEngine;

public class AudioPlay : MonoBehaviour
{
    AudioSource aud;
    void Start()
    {
        aud=GetComponent<AudioSource>();
    }

    void Update()
    {
        
    }

    public void play_sound()
    {
        aud.Play();
    }
}
