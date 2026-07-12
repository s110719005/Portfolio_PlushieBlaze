using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AmbianceArea : MonoBehaviour
{
    [SerializeField]
    private Transform[] ambianceSpots;

    [SerializeField]
    private AudioSource audioSource;
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerStay(Collider other)
    {
        if(other.tag == "Player")
        {
            ChangeAudioSourceSpot(other.transform);
        }
    }

    private void ChangeAudioSourceSpot(Transform transform)
    {
        float minDistance = float.MaxValue;
        Transform closetTransform = null;
        foreach (var spot in ambianceSpots)
        {
            float distance = Vector3.Distance(spot.position, transform.position);
            if(minDistance > distance)
            {
                closetTransform = spot;
                minDistance = distance;
            }
        }
        if(audioSource.transform.position != closetTransform.position)
        {
            audioSource.transform.position = closetTransform.position;
        }
    }


#if UNITY_EDITOR
    [ExecuteInEditMode]
    void OnDrawGizmos()
    {
        // Draw a semitransparent red cube at the transforms position
        Gizmos.color = new Color(1, 0.2f, 0.2f, 0.5f);
        Gizmos.DrawCube(transform.position, transform.localScale);
    }
#endif

}
