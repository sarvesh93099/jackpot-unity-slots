using UnityEngine;

public sealed class ReelMotion
{
    private int origin, distance;
    private float duration;
    public float Position { get; private set; }
    public bool Moving { get; private set; }

    public ReelMotion(int initial) => Position = initial;

    public void Start(int index, int target)
    {
        origin = (int)Position % SlotRound.Symbols;
        distance = (3 + index) * SlotRound.Symbols
            + (target - origin + SlotRound.Symbols) % SlotRound.Symbols;
        duration = 1.4f + index * .4f;
        Moving = true;
    }

    public void Sample(float elapsed)
    {
        if (!Moving) return;
        if (elapsed >= duration)
        {
            Position = (origin + distance) % SlotRound.Symbols;
            Moving = false;
            return;
        }

        // Integrate a trapezoidal velocity curve, then settle a small overshoot.
        float t = elapsed / duration;
        if (t < .85f)
        {
            // The area under the ramp, cruise and braking phases is
            // .15/2 + .40 + .30/2. Both joins must preserve velocity and position.
            const float area = .625f;
            float travel = t < .15f ? t * t / .3f :
                t < .55f ? t - .075f : area - (.85f - t) * (.85f - t) / .6f;
            Position = origin + (distance + .09f) * travel / area;
        }
        else
            Position = origin + distance + Mathf.SmoothStep(.09f, 0, (t - .85f) / .15f);
    }
}
