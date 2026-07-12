using System.Collections;
using System.Collections.Generic;
using System.Drawing.Text;
using UnityEngine;

public class PopcornKernel : MonoBehaviour
{
    [SerializeField]
    private Mesh[] popedKernelMeshs;
    [SerializeField]
    private Material[] popedKernelMaterials;
    [SerializeField]
    private MeshFilter meshFilter; 
    [SerializeField]
    private Rigidbody kernelRigidbody;
    [SerializeField]
    private MeshRenderer meshRenderer;
    [SerializeField]
    private BoxCollider[] boxColliders;
    private void Start() 
    {
        foreach (var collider in boxColliders)
        {
            collider.enabled = false;
        }
    }
    public void Pop()
    {
        transform.localScale = new Vector3(0.35f, 0.35f, 0.35f);

        int random = Random.Range(0, popedKernelMeshs.Length);
        meshFilter.mesh = popedKernelMeshs[random];
        meshRenderer.material = popedKernelMaterials[random];
        kernelRigidbody.isKinematic = false;
        kernelRigidbody.AddRelativeForce(new Vector3(Random.Range(15f, 20f), -10, Random.Range(-5f, 5f)), ForceMode.Impulse);
        gameObject.AddComponent<Food>();
        foreach (var collider in boxColliders)
        {
            collider.enabled = true;
        }
    }
}
