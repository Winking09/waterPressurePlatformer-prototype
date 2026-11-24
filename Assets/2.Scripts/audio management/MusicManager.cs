using System.Collections;
using UnityEngine;
 
public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance;
    [SerializeField]
    private MusicLibrary musicLibrary;
    [SerializeField]
    private AudioSource musicSource;
    private Coroutine activeFadeCoroutine;
    private Coroutine loopCoroutine;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
            //DontDestroyOnLoad(gameObject);
        }
    }

    public void PlayMusic(string trackName, float fadeDuration = 0.5f)
    {
        AudioClip nextTrack = musicLibrary.GetClipFromName(trackName);
        if(nextTrack == null) return;

        if(activeFadeCoroutine != null) StopCoroutine(activeFadeCoroutine);
        if(loopCoroutine != null) StopCoroutine(loopCoroutine);

        activeFadeCoroutine = StartCoroutine(AnimateMusicCrossfade(nextTrack, fadeDuration));
    }

    public void StopMusic()
    {
        activeFadeCoroutine = StartCoroutine(AnimateMusicCrossfade(null, 0));
    }

    IEnumerator AnimateMusicCrossfade(AudioClip nextTrack, float fadeDuration = 0.5f)
    {
        float loopStart = 0;
        for(int i = 0; i < musicLibrary.tracks.Length; i++)
        { // used to check the library for if it includes a track
            if(musicLibrary.tracks[i].clip == nextTrack)
            { // looks for the track by comparing nextTrack to the arrays clips
                loopStart = musicLibrary.tracks[i].loopStartTime;
                Debug.Log(loopStart);
                break; 
            }
        }

        if (fadeDuration <= 0)
        {
            fadeDuration = 0.02f; // to avoid division by zero
        }

        float percent = 0;
        while (percent < 1)
        {
            percent += Time.deltaTime * 1 / fadeDuration;
            musicSource.volume = Mathf.Lerp(1f, 0, percent);
            yield return null;
        }

        musicSource.clip = nextTrack;
        musicSource.loop = true;
        musicSource.Play();

        loopCoroutine = StartCoroutine(MonitorLoop(nextTrack, loopStart));

        percent = 0;
        while (percent < 1)
        {
            percent += Time.deltaTime * 1 / fadeDuration;
            musicSource.volume = Mathf.Lerp(0, 1f, percent);
            yield return null;
        }
    }

    IEnumerator MonitorLoop(AudioClip track, float loopStart)
    {
        float previousTime = 0;
        while (musicSource.clip == track)
        {
            if (musicSource.time >= track.length - 0.05f || (previousTime > loopStart && musicSource.time < previousTime))
            {
                Debug.Log("Looping back");
                musicSource.time = loopStart;
            }
            previousTime = musicSource.time;
            yield return null;
        }
    }
}
 