using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AmbiancePlayer : MonoBehaviour
{
    #if UNITY_EDITOR
    [ExecuteInEditMode]
    void OnDrawGizmos()
    {
        // Draw a semitransparent red cube at the transforms position
        Gizmos.color = new Color(0.2f, 0.2f, 1f, 0.5f);
        Gizmos.DrawCube(transform.position, transform.localScale);
    }
#endif
}
