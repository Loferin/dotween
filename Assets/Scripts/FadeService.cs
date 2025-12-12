using UnityEngine.UI;
using DG.Tweening;

public class FadeService : IFadeService
{
    public void FadeIn(Image img, float dur)
    {
        img.DOFade(1f, dur);
    }

    public void FadeOut(Image img, float dur)
    {
        img.DOFade(0f, dur);
    }
}
