using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChangeText : MonoBehaviour
{
    [SerializeField] private Text _text;

    private void Start()
    {
        var seq = DOTween.Sequence();

        seq.Append(_text.DOText("Я заменил этот текст.", 3f));

        seq.Append(_text.DOText(" Это дополнение к тексту.", 3f).SetRelative());

        seq.Append(_text.DOText("Я взломал этот текст.", 3f, true, ScrambleMode.All));

        seq.SetLoops(-1, LoopType.Restart);
    }
}
