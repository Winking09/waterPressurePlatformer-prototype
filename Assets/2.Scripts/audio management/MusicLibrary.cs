using UnityEngine;
 
[System.Serializable]
public struct MusicTrack
{
    public string trackName;
    public float loopStartTime;
    public AudioClip clip;
}
 
public class MusicLibrary : MonoBehaviour
{
    public MusicTrack[] tracks;
 
    public AudioClip GetClipFromName(string trackName)
    {
        foreach (var track in tracks)
        {
            if (track.trackName == trackName)
            {
                return track.clip;
            }
        }
        Debug.LogError("Couldn't find the track :/");
        return null;
    }
}
 