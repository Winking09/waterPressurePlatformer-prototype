For the sound managers uses:

SoundManager.Instance.PlaySound2D("One shot name") // plays a sound once

SoundManager.Instance.PlaySound3D("Name of sound", transform.position) // the transform is for where to play the sound

SoundManager.Instance.PlaySound3D("Name of sound", gameobject) // follows gameobject if presented as such

SoundManager.Instance.FadeOutLooping3D("Name to fade", 1.5f) // the float is the fade duration, if 0 stops instantly

SoundManager.Instance.FadeOutAllLoops3D(2.0f) // float is also the duration

This is also dependent of the SoundLibrary which can be edited in the editor, the sounds in the library consists of the following components:

GroupID: the string to refer to when playing the SFX,

LoopingSFX: the boolean that decides whether or not it loops,

Clips: a list of sounds that, if above 1, makes the script randomly select one of them.
