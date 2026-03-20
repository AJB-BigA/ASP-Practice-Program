using UnityEngine;

public class PlayRandomTrack : MonoBehaviour
{
    public int dificulty;
    public AudioClip[] tracks;

    AudioClip clip;

    AudioClip clip2;

    AudioSource[] sources;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sources = GetComponents<AudioSource>();
        RandomTrack();
    }

    // Update is called once per frame
    public void RandomTrack()
    {
        switch (dificulty)
        {
            case 0:
            return;

            case 1:
            clip = tracks[0];
            break;

            case 2:
            clip = tracks[Random.Range(1, tracks.Length)];
            break;

            case 3:
            clip = tracks[Random.Range(1, tracks.Length)];
            clip2 = tracks[Random.Range(1, tracks.Length)];
            sources[0].clip = clip;
            sources[0].Play();
            sources[1].clip = clip2;
            sources[1].Play();
            return;

        }
        sources[0].clip = clip;
        sources[0].Play();
    }
}
