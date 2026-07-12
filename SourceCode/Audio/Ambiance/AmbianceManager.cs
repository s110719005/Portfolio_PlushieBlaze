using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AmbianceManager : MonoBehaviour
{
    [SerializeField]
    private AudioSource[] generalAmbiances;

    [SerializeField]
    private AudioListener audioListener;
    
    // Start is called before the first frame update
    void Start()
    {
        if(audioListener == null)
        {
            audioListener = FindObjectOfType<AudioListener>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(audioListener == null) { return;}
        //make general XZ position follower the player
        foreach (var ambiance in generalAmbiances)
        {
            ambiance.transform.position = new Vector3(audioListener.transform.position.x, ambiance.transform.position.y, audioListener.transform.position.z);
        }
    }
}
