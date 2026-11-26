using UnityEngine;

[System.Serializable]
public struct SoundEffects
{
    public string groupID;
    public bool loppingSFX;
    public float volume;
    public AudioClip[] clips;
}
public class SoundLibrary : MonoBehaviour
{
    public SoundEffects[] soundEffect;
    public SoundEffects? GetSoundEffectFromName(string name)
    {
        foreach (var effect in soundEffect)
        {
            if(effect.groupID == name)
            {
                return effect;
            }
        }
        return null;
    }
}
