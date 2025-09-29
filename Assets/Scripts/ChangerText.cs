using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class ChangerText : MonoBehaviour
{
    [SerializeField] private Text _text;

    private void Start()
    {
        Sequence sequence = DOTween.Sequence();

        sequence.Append(_text.DOText("Я заменил этот текст.", 3f));

        sequence.Append(_text.DOText(" Это дополнение к тексту.", 3f).SetRelative());

        sequence.Append(_text.DOText("Я взломал этот текст.", 3f, true, ScrambleMode.All));

        sequence.SetLoops(-1, LoopType.Restart);
    }
}
