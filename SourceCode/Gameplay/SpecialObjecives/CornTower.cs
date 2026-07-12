using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Unity.VisualScripting;
using UnityEngine;

public class CornTower : SpecialStructure
{
    [SerializeField]
    private List<PopcornKernel> unpopedKernels;
    private List<PopcornKernel> popedKernels;
    [SerializeField]
    private List<GameObject> fakeKernels;
    private CornTowerStatus cornTowerStatus;
    private int popKernelPerFire;
    private int fakeKernelPerFire;
    [SerializeField]
    private VegetableBuilding leftLeaf;
    [SerializeField]
    private VegetableBuilding rightLeaf;

    private Coroutine popKernelCoroutine;

    public delegate void CornTowerDelegate(Vector3 position, int id);
    public static event CornTowerDelegate OnPopcornPop;
    
    /// <summary>
    /// CornTower State:
    /// 1: Open leaf and pop once at the same time
    /// 2: Pop rest of the kernel and then burn structure
    /// </summary>
    private enum CornTowerStatus
    {
        LeafUnburnt = 0,
        LeafBurntAndPopedOnce = 1, 
        //PopedOnce = 2,
        //PopedTwice = 3,
        AllPoped = 2,
        Burnt = 3
    }

    private void Awake()
    {
        popedKernels = new List<PopcornKernel>();
        popKernelPerFire = unpopedKernels.Count / 2;
        fakeKernelPerFire = fakeKernels.Count / 2;
        if(!PlushieBlazeSettings.EnableLeaf) 
        {
            leftLeaf.gameObject.SetActive(false);
            rightLeaf.gameObject.SetActive(false);
        }
    }

    private void Start() {
        GameRuntimeDataManager.Instance.vegSpecialKillAmount = 0;
    }
    public override void SetOnFire()
    {
        if(isBusy) { return; }
        CornTowerStateCheck();
    }

    private void CornTowerStateCheck()
    {
        Debug.Log("CHECK");
        switch(cornTowerStatus)
        {
            case CornTowerStatus.LeafUnburnt:
                BurnLeaf();
                PopKernel();
                break;
            case CornTowerStatus.LeafBurntAndPopedOnce:
                PopKernel();
                break;
            case CornTowerStatus.AllPoped:
                GameRuntimeDataManager.Instance.vegSpecialKillAmount++;
                BurnStructure();
                break;
            case CornTowerStatus.Burnt:
                break;
            default:
                break; 
        }
    }

    private void BurnLeaf()
    {
        leftLeaf.SetOnFire();
        rightLeaf.SetOnFire();
        leftLeaf.transform.DOLocalRotate(PlushieBlazeSettings.LeftLeafOpenAngle, PlushieBlazeSettings.LeafOpenDuration).SetEase(Ease.InSine);
        rightLeaf.transform.DOLocalRotate(PlushieBlazeSettings.RightLeafOpenAngle, PlushieBlazeSettings.LeafOpenDuration).SetEase(Ease.InSine);
    }

    private IEnumerator PopKernalCoroutine()
    {
        SetBusy(true);
        int kernelCount = cornTowerStatus == CornTowerStatus.LeafBurntAndPopedOnce ? popedKernels.Count : popKernelPerFire;
        int fakeKernelCount = cornTowerStatus == CornTowerStatus.LeafBurntAndPopedOnce ? fakeKernels.Count : fakeKernelPerFire;
        int count = kernelCount > fakeKernelCount ? kernelCount : fakeKernelCount;
        for(int i = 0; i < count; i++)
        {
            if(i < kernelCount)
            {
                PopcornKernel popcornKernel = GetRandomKernal();
                if(popcornKernel != null)
                {
                    popcornKernel.Pop();
                    OnPopcornPop?.Invoke(popcornKernel.transform.position, popcornKernel.gameObject.GetInstanceID());
                }
            }
            if(fakeKernels.Count > 0 && i < fakeKernelCount)
            {
                RemoveFakeKernel();
            }
            yield return new WaitForSeconds(Random.Range(PlushieBlazeSettings.PopcornPopedMinDelay, PlushieBlazeSettings.PopcornPopedMaxDelay)); //kernal min max
        }
        cornTowerStatus ++;
        SetBusy(false);
        if(cornTowerStatus == CornTowerStatus.AllPoped) { SetOnFire(); }
        yield return null;
    }

    private void RemoveFakeKernel()
    {
        GameObject fakeKernel = GetRandomFakeKernal();
        fakeKernel.SetActive(false);
        fakeKernels.Remove(fakeKernel);
    }

    private void PopKernel()
    {
        popKernelCoroutine = StartCoroutine(PopKernalCoroutine());
    }

    private GameObject GetRandomFakeKernal()
    {
        if(fakeKernels.Count == 0) { return null; }
        int random = Random.Range(0, fakeKernels.Count);
        GameObject popcornKernel = fakeKernels[random];
        fakeKernels.Remove(popcornKernel);
        return popcornKernel;
    }

    private PopcornKernel GetRandomKernal()
    {
        if(unpopedKernels.Count == 0) { return null; }
        int random = Random.Range(0, unpopedKernels.Count);
        PopcornKernel popcornKernel = unpopedKernels[random];
        unpopedKernels.Remove(popcornKernel);
        popedKernels.Add(popcornKernel);
        return popcornKernel;
    }

}
