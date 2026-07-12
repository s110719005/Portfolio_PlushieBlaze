using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerEffect : MonoBehaviour
{
    [Header("GameObject")]
    [SerializeField]
    private GameObject staminaFullEffect;
    [SerializeField]
    private GameObject staminaRefillEffect;
    [SerializeField]
    private GameObject staminaStunnedEffect;
    [SerializeField]
    private GameObject staminaLowEffect;
    [Header("Particle System")]
    [SerializeField]
    private ParticleSystem staminaStunnedBigEffect;
    [SerializeField]
    private ParticleSystem staminaStunnedSmallEffect;
    [SerializeField]
    private ParticleSystem staminaRefillArrowEffect;
    [SerializeField]
    private ParticleSystem staminaRefillHeartEffect;
    [SerializeField]
    private ParticleSystem staminaLow1Effect;
    [SerializeField]
    private ParticleSystem staminaLow2Effect;
    private Coroutine staminaFullCoroutine;
    private Coroutine collectCoroutine;
    [SerializeField]
    private GameObject collectEffect;

    private void Start() 
    {
        StopAllStaminaEffects();
    }
    
    private void StopAllStaminaEffects()
    {
        staminaRefillEffect.SetActive(false);
        staminaLowEffect.SetActive(false);
        staminaStunnedEffect.SetActive(false);
        staminaFullEffect.SetActive(false);
    }


    private void PlayStaminaRefill()
    {
        StopAllStaminaEffects();
        staminaRefillEffect.SetActive(true);
        staminaRefillArrowEffect.Play();
        staminaRefillHeartEffect.Play();
    }

    private void PlayStaminaLow()
    {
        StopAllStaminaEffects();
        staminaLowEffect.SetActive(true);
        staminaLow1Effect.Play();
        staminaLow2Effect.Play();
    }

    private void PlayStaminaStunned()
    {
        StopAllStaminaEffects();
        staminaStunnedEffect.SetActive(true);
        staminaStunnedBigEffect.Play();
        staminaStunnedSmallEffect.Play();
    }
    private void PlayStaminaFull()
    {
        StopAllStaminaEffects();
        staminaFullCoroutine = StartCoroutine(StaminaFullCoroutine());
    }

    private void PlayCollectEffect()
    {
        collectCoroutine = StartCoroutine(PlayerCollectCoroutine());
    }

    private IEnumerator StaminaFullCoroutine()
    {
        staminaFullEffect.SetActive(true);
        yield return new WaitForSeconds(PlushieBlazeSettings.StaminFullEffectDuration);
        staminaFullEffect.SetActive(false);
        yield return null;
    }
    private IEnumerator PlayerCollectCoroutine()
    {
        collectEffect.SetActive(true);
        yield return new WaitForSeconds(PlushieBlazeSettings.PlayerCollectDuration);
        collectEffect.SetActive(false);
        yield return null;
    }

    private void SubscribeDelegate()
    {
        GameRuntimeDataManager.OnStunned += PlayStaminaStunned;
        GameRuntimeDataManager.OnStaminaLow += PlayStaminaLow;
        GameRuntimeDataManager.OnStaminaRefill += PlayStaminaRefill;
        GameRuntimeDataManager.OnStaminaFull += PlayStaminaFull;
        GameRuntimeDataManager.OnDisableStaminaEffect += StopAllStaminaEffects;
        GameRuntimeDataManager.OnCollectPoint += PlayCollectEffect;
    }
    private void UnsubscribeDelegate()
    {
        GameRuntimeDataManager.OnStunned -= PlayStaminaStunned;
        GameRuntimeDataManager.OnStaminaLow -= PlayStaminaLow;
        GameRuntimeDataManager.OnStaminaRefill -= PlayStaminaRefill;
        GameRuntimeDataManager.OnStaminaFull -= PlayStaminaFull;
        GameRuntimeDataManager.OnDisableStaminaEffect -= StopAllStaminaEffects;
        GameRuntimeDataManager.OnCollectPoint -= PlayCollectEffect;
    }
    private void OnEnable() 
    {
        SubscribeDelegate();
    }
    private void OnDisable() 
    {
        UnsubscribeDelegate();
    }
}
