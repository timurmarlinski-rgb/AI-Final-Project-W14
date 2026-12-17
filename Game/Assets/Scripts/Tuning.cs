// Every gameplay number lives here (AGENTS.md rule). Level geometry is in LevelBuilder.
public static class Tuning
{
    // Player movement
    public const float MoveSpeed = 5.5f;
    public const float JumpSpeed = 10f;
    public const float GravityScale = 3f;
    public const float CrouchSpeedMultiplier = 0.55f;
    public const float CrouchJumpMultiplier = 0.8f;
    public const float CoyoteTime = 0.1f;
    public const float JumpBufferTime = 0.12f;

    // Player shape (world units, feet at y = 0)
    public const float PlayerVisualHeight = 2.6f;
    public const float BodyWidth = 0.8f;
    public const float BodyHeight = 1.8f;
    public const float CrouchBodyHeight = 1.35f;
    public const float BoxWidth = 0.76f; // no wider than the body, or the box snags on ledges the feet clear
    public const float BoxHeight = 0.7f;
    public const float BoxCenterY = 2.22f;
    public const float CrouchBoxCenterY = 1.72f;
    public const float CrouchVisualScaleY = 0.8f;

    // Strikes
    public const float BumpMinSpeed = 2f;
    public const float HardLandingSpeed = 16f;
    public const float StrikeCooldown = 1f;
    public const int MaxStrikes = 3;

    // Father (agent)
    public const float FatherPatrolSpeed = 1.6f;
    public const float FatherChaseSpeed = 4.6f;
    public const float FatherAlertTime = 1.2f;
    public const float FatherCatchRadius = 0.9f;
    public const float FatherCatchHeight = 1.5f;
    public const float FatherVisualHeight = 2.4f;

    // Mother hints
    public const float MotherHintRadius = 4f;
    public const float MotherVisualHeight = 2.3f;

    // Level rules
    public const float KillHeightY = -4f;
    public const float PlayerStartX = 2f;
    public const float PlayerStartY = 16f;

    // Score
    public const int ScoreBase = 1000;
    public const int ScorePerStrike = 250;
    public const int ScoreTimeBonusMax = 600;
    public const int ScoreTimePenaltyPerSecond = 5;

    // Camera
    public const float CameraSize = 5.5f;
    public const float CameraSmoothTime = 0.15f;
    public const float CameraOffsetY = 1.5f;
    public const float ShakeOnStrike = 0.35f;
    public const float ShakeDecay = 3f;
}
