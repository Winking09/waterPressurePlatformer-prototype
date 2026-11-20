using UnityEngine;

[System.Serializable]
public struct SoundEffects
{
    public string groupID;
    public bool loppingSFX;
    public AudioClip[] clips;
}
public class SoundLibrary : MonoBehaviour
{
    public SoundEffects[] soundEffect;
    public AudioClip GetClipFromName(string name)
    {
        foreach (var soundEffect in soundEffect)
        {
            if(soundEffect.groupID == name)
            {
                return soundEffect.clips[Random.Range(0, soundEffect.clips.Length)];
            }
        }
        return null;
    }
}
