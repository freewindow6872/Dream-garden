using UnityEngine;

public partial class BotAI
{
    // Keep this order in sync with the ground sprite clips.
    private enum HammerPose { Walk, Idle, Ready, Attack, Hit }
    private const int HammerImpactFrame = 2; // The hammer lands on the third frame.

    [Header("Hammer Bot")]
    [SerializeField, Min(0.05f)] private float hammerWalkDuration = 1.4f;
    [SerializeField, Min(0.05f)] private float hammerIdleDuration = 0.8f;
    [SerializeField, Min(0.05f)] private float hammerReadyDuration = 0.6f;
    [SerializeField, Min(0.05f)] private float hammerAttackDuration = 0.6f;
    [SerializeField] private Vector2 hammerStrikeOffset = new Vector2(0.95f, -0.08f);
    [SerializeField] private Vector2 hammerStrikeSize = new Vector2(1.8f, 1.4f);

    private static Sprite[][] hammerFrames;
    private HammerPose hammerPose;
    private float hammerElapsed;
    private bool hammerImpactChecked;

    private void EnterHammerPose(HammerPose pose)
    {
        hammerPose = pose;
        hammerElapsed = 0f;
        hammerImpactChecked = false;
        ShowGroundBotFrame(hammerFrames[(int)pose], 0f, 1f);
    }

    private void UpdateHammer()
    {
        switch (hammerPose)
        {
            case HammerPose.Walk:
                if (hammerElapsed >= hammerWalkDuration)
                    EnterHammerPose(HammerPose.Idle);
                break;
            case HammerPose.Idle:
                if (hammerElapsed >= hammerIdleDuration)
                    EnterHammerPose(HammerPose.Walk);
                break;
            case HammerPose.Hit:
                // HitReaction holds the hit sprite until the stun finishes.
                EnterHammerPose(HammerPose.Walk);
                break;
            case HammerPose.Ready:
                if (hammerElapsed >= hammerReadyDuration)
                    EnterHammerPose(HammerPose.Attack);
                break;
            case HammerPose.Attack:
                int frame = Mathf.FloorToInt(hammerElapsed * HammerFrameRate());
                if (!hammerImpactChecked && frame >= HammerImpactFrame)
                {
                    hammerImpactChecked = true;
                    if (HammerInReach(direction))
                        DamagePlayer(meleeDamage, new Vector2(direction * Mathf.Abs(meleeKnockback.x), meleeKnockback.y));
                }
                if (hammerElapsed >= hammerAttackDuration)
                    EnterHammerPose(HammerPose.Idle);
                break;
        }

        // Recheck on the same update as the end of a hit or swing. Lock facing during the wind-up.
        if ((hammerPose == HammerPose.Walk || hammerPose == HammerPose.Idle) && playerCollider != null)
        {
            float deltaX = playerCollider.bounds.center.x - transform.position.x;
            int facing = deltaX == 0f ? direction : (deltaX > 0f ? 1 : -1);
            if (HammerInReach(facing))
            {
                FaceGroundTarget(deltaX);
                EnterHammerPose(HammerPose.Ready);
            }
        }

        if (hammerPose == HammerPose.Walk)
            PatrolGround();
        else
            SetHorizontalSpeed(0f);

        ShowGroundBotFrame(hammerFrames[(int)hammerPose], hammerElapsed, HammerFrameRate());
        hammerElapsed += Time.deltaTime;
    }

    private float HammerFrameRate()
    {
        if (hammerPose == HammerPose.Ready) return hammerFrames[(int)hammerPose].Length / hammerReadyDuration;
        if (hammerPose == HammerPose.Attack) return hammerFrames[(int)hammerPose].Length / hammerAttackDuration;
        return 8f;
    }

    private Vector2 HammerStrikeCenter(int facing)
    {
        Vector2 origin = Application.isPlaying && body != null ? body.position : (Vector2)transform.position;
        return origin + new Vector2(hammerStrikeOffset.x * facing, hammerStrikeOffset.y);
    }

    private bool HammerInReach(int facing)
    {
        Vector2 center = HammerStrikeCenter(facing);
        return GroundStrikeTouchesPlayer(new Vector2(body.position.x, center.y), center, hammerStrikeSize);
    }
}
