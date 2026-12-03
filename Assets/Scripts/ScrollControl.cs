// Factor global de scroll: 1 = todo se mueve, 0 = todo parado.
// Lo escribe LevelScroller; lo leen ParallaxLayer y ForegroundSpawner.
public static class ScrollControl
{
    public static float Factor = 1f;
    public static bool Stopped => Factor <= 0.01f;
}
