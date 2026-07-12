using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

[CreateAssetMenu(fileName = "Audio Settings", menuName = "PlushieBlaze/Audio Settings")]
public class AudioSettings : ScriptableObject
{
    public const string settingsPath = "Plushie Blaze Audio Settings";
    private static AudioSettings instance;
    public static AudioSettings Instance
    {
        get
        {
            if(instance == null)
            {
                instance = (AudioSettings)Resources.Load(settingsPath, typeof(AudioSettings));

                if(instance == null)
                {
                    Debug.LogError("No Audio Settings Exist");
                }
            }
            return instance;
        }
    }

    [Foldout("Audio Mixer Settings")]
    [SerializeField]
    private AudioMixer plushiBlazeAudioMixer;
    public static AudioMixer PlushiBlazeAudioMixer => Instance.plushiBlazeAudioMixer;
    [Foldout("Audio Mixer Settings")]
    [SerializeField]
    private AudioMixerGroup backgroundMixerGroup;
    public static AudioMixerGroup BackgroundMixerGroup => Instance.backgroundMixerGroup;
    [Foldout("Audio Mixer Settings")]
    [SerializeField]
    private AudioMixerGroup sfxMixerGroup;
    public static AudioMixerGroup SfxMixerGroup => Instance.sfxMixerGroup;
    [Foldout("Audio Mixer Settings")]
    [SerializeField]
    [Range(-80, 0)]
    private float maxMasterVolume = 0;
    public static float MaxMasterVolume => Instance.maxMasterVolume;
    [Foldout("Audio Mixer Settings")]
    [SerializeField]
    [Range(-80, 0)]
    private float maxBgVolume = 10;
    public static float MaxBgVolume => Instance.maxBgVolume;
    [Foldout("Audio Mixer Settings")]
    [SerializeField]
    [Range(-80, 0)]
    private float maxSfxVolume = 10;
    public static float MaxSfxVolume => Instance.maxSfxVolume;
    [Foldout("Audio Mixer Settings")]
    [SerializeField]
    [Range(-80, 0)]
    private float minMasterVolume = 0;
    public static float MinMasterVolume => Instance.minMasterVolume;
    [Foldout("Audio Mixer Settings")]
    [SerializeField]
    [Range(-80, 0)]
    private float minBgVolume = 10;
    public static float MinBgVolume => Instance.minBgVolume;
    [Foldout("Audio Mixer Settings")]
    [SerializeField]
    [Range(-80, 0)]
    private float minSfxVolume = 10;
    public static float MinSfxVolume => Instance.minSfxVolume;


    [Foldout("Music")]
    [SerializeField]
    private AudioData titleSceneMusic;
    public static AudioData TitleSceneMusic => Instance.titleSceneMusic;
    [Foldout("Music")]
    [SerializeField]
    private AudioData vegeVillageMusic;
    public static AudioData VegeVillageMusic => Instance.vegeVillageMusic;
    [Foldout("Music")]
    [SerializeField]
    private AudioData pastryTownMusic;
    public static AudioData PastryTownMusic => Instance.pastryTownMusic;
    [Foldout("Music")]
    [SerializeField]
    private AudioData meatTownMusic;
    public static AudioData MeatTownMusic => Instance.meatTownMusic;


    [Foldout("Dragon SFX")]
    [SerializeField]
    private float dragonVoiceMinDelay;
    public static float DragonVoiceMinDelay => Instance.dragonVoiceMinDelay;
    [Foldout("Dragon SFX")]
    [SerializeField]
    private float dragonVoiceMaxDelay;
    public static float DragonVoiceMaxDelay => Instance.dragonVoiceMaxDelay;
    [Foldout("Dragon SFX")]
    [SerializeField]
    private AudioData dragonSound;
    public static AudioData DragonSound => Instance.dragonSound;
    [Foldout("Dragon SFX")]
    [SerializeField]
    private AudioData dragonHurtSound;
    public static AudioData DragonHurtSound => Instance.dragonHurtSound;

    [Foldout("Tilt-Based Fly SFX")]
    [SerializeField]
    private AudioData wingsFlappingSound;
    public static AudioData WingsFlappingSound => Instance.wingsFlappingSound;
    [Foldout("Tilt-Based Fly SFX")]
    [SerializeField]
    private AudioData diveSound;
    public static AudioData DiveSound => Instance.diveSound;


    [Foldout("Dragon Firebreath SFX")]
    [SerializeField]
    private AudioData firebreathStartSound;
    public static AudioData FirebreathStartSound => Instance.firebreathStartSound;
    [Foldout("Dragon Firebreath SFX")]
    [SerializeField]
    private AudioData firebreathLoopSound;
    public static AudioData FirebreathLoopSound => Instance.firebreathLoopSound;
    [Foldout("Dragon Firebreath SFX")]
    [SerializeField]
    private AudioData burnableLoopSound;
    public static AudioData BurnableLoopSound => Instance.burnableLoopSound;


    [Foldout("Dragon Fireball SFX")]
    [SerializeField]
    private AudioData fireballAttackSound;
    public static AudioData FireballAttackSound => Instance.fireballAttackSound;
    [Foldout("Dragon Fireball SFX")]
    [SerializeField]
    private AudioData fireballCollisionSound;
    public static AudioData FireballCollisionSound => Instance.fireballCollisionSound;
    
    
    [Foldout("Dragon Stamina SFX")]
    [SerializeField]
    private AudioData stunnedLoopableSound;
    public static AudioData StunnedLoopableSound => Instance.stunnedLoopableSound;
    [Foldout("Dragon Stamina SFX")]
    [SerializeField]
    private AudioData lowStaminaLoopableSound;
    public static AudioData LowStaminaLoopableSound => Instance.lowStaminaLoopableSound;
    [Foldout("Dragon Stamina SFX")]
    [SerializeField]
    private AudioData staminaRefillLoopableSound;
    public static AudioData StaminaRefillLoopableSound => Instance.staminaRefillLoopableSound;
    [Foldout("Dragon Stamina SFX")]
    [SerializeField]
    private AudioData staminaAtFullSound;
    public static AudioData StaminaAtFullSound => Instance.staminaAtFullSound;
    

    [Foldout("Enemy SFX")]
    [SerializeField]
    private AudioData gatlingFireSound;
    public static AudioData GatlingFireSound => Instance.gatlingFireSound;
    [Foldout("Enemy SFX")]
    [SerializeField]
    private AudioData ballistaFireSound;
    public static AudioData BallistaFireSound => Instance.ballistaFireSound;
    [Foldout("Enemy SFX")]
    [SerializeField]
    private AudioData projectileInAirSound;
    public static AudioData ProjectileInAirSound => Instance.projectileInAirSound;
    [Foldout("Enemy SFX")]
    [SerializeField]
    private AudioData projectileHitPlayerSound;
    public static AudioData ProjectileHitPlayerSound => Instance.projectileHitPlayerSound;
    [Foldout("Enemy SFX")]
    [SerializeField]
    private AudioData projectileHitOtherSound;
    public static AudioData ProjectileHitOtherSound => Instance.projectileHitOtherSound;


    [Foldout("UI SFX")]
    [SerializeField]
    private AudioData playerCollectingSound;
    public static AudioData PlayerCollectingSound => Instance.playerCollectingSound;
    [Foldout("UI SFX")]
    [SerializeField]
    private AudioData confirmButtonSound;
    public static AudioData ConfirmButtonSound => Instance.confirmButtonSound;
    [Foldout("UI SFX")]
    [SerializeField]
    private AudioData selectButtonSound;
    public static AudioData SelectButtonSound => Instance.selectButtonSound;
    [Foldout("UI SFX")]
    [SerializeField]
    private AudioData goBackButtonSound;
    public static AudioData GoBackButtonSound => Instance.goBackButtonSound;
    [Foldout("UI SFX")]
    [SerializeField]
    private AudioData calibarationSuccessSound;
    public static AudioData CalibarationSuccessSound => Instance.calibarationSuccessSound;
    [Foldout("UI SFX")]
    [SerializeField]
    private AudioData hurryUpSound;
    public static AudioData HurryUpSound => Instance.hurryUpSound;

    [Foldout("Special Structure")]
    [Header("CornTower")]
    [SerializeField]
    private AudioData popcornPopSound;
    public static AudioData PopcornPopSound => Instance.popcornPopSound;
    [Foldout("Special Structure")]
    [Header("Meat Town Factory")]
    [SerializeField]
    private AudioData factoryLidOpen;
    public static AudioData FactoryLidOpen => Instance.factoryLidOpen;
    [Foldout("Special Structure")]
    [SerializeField]
    private AudioData factoryOn;
    public static AudioData FactoryOn => Instance.factoryOn;
    [Foldout("Special Structure")]
    [SerializeField]
    private AudioData factoryShutDown;
    public static AudioData FactoryShutDown => Instance.factoryShutDown;
    [Foldout("Special Structure")]
    [SerializeField]
    private AudioData factorySmokestackShutdown;
    public static AudioData FactorySmokestackShutdown => Instance.factorySmokestackShutdown;
    [Foldout("Special Structure")]
    [SerializeField]
    private AudioData factoryAllSmokestackShutdown;
    public static AudioData FactoryAllSmokestackShutdown => Instance.factoryAllSmokestackShutdown;
    [Foldout("Special Structure")]
    [SerializeField]
    private AudioData factorySmokestackOn;
    public static AudioData FactorySmokestackOn => Instance.factorySmokestackOn;
    [Foldout("Special Structure")]
    [SerializeField]
    private AudioData castleBallistaeDestroyed;
    public static AudioData CastleBallistaeDestroyed => Instance.castleBallistaeDestroyed;
    [Foldout("Special Structure")]
    [SerializeField]
    private AudioData castleWallDestroyed;
    public static AudioData CastleWallDestroyed => Instance.castleWallDestroyed;

}
