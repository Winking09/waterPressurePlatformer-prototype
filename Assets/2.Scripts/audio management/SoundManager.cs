using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;
    [SerializeField] private SoundLibrary sfxLibrary;
    [SerializeField] private AudioSource sfxAudSource2D;

    // Tracks all active 3D looping AudioSources grouped by their soundName
    private readonly Dictionary<string, List<AudioSource>> active3DLoops = new();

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

    // --- 2D SOUNDS (Menus / UI One-Shots Only) ---
    public void PlaySound2D(string soundName)
    {
        if (sfxLibrary == null || sfxAudSource2D == null) return;

        SoundEffects? effect = sfxLibrary.GetSoundEffectFromName(soundName);
        if (effect == null || effect.Value.clips == null || effect.Value.clips.Length == 0) return;

        AudioClip clip = effect.Value.clips[Random.Range(0, effect.Value.clips.Length)];
        if (clip != null)
        {
            sfxAudSource2D.PlayOneShot(clip);
        }
    }

    // --- 3D SOUNDS --- Includes loopin' sfxs!
    public AudioSource PlaySound3D(string soundName, Vector3 pos) // play at a specific location
    {
        return Create3DSound(soundName, pos, null);
    }

    public AudioSource PlaySound3D(string soundName, GameObject targetObject) // follow a game object
    {
        Vector3 spawnPos = targetObject != null ? targetObject.transform.position : Vector3.zero;
        return Create3DSound(soundName, spawnPos, targetObject != null ? targetObject.transform : null);
    }

    private AudioSource Create3DSound(string soundName, Vector3 pos, Transform parentToFollow)
    {// i actually don't know what this does tbh... i think it works.
        if (sfxLibrary == null) return null;

        SoundEffects? effect = sfxLibrary.GetSoundEffectFromName(soundName);
        if (effect == null || effect.Value.clips == null || effect.Value.clips.Length == 0) return null;

        AudioClip clip = effect.Value.clips[Random.Range(0, effect.Value.clips.Length)];
        if (clip == null) return null;

        // Create the temporary 3D AudioSource for both looping and one-shot sounds
        GameObject tempGO = new((effect.Value.loppingSFX ? "Looping3DSound_" : "OneShot3DSound_") + soundName);
        tempGO.transform.position = pos;
        tempGO.tag = "AudioSource";

        if (parentToFollow != null)
        {
            tempGO.transform.SetParent(parentToFollow);
        }

        AudioSource aSource = tempGO.AddComponent<AudioSource>();
        aSource.clip = clip;
        aSource.volume = effect.Value.volume;
        aSource.spatialBlend = 1.0f;

        if (effect.Value.loppingSFX)
        {
            aSource.loop = true;
            aSource.Play();

            List<AudioSource> sourceList;
            if (!active3DLoops.TryGetValue(soundName, out sourceList))
            {
                sourceList = new List<AudioSource>();
                active3DLoops.Add(soundName, sourceList);
            }

            sourceList.Add(aSource);
            return aSource;
        }
        else
        {
            aSource.loop = false;
            aSource.Play();

            // Automatically destroy the GameObject once the one-shot clip finishes playing
            Destroy(tempGO, clip.length);
            return null;
        }
    }
    // Fade out all active 3D loops matching the given soundName
    public void FadeOutLooping3D(string soundName, float fadeDuration = 1.0f)
    {
        List<AudioSource> sources;
        if (active3DLoops.TryGetValue(soundName, out sources))
        {
            active3DLoops.Remove(soundName);

            foreach (AudioSource source in sources)
            {
                if (source != null)
                {
                    StartCoroutine(FadeOutAndDestroyRoutine(source, fadeDuration));
                }
            }
        }
    }

    // Fade out ALL active 3D loops regardless of name
    public void FadeOutAllLoops3D(float fadeDuration = 1.0f)
    {
        List<string> activeSoundNames = new();

        foreach (string soundName in activeSoundNames)
        {
            FadeOutLooping3D(soundName, fadeDuration);
        }
    }

    // --- FADE COROUTINE ---
    private IEnumerator FadeOutAndDestroyRoutine(AudioSource source, float duration)
    {
        float startVolume = source.volume;
        float timer = 0f;

        if (duration <= 0f)
        {
            source.Stop();
            Destroy(source.gameObject);
            yield break;
        }

        while (timer < duration)
        {
            if (source == null) yield break;

            timer += Time.deltaTime;
            source.volume = Mathf.Lerp(startVolume, 0f, timer / duration);
            yield return null;
        }

        if (source != null)
        {
            source.Stop();
            Destroy(source.gameObject);
        }
    }
}
