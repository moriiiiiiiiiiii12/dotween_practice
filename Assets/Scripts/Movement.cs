using UnityEngine;
using DG.Tweening;


class Movement : MonoBehaviour
{
    [SerializeField] private Vector3 _targetPoint;
    [SerializeField] private float _duration;
    [SerializeField] private int _loops;
    [SerializeField] private LoopType _loopType;

    private void Start()
    {
        transform.DOMove(_targetPoint, _duration).SetLoops(-1, LoopType.Yoyo);
    }
}