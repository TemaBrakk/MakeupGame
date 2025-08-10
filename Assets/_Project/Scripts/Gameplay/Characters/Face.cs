using UnityEngine;
using DG.Tweening;

public class Face : MonoBehaviour
{
    [SerializeField] private GameObject _acne;

    [SerializeField] private SpriteRenderer _eyeShadows;
    [SerializeField] private SpriteRenderer _blush;
    [SerializeField] private SpriteRenderer _lips;

    private float _duration = 0.3f;

    public Tween FadeAcne()
    {
        return _acne.GetComponent<SpriteRenderer>().DOFade(0f, 1f)
            .OnComplete(() => _acne.SetActive(false));
    }

    public void RemoveAcne()
    {
        _acne.SetActive(false);
    }

    public Tween FadeEyeShadows(float value)
    {
        return _eyeShadows.DOFade(value, _duration);
    }

    public void ApplyEyeShadows(Sprite sprite)
    {
        _eyeShadows.sprite = sprite;
    }

    public Tween FadeBlush(float value)
    {
        return _blush.DOFade(value, _duration);
    }

    public void ApplyBlush(Sprite sprite)
    {
        _blush.sprite = sprite;
    }

    public Tween FadeLips(float value)
    {
        return _lips.DOFade(value, _duration);
    }

    public void ApplyLips(Sprite sprite)
    {
        _lips.sprite = sprite;
    }

    public void RemoveMakeup()
    {
        _eyeShadows.sprite = null;
        _blush.sprite = null;
        _lips.sprite = null;
    }
}
