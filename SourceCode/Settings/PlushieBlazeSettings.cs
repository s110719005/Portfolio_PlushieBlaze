using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

[CreateAssetMenu(fileName = "Plushie Blaze Settings", menuName = "PlushieBlaze/Create Settings")]
public class PlushieBlazeSettings : ScriptableObject
{
    public const string settingsPath = "Plushie Blaze Settings";
    private static PlushieBlazeSettings instance;
    public static PlushieBlazeSettings Instance
    {
        get
        {
            if(instance == null)
            {
                instance = (PlushieBlazeSettings)Resources.Load(settingsPath, typeof(PlushieBlazeSettings));

                if(instance == null)
                {
                    Debug.LogError("No Settings Exist");
                }
            }
            return instance;
        }
    }

    [Foldout("Controls")]
    [SerializeField]
    private InputType inputControllerType = InputType.Keyboard;
    public static InputType InputControllerType => Instance.inputControllerType;

    [Foldout("Player Movement")]
    [SerializeField]
    [Range(0, 1)]
    private float controllerMotionToGameMotionDamping = .02f;
    public static float ControllerMotionToGameMotionDamping => Instance.controllerMotionToGameMotionDamping;

    [Foldout("Player Movement")]
    [SerializeField]
    private Vector2 playerVerticalTiltRange = new Vector2(0, 1);
    public static Vector2 PlayerVerticalTiltRange => Instance.playerVerticalTiltRange;

    [Foldout("Player Movement")]
    [SerializeField]
    private Vector2 playerHorizontalTiltRange = new Vector2(-45, 45);
    public static Vector2 PlayerHorizontalTiltRange => Instance.playerHorizontalTiltRange;

    [Foldout("Player Movement")]
    [SerializeField]
    private float moveSpeed = 10.0f;
    public static float MoveSpeed => Instance.moveSpeed;

    [Foldout("Player Movement")]
    [SerializeField]
    private float rotateSpeed = 10.0f;
    public static float RotateSpeed => Instance.rotateSpeed;

    [Foldout("Player Movement")]
    [SerializeField]
    private Vector2 dragonHeightLimitRange = new Vector2(20, 310);
    public static Vector2 DragonHeightLimitRange => Instance.dragonHeightLimitRange;

    [Foldout("Player Movement")]
    [SerializeField]
    private float dragonMaxTurningIntensity = .8f;
    public static float DragonMaxTurningIntensity => Instance.dragonMaxTurningIntensity;

    [Foldout("Player Movement")]
    [SerializeField]
    private float multipleForHowFarTurningSlows = 2f;
    public static float MultipleForHowFarTurningSlows => Instance.multipleForHowFarTurningSlows;

    [Foldout("Player Movement")]
    [SerializeField]
    [Range(0, 179)]
    private float maxXRotationFlameBreathHeadTurn = 60;
    public static float MaxXRotationFlameBreathHeadTurn => Instance.maxXRotationFlameBreathHeadTurn;

    [Foldout("Player Movement")]
    [SerializeField]
    [Range(0, 179)]
    private float maxZRotationFlameBreathHeadTurn = 60;
    public static float MaxZRotationFlameBreathHeadTurn => Instance.maxZRotationFlameBreathHeadTurn;

    [Foldout("Player Movement")]
    [SerializeField]
    private int framesAfterAttackingToAccelerate = 150;
    public static int FramesAfterAttackingToAccelerate => Instance.framesAfterAttackingToAccelerate;

    [Foldout("Player Movement")]
    [SerializeField]
    private int angleAboveWhichNoDiveOrAccel = 30;
    public static int AngleAboveWhichNoDiveOrAccel => Instance.angleAboveWhichNoDiveOrAccel;

    [Foldout("Player Movement")]
    [SerializeField]
    private int angleBelowWhichDive = -30;
    public static int AngleBelowWhichDive => Instance.angleBelowWhichDive;

    [Foldout("Player Movement")]
    [SerializeField]
    private float maxAccelerationMultiplier = 1.3f;
    public static float MaxAccelerationMultiplier => Instance.maxAccelerationMultiplier;

    [Foldout("Player Movement")]
    [SerializeField]
    private float maxDiveAccelerationMultiplier = 1.8f;
    public static float MaxDiveAccelerationMultiplier => Instance.maxDiveAccelerationMultiplier;

    [Foldout("Player Movement")]
    [SerializeField]
    private int framesToFullyAccelerate = 60;
    public static int FramesToFullyAccelerate => Instance.framesToFullyAccelerate;

    [Foldout("Player Movement")]
    [SerializeField]
    private int framesToFullyDive = 60;
    public static int FramesToFullyDive => Instance.framesToFullyDive;

    [Foldout("Animation Tuning")]
    [SerializeField]
    [Range(0, 1)]
    private float maxBlendshapeChangePerFrame = .02f;
    public static float MaxBlendshapeChangePerFrame => Instance.maxBlendshapeChangePerFrame;

    [Foldout("Animation Tuning")]
    [SerializeField]
    [Range(0, 1)]
    private float controllerMotionToAnimDamping = .02f;
    public static float ControllerMotionToAnimDamping => Instance.controllerMotionToAnimDamping;

    [Foldout("Animation Tuning")]
    [SerializeField]
    [Range(0, 0.5f)]
    private float flapWingSoundPlayThreshold = .2f;
    public static float FlapWingSoundPlayThreshold => Instance.flapWingSoundPlayThreshold;

    [Foldout("Arduiono Ability")]
    [SerializeField]
    private float forceThreshold = 700;
    public static float ForceThreshold => Instance.forceThreshold;

    [Foldout("Arduiono Ability")]
    [SerializeField]
    private Vector3 currentOffset = new Vector3(0, 0, -0.02f);
    public static Vector3 CurrentOffset => Instance.currentOffset;

    [Foldout("Arduiono Ability")]
    [SerializeField]
    private bool isDebug = false;
    public static bool IsDebug => Instance.isDebug;

    [Foldout("Fire Ability")]
    [SerializeField]
    private float flameHold = 0.5f;
    public static float FlameHold => Instance.flameHold;

    [Foldout("Fire Ability")]
    [SerializeField]
    private FireDefinition fireballData;
    public static FireDefinition FireballData => Instance.fireballData;

    [Foldout("Fire Ability")]
    [SerializeField]
    private FireDefinition flameData;
    public static FireDefinition FlameData => Instance.flameData;

    [Foldout("Stomping Ability")]
    [SerializeField]
    private float stompingThreshold = 3000;
    public static float StompingThreshold => Instance.stompingThreshold;

    [Foldout("Stomping Ability")]
    [SerializeField]
    private StompingDefinition stompingData;
    public static StompingDefinition StompingData => Instance.stompingData;


    [Foldout("Stomping Ability")]
    [SerializeField]
    private float stompingDuration = 3;
    public static float StompingDuration => Instance.stompingDuration;

    [Foldout("Stomping Ability")]
    [SerializeField]
    private float landingOffset = 1;
    public static float LandingOffset => Instance.landingOffset;

    [Foldout("Stomping Ability")]
    [SerializeField]
    private Ease landingEase = Ease.InElastic;
    public static Ease LandingEase => Instance.landingEase;

    [Foldout("Stomping Ability")]
    [SerializeField]
    private Ease flyUpEase = Ease.InCubic;
    public static Ease FlyUpEase => Instance.flyUpEase;

    [Foldout("Player Energy")]
    [SerializeField]
    private float maxEnergy = 100;
    public static float MaxEnergy => Instance.maxEnergy;

    [Foldout("Player Energy")]
    [SerializeField]
    private float lowStateEnergy = 20;
    public static float LowStateEnergy => Instance.lowStateEnergy;

    [Foldout("Player Energy")]
    [SerializeField]
    private float refillSpeed = 5;
    public static float RefillSpeed => Instance.refillSpeed;

    [Foldout("Player Energy")]
    [SerializeField]
    private float exhaustResetTime = 3;
    public static float ExhaustResetTime => Instance.exhaustResetTime;

    [Foldout("Player Energy")]
    [SerializeField]
    private bool isExhaustBlockMovement = true;
    public static bool IsExhaustBlockMovement => Instance.isExhaustBlockMovement;
    [Foldout("Effects")]
    [SerializeField]
    private float staminFullEffectDuration = 1;
    public static float StaminFullEffectDuration => Instance.staminFullEffectDuration;
    [Foldout("Effects")]
    [SerializeField]
    private float playerCollectDuration = 0.9f;
    public static float PlayerCollectDuration => Instance.playerCollectDuration;

    [Foldout("ControllerSensitivityOptions")]
    [SerializeField]
    private float moveSensitivityNormal = 1f;
    public static float MoveSensitivityNormal => Instance.moveSensitivityNormal;

    [Foldout("ControllerSensitivityOptions")]
    [SerializeField]
    private float moveSensitivityLow = 0.5f;
    public static float MoveSensitivityLow => Instance.moveSensitivityLow;

    [Foldout("ControllerSensitivityOptions")]
    [SerializeField]
    private float moveSensitivityHigh = 2f;
    public static float MoveSensitivityHigh => Instance.moveSensitivityHigh;

    [Foldout("ControllerSensitivityOptions")]
    [SerializeField]
    private float rotateSensitivityNormal = 1f;
    public static float RotateSensitivityNormal => Instance.rotateSensitivityNormal;

    [Foldout("ControllerSensitivityOptions")]
    [SerializeField]
    private float rotateSensitivityLow = 0.5f;
    public static float RotateSensitivityLow => Instance.rotateSensitivityLow;

    [Foldout("ControllerSensitivityOptions")]
    [SerializeField]
    private float rotateSensitivityHigh = 2f;
    public static float RotateSensitivityHigh => Instance.rotateSensitivityHigh;

    [Foldout("SpecialStructure")]
    [Header("CornTower")]
    [SerializeField]
    private bool enableLeaf = true;
    public static bool EnableLeaf => Instance.enableLeaf;
    [Foldout("SpecialStructure")]
    [SerializeField]
    private float leafOpenDuration = 1.5f;
    public static float LeafOpenDuration => Instance.leafOpenDuration;
    [Foldout("SpecialStructure")]
    [SerializeField]
    private Vector3 leftLeafOpenAngle = new Vector3(0, 0, -40);
    public static Vector3 LeftLeafOpenAngle => Instance.leftLeafOpenAngle;
    [Foldout("SpecialStructure")]
    [SerializeField]
    private Vector3 rightLeafOpenAngle = new Vector3(0, 0, 40);
    public static Vector3 RightLeafOpenAngle => Instance.rightLeafOpenAngle;
    [Foldout("SpecialStructure")]
    [SerializeField]
    private float popcornPopedMinDelay = 0f;
    public static float PopcornPopedMinDelay => Instance.popcornPopedMinDelay;
    [Foldout("SpecialStructure")]
    [SerializeField]
    private float popcornPopedMaxDelay = 0.1f;
    public static float PopcornPopedMaxDelay => Instance.popcornPopedMaxDelay;
    [Foldout("SpecialStructure")]
    [Header("MeatTown")]
    [SerializeField]
    private float smokestackSoundMinDelay = 3;
    public static float SmokestackSoundMinDelay => Instance.smokestackSoundMinDelay;
    [SerializeField]
    private float smokestackSoundMaxDelay = 5;
    public static float SmokestackSoundMaxDelay => Instance.smokestackSoundMaxDelay;


    [Foldout("Timer")]
    [Header("TimePerGame")]
    [SerializeField]
    private float timePerGame = 10f;
    public static float TimePerGame => Instance.timePerGame;
    [Foldout("Timer")]
    [Header("TimePerGame")]
    [SerializeField]
    private float hurryUpTime = 10f;
    public static float HurryUpTime => Instance.hurryUpTime;

    [Foldout("Special Structure Score Values")]
    [Header("MeatTownFurnaceValue")]
    [SerializeField]
    private int meatTownFurnace = 10;
    public static int MeatTownFurnace => Instance.meatTownFurnace;

    [Foldout("Special Structure Score Values")]
    [Header("MeatTownMainObjective")]
    [SerializeField]
    private int meatTownMainObjective = 65;
    public static int MeatTownMainObjective => Instance.meatTownMainObjective;

    [Foldout("Special Structure Score Values")]
    [Header("PastryTownFlammable")]
    [SerializeField]
    private int pastryTownFlammable = 10;
    public static int PastryTownFlammable => Instance.pastryTownFlammable;

    [Foldout("Special Structure Score Values")]
    [Header("PastryTownMainObjective")]
    [SerializeField]
    private int pastryTownMainObjective = 35;
    public static int PastryTownMainObjective => Instance.pastryTownMainObjective;

}
