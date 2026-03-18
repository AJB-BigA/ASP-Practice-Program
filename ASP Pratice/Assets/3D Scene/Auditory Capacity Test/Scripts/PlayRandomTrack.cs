using UnityEngine;

public class PlayRandomTrack : MonoBehaviour
{
    public AudioClip[] tracks;
    AudioSource source;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        source = GetComponent<AudioSource>();
        RandomTrack();
    }

    // Update is called once per frame
    public void RandomTrack()
    {
        AudioClip clip = tracks[Random.Range(1, tracks.Length)];
        source.clip = clip;
        source.Play();
    }
}
