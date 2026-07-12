using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;


    [SerializeField]
    private int audioSourceAmount;
    [SerializeField]
    private GameObject sfxManager;
    [SerializeField]
    private GameObject bgAudioManager;
    [SerializeField]
    private GameObject audioPlayer;
    
    private List<AudioPlayer> sfxAudioPlayers;
    [SerializeField]
    private AudioSource mainMenuAudioSource;
    [SerializeField]
    private AudioSource vegeVillageAudioSource;
    [SerializeField]
    private AudioSource pastryTownAudioSource;
    [SerializeField]
    private AudioSource meatTownAudioSource;

    private AudioSource currentMusicAudioSource;

    private Coroutine playerVoiceCoroutine;
    private Coroutine fadeInCoroutine;
    private Coroutine fadeOutCoroutine;

    [System.Serializable]
    public class AudioPlayer
    {
        public AudioSource audioSource;
        public int gameObjectId;

        public AudioPlayer(AudioSource audioSource, int gameObjectId)
        {
            this.audioSource = audioSource;
            this.gameObjectId = gameObjectId;
        }
    }

    private void Awake()
    {
        if(Instance == null) { Instance = this; }
        else { Destroy(this); }

        sfxAudioPlayers = new List<AudioPlayer>();
        for(int i = 0; i < audioSourceAmount; i++)
        {
            GameObject audioPayer = Instantiate(audioPlayer, sfxManager.transform);
            AudioSource audioSource = audioPayer.GetComponent<AudioSource>();
            audioSource.outputAudioMixerGroup = AudioSettings.SfxMixerGroup;
            audioSource.playOnAwake = false;
            sfxAudioPlayers.Add(new AudioPlayer(audioSource, 0));
        }

        SetUpMusicAudioData(mainMenuAudioSource, AudioSettings.TitleSceneMusic);
        SetUpMusicAudioData(vegeVillageAudioSource, AudioSettings.VegeVillageMusic);
        SetUpMusicAudioData(pastryTownAudioSource, AudioSettings.PastryTownMusic);
        SetUpMusicAudioData(meatTownAudioSource, AudioSettings.MeatTownMusic);

        
    }

    private void SetUpMusicAudioData(AudioSource audioSource, AudioData audioData)
    {
        audioSource.playOnAwake = false;
        audioSource.clip = audioData.audioClips[0];
        audioSource.volume = 0;
        audioSource.pitch = audioData.pitch;
        audioSource.loop = audioData.isLoop;
        audioSource.outputAudioMixerGroup = AudioSettings.BackgroundMixerGroup;
        audioSource.Play();
    }


    //Mixer
    public void SetMasterVolume(float newValue)
    {
        float newVolume = (AudioSettings.MaxMasterVolume - AudioSettings.MinMasterVolume) * newValue + AudioSettings.MinMasterVolume;
        AudioSettings.PlushiBlazeAudioMixer.SetFloat("MasterVolume", newVolume);
    }
    public void SetMusicVolume(float newValue)
    {
        float newVolume = (AudioSettings.MaxBgVolume - AudioSettings.MinBgVolume) * newValue + AudioSettings.MinBgVolume;
        AudioSettings.PlushiBlazeAudioMixer.SetFloat("BgMusicVolume", newVolume);
    }

    public void SetSFXVolume(float newValue)
    {
        float newVolume = (AudioSettings.MaxSfxVolume - AudioSettings.MinSfxVolume) * newValue + AudioSettings.MinSfxVolume;
        AudioSettings.PlushiBlazeAudioMixer.SetFloat("SfxVolume", newVolume);
    }

    public void StartDragonVoice()
    {
        playerVoiceCoroutine = StartCoroutine(RandomPlayDragonVoice());
    }

    public void StopDragonVoice()
    {
        StopCoroutine(playerVoiceCoroutine);
    }

    private IEnumerator RandomPlayDragonVoice()
    {
        while(true)
        {    
            float randomDelay = UnityEngine.Random.Range(AudioSettings.DragonVoiceMinDelay, AudioSettings.DragonVoiceMaxDelay);
            yield return new WaitForSeconds(randomDelay);
            PlayDragonVoice();
        }
    }

    public void StartTitleMusic()
    {
        if(currentMusicAudioSource != null) 
        { 
            fadeOutCoroutine = StartCoroutine(FadeOutMusic(currentMusicAudioSource));
        }
        mainMenuAudioSource.volume = AudioSettings.TitleSceneMusic.volume;
        mainMenuAudioSource.Play();
        currentMusicAudioSource = mainMenuAudioSource;
    }

    public void ChangeThemeMusic(AudioData audioData)
    {
        if(fadeOutCoroutine != null)
        {
            StopCoroutine(fadeOutCoroutine);
        }
        fadeOutCoroutine = StartCoroutine(FadeOutMusic(currentMusicAudioSource));
        
        if(fadeInCoroutine != null)
        {
            StopCoroutine(fadeInCoroutine);
        }
        if(audioData.audioClips[0] == vegeVillageAudioSource.clip)
        {
            fadeInCoroutine = StartCoroutine(FadeInMusic(vegeVillageAudioSource, audioData));
            currentMusicAudioSource = vegeVillageAudioSource;
        } 
        else if(audioData.audioClips[0] == pastryTownAudioSource.clip)
        {
            fadeInCoroutine = StartCoroutine(FadeInMusic(pastryTownAudioSource, audioData));
            currentMusicAudioSource = pastryTownAudioSource;
        }
        else if(audioData.audioClips[0] == meatTownAudioSource.clip)
        {
            fadeInCoroutine = StartCoroutine(FadeInMusic(meatTownAudioSource, audioData));
            currentMusicAudioSource = meatTownAudioSource;
        }
    }

    private IEnumerator FadeOutMusic(AudioSource audioSource)
    {
        while(audioSource.volume >= 0.05f)
        {
            audioSource.volume -= 0.02f;
            yield return new WaitForSeconds(0.1f);
        }
        audioSource.volume = 0;
    }

    private IEnumerator FadeInMusic(AudioSource audioSource, AudioData audioData)
    {
        audioSource.volume = 0;
        while(audioSource.volume <= audioData.volume)
        {
            audioSource.volume += 0.05f;
            yield return new WaitForSeconds(0.1f);
        }
    }

    public AudioPlayer PlaySoundEffectFollow(AudioData audioData, Transform parent, int id)
    {
        if(audioData.audioClips.Count < 1) { return null; }
        AudioPlayer audioPlayer = PlaySoundEffectAt(audioData, parent.position, id);
        audioPlayer.audioSource.transform.SetParent(parent);
        return audioPlayer;
    }

    
    public AudioPlayer PlaySoundEffectAt(AudioData audioData, Vector3 position, int id)
    {
        if(audioData.audioClips.Count < 1) { return null; }
        AudioPlayer audioPlayer = PlaySoundEffect(audioData, id);
        audioPlayer.audioSource.transform.position = position;
        return audioPlayer;
    }
    public AudioPlayer PlaySoundEffect(AudioData audioData, int id = 0)
    {
        if(audioData.audioClips.Count < 1) { return null; }
        if(sfxAudioPlayers.Count < 1) { return null; }
        for(int i = 0; i < sfxAudioPlayers.Count; i++)
        {
            AudioPlayer currentAudioPlayer = sfxAudioPlayers[i];
            if(currentAudioPlayer.audioSource.isPlaying) { continue; }
            else
            {
                SetAudiosourceData(currentAudioPlayer, audioData);
                currentAudioPlayer.audioSource.Play();
                currentAudioPlayer.audioSource.name = currentAudioPlayer.audioSource.clip.name;
                currentAudioPlayer.gameObjectId = id;
                return currentAudioPlayer;
            }
        }

        //if there is no enough audiosources
        GameObject newAudioPayer = Instantiate(audioPlayer, sfxManager.transform);
        AudioSource newAudioSource = newAudioPayer.GetComponent<AudioSource>();
        newAudioSource.outputAudioMixerGroup = AudioSettings.SfxMixerGroup;
        newAudioSource.playOnAwake = false;
        AudioPlayer newAudioPlayer = new AudioPlayer(newAudioSource, 0);
        sfxAudioPlayers.Add(newAudioPlayer);
        SetAudiosourceData(newAudioPlayer, audioData);
        newAudioPlayer.audioSource.Play();
        newAudioPlayer.audioSource.name = newAudioSource.clip.name;
        return newAudioPlayer;
    }

    public void StopSoundEffect(AudioData audioData)
    {
        for(int i = 0; i < sfxAudioPlayers.Count; i++)
        {
            foreach (var clip in audioData.audioClips)
            {
                if(sfxAudioPlayers[i].audioSource.isPlaying && sfxAudioPlayers[i].audioSource.clip == clip)
                {
                    sfxAudioPlayers[i].audioSource.Stop();
                    sfxAudioPlayers[i].audioSource.clip = null;
                    //Debug.Log("STOP");
                }
            }
        }
    }

    public void StopSoundEffectWithId(int id)
    {
        for(int i = 0; i < sfxAudioPlayers.Count; i++)
        {
            if(sfxAudioPlayers[i].gameObjectId == id)
            {
                sfxAudioPlayers[i].audioSource.Stop();
            }
        }
    }

    public void RecollectAudioPlayer(AudioPlayer audioPlayer)
    {
        audioPlayer.audioSource.transform.SetParent(sfxManager.transform);
    }

    private void SetAudiosourceData(AudioPlayer audioPlayer, AudioData audioData)
    {
        int random = Random.Range(0, audioData.audioClips.Count);
        audioPlayer.audioSource.clip = audioData.audioClips[random];
        audioPlayer.audioSource.loop = audioData.isLoop;
        audioPlayer.audioSource.pitch = audioData.pitch;
        audioPlayer.audioSource.volume = audioData.volume;
        if(audioData.is2D)
        {
            audioPlayer.audioSource.spatialBlend = 0;
        }
        else
        {
            audioPlayer.audioSource.spatialBlend = 1;
        }
        audioPlayer.audioSource.transform.SetParent(sfxManager.transform);

        //Move it to the end of list
        sfxAudioPlayers.Remove(audioPlayer);
        sfxAudioPlayers.Add(audioPlayer);
    }

    private void SubscribeDelegate()
    {
        //Dragon
        //Fire ability
        FlamethrowerAbility.OnFireBreathStart += PlayFireBreath;
        FlamethrowerAbility.OnFireBreathEnd += StopFireBreath;
        FireballAbility.OnFireballStart += PlayFireBall;
        FireBallBehaviour.OnFireballCollide += PlayFireBallCollide;

        //Burnable
        VegetableBuilding.OnSetFire += PlayBurnStructure;
        VegetableBuilding.OnBurnt += StopBurnStructure;
        //Flying
        PlayerMovement.OnDiveBegin += PlayFlyDive;
        AnimationEvent.OnFlapWings += PlayWingFlap;
        //Stamina
        GameRuntimeDataManager.OnStunned += PlayStaminaStunned;
        GameRuntimeDataManager.OnStaminaLow += PlayStaminaLow;
        GameRuntimeDataManager.OnStaminaRefill += PlayStaminaRefill;
        GameRuntimeDataManager.OnStaminaFull += PlayStaminaFull;
        GameRuntimeDataManager.OnDisableStaminaEffect += StopAllStaminaSound;

        //Enemy
        Turret.OnGatlingFire += PlayGatlingFire;
        Turret.OnBallistaFire += PlayBallistaFire;

        //Special Structure
        ////CornTower
        CornTower.OnPopcornPop += PlayPopcornPoped;
        ////MeatTown
        MeatTownFactoryHood.OnLidOpen += PlayLidOpen;
        MeatTownFactoryHood.OnFactoryOn += PlayFactoryOn;
        MeatTownFactoryHood.OnFactoryShutDown += PlayFactoryShutDown;
        MeatTownFactoryHood.OnFactoryShutDown += StopFactoryOn;
        MeatTownSmokeStack.OnSmokestackShutDown += PlaySmokestackShutDown;
        MeatTownSmokeStack.OnSmokestackOn += PlaySmokestackOn;
        MeatTownFurnaceChecker.OnAllSmokestackShutDown +=  StopAllSmokestackShutDown;
        //Pastry Town
        PastryTownDefenseTower.OnTowerDestroyed += PlayCastleTowerDestroy;
        PastryTownWalls.OnWallDestroyed += PlayCastleWallDestroy;
    }


    private void UnsubscribeDelegate()
    {
        //Dragon
        //Fire ability
        FlamethrowerAbility.OnFireBreathStart -= PlayFireBreath;
        FlamethrowerAbility.OnFireBreathEnd -= StopFireBreath;
        FireballAbility.OnFireballStart -= PlayFireBall;
        FireBallBehaviour.OnFireballCollide -= PlayFireBallCollide;

        //Burnable
        VegetableBuilding.OnSetFire -= PlayBurnStructure;
        VegetableBuilding.OnBurnt -= StopBurnStructure;

        //Flying
        PlayerMovement.OnDiveBegin -= PlayFlyDive;
        AnimationEvent.OnFlapWings -= PlayWingFlap;
        //Stamina
        GameRuntimeDataManager.OnStunned -= PlayStaminaStunned;
        GameRuntimeDataManager.OnStaminaLow -= PlayStaminaLow;
        GameRuntimeDataManager.OnStaminaRefill -= PlayStaminaRefill;
        GameRuntimeDataManager.OnStaminaFull -= PlayStaminaFull;
        GameRuntimeDataManager.OnDisableStaminaEffect -= StopAllStaminaSound;

        //Enemy
        Turret.OnGatlingFire -= PlayGatlingFire;
        Turret.OnBallistaFire -= PlayBallistaFire;
        
        //Special Structure
        ////CornTower
        CornTower.OnPopcornPop -= PlayPopcornPoped;
        ////MeatTown
        MeatTownFactoryHood.OnLidOpen -= PlayLidOpen;
        MeatTownFactoryHood.OnFactoryOn -= PlayFactoryOn;
        MeatTownFactoryHood.OnFactoryShutDown -= PlayFactoryShutDown;
        MeatTownFactoryHood.OnFactoryShutDown -= StopFactoryOn;
        MeatTownSmokeStack.OnSmokestackShutDown -= PlaySmokestackShutDown;
        MeatTownSmokeStack.OnSmokestackOn -= PlaySmokestackOn;
        MeatTownFurnaceChecker.OnAllSmokestackShutDown -=  StopAllSmokestackShutDown;
        //Pastry Town
        PastryTownDefenseTower.OnTowerDestroyed -= PlayCastleTowerDestroy;
        PastryTownWalls.OnWallDestroyed -= PlayCastleWallDestroy;

    }

    public void ReSubscribe()
    {
        UnsubscribeDelegate();
        SubscribeDelegate();
    }

    #region Dragon
    private void PlayDragonVoice()
    {
        PlaySoundEffect(AudioSettings.DragonSound);
    }
    #endregion
    #region Fire Ability
    private void PlayFireBreath()
    {
        PlaySoundEffect(AudioSettings.FirebreathStartSound);
        PlaySoundEffect(AudioSettings.FirebreathLoopSound);
    }
    private void StopFireBreath()
    {
        StopSoundEffect(AudioSettings.FirebreathLoopSound);
    }
    private void PlayFireBall()
    {
        PlaySoundEffect(AudioSettings.FireballAttackSound);
    }
    private void PlayFireBallCollide()
    {
        PlaySoundEffect(AudioSettings.FireballCollisionSound);
    }
    private void PlayBurnStructure(Vector3 position, int id)
    {
        PlaySoundEffectAt(AudioSettings.BurnableLoopSound, position, id);
    }

    private void StopBurnStructure(Vector3 position, int id)
    {
        StopSoundEffectWithId(id);
    }
    #endregion

    #region Stamina
    private void PlayStaminaStunned()
    {
        StopAllStaminaSound();
        PlaySoundEffect(AudioSettings.StunnedLoopableSound);
    }
    private void PlayStaminaLow()
    {
        StopAllStaminaSound();
        PlaySoundEffect(AudioSettings.LowStaminaLoopableSound);
    }
    private void PlayStaminaRefill()
    {
        StopAllStaminaSound();
        PlaySoundEffect(AudioSettings.StaminaRefillLoopableSound);
    }
    private void PlayStaminaFull()
    {
        StopAllStaminaSound();
        PlaySoundEffect(AudioSettings.StaminaAtFullSound);
    }
    private void StopAllStaminaSound()
    {
        StopSoundEffect(AudioSettings.StunnedLoopableSound);
        StopSoundEffect(AudioSettings.LowStaminaLoopableSound);
        StopSoundEffect(AudioSettings.StaminaRefillLoopableSound);
        StopSoundEffect(AudioSettings.StaminaAtFullSound);
    }
    #endregion

    #region Flying
    private void PlayFlyDive()
    {
        PlaySoundEffect(AudioSettings.DiveSound);
    }
    private void PlayWingFlap()
    {
        PlaySoundEffect(AudioSettings.WingsFlappingSound);
    }
    #endregion

    #region UI

    public void PlayUISelect()
    {
        PlaySoundEffect(AudioSettings.SelectButtonSound);
    }

    public void PlayUIConfirm()
    {
        PlaySoundEffect(AudioSettings.ConfirmButtonSound);
    }

    public void PlayUIGoBack()
    {
        PlaySoundEffect(AudioSettings.GoBackButtonSound);
    }

    public void PlayCalibrationSuccess()
    {
        PlaySoundEffect(AudioSettings.CalibarationSuccessSound);
    }

    public void PlayCollectFood()
    {
        PlaySoundEffect(AudioSettings.PlayerCollectingSound);
    }

    public void PlayHurryUp()
    {
        PlaySoundEffect(AudioSettings.HurryUpSound);
    }
    public void StopHurryUp()
    {
        StopSoundEffect(AudioSettings.HurryUpSound);
    }

    #endregion

    #region Enemy

    private void PlayGatlingFire(Vector3 position, int id)
    {
        PlaySoundEffectAt(AudioSettings.GatlingFireSound, position, id);
    }

    private void PlayBallistaFire(Vector3 position, int id)
    {
        PlaySoundEffectAt(AudioSettings.BallistaFireSound, position, id);
    }

    public AudioPlayer PlayProjectileInAir(Transform parent, int id)
    {
        return PlaySoundEffectFollow(AudioSettings.ProjectileInAirSound, parent, id);
    }

    public void PlayProjectileHitPlayer()
    {
        PlaySoundEffect(AudioSettings.ProjectileHitPlayerSound);
        PlaySoundEffect(AudioSettings.DragonHurtSound);
    }

    public void PlayProjectileHitOther(Vector3 position, int id)
    {
        PlaySoundEffectAt(AudioSettings.ProjectileHitOtherSound, position, id);
    }


    #endregion

    #region SpecialStructure
    private void PlayPopcornPoped(Vector3 position, int id)
    {
        //Debug.Log("POP SOUND");
        PlaySoundEffectAt(AudioSettings.PopcornPopSound, position, id);
    }
    private void PlaySmokestackOn(Vector3 position, int id)
    {
        PlaySoundEffectAt(AudioSettings.FactorySmokestackOn, position, id);
    }
    private void PlaySmokestackShutDown(Vector3 position, int id)
    {
        PlaySoundEffectAt(AudioSettings.FactorySmokestackShutdown, position, id);
    }
    private void StopAllSmokestackShutDown(Vector3 position, int id)
    {
        PlaySoundEffectAt(AudioSettings.FactoryAllSmokestackShutdown, position, id);
    }

    private void PlayLidOpen(Vector3 position, int id)
    {
        PlaySoundEffectAt(AudioSettings.FactoryLidOpen, position, id);
    }
    private void StopFactoryOn(Vector3 position, int id)
    {
        StopSoundEffectWithId(id);
    }

    private void PlayFactoryShutDown(Vector3 position, int id)
    {
        PlaySoundEffectAt(AudioSettings.FactoryShutDown, position, id);
    }

    private void PlayFactoryOn(Vector3 position, int id)
    {
        PlaySoundEffectAt(AudioSettings.FactoryOn, position, id);
    }

    private void PlayCastleTowerDestroy(Vector3 position, int id)
    {
        PlaySoundEffectAt(AudioSettings.CastleBallistaeDestroyed, position, id);
    }
    private void PlayCastleWallDestroy(Vector3 position, int id)
    {
        PlaySoundEffectAt(AudioSettings.CastleWallDestroyed, position, id);
    }
    #endregion
    

    private void OnEnable() 
    {
        SubscribeDelegate();
    }

    private void OnDisable() 
    {
        UnsubscribeDelegate();
    }

}
