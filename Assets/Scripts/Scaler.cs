using DG.Tweening;
using UnityEngine;

class Scaler : MonoBehaviour
{
    [SerializeField] private float _targetScale;
    [SerializeField] private float _duration;
    [SerializeField] private int _loops;
    [SerializeField] private LoopType _loopType;

    private void Start()
    {
        transform.DOScale(_targetScale, _duration).SetLoops(_loops, _loopType);
    }
}