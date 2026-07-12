using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class AudioData
{
    public List<AudioClip> audioClips;
    public bool is2D = true;
    public bool isLoop;
    [Range(0, 3)]
    public float pitch = 1;
    [Range(0, 1)]
    public float volume = 1;


}
