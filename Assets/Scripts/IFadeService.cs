using UnityEngine.UI;

public interface IFadeService
{
    void FadeIn(Image img, float dur);
    void FadeOut(Image img, float dur);
}
