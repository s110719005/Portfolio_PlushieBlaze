using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThemeMusicSwitcher : MonoBehaviour
{
    public enum Area
    {
        Vege = 0,
        Pastry = 1,
        Meat = 2
    }
    [SerializeField]
    private Area toArea;
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other) 
    {
        if(other.tag == "Player")
        {
            switch(toArea)
            {
                case Area.Vege:
                    UIManager.Instance.uiSpecialStructureGoal.SwitchArea(toArea);
                    AudioManager.Instance.ChangeThemeMusic(AudioSettings.VegeVillageMusic);
                    break;
                case Area.Pastry:
                    UIManager.Instance.uiSpecialStructureGoal.SwitchArea(toArea);
                    AudioManager.Instance.ChangeThemeMusic(AudioSettings.PastryTownMusic);
                    break;
                case Area.Meat:
                    UIManager.Instance.uiSpecialStructureGoal.SwitchArea(toArea);
                    AudioManager.Instance.ChangeThemeMusic(AudioSettings.MeatTownMusic);
                    break;
            }
        }
    }
}
