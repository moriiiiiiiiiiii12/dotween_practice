using DG.Tweening;
using Unity.Mathematics;
using UnityEngine;

class Rotator : MonoBehaviour
{
    [SerializeField] private Vector3 _targetRotate;
    [SerializeField] private float _duration;
    [SerializeField] private int _loops;
    [SerializeField] private LoopType _loopType;
    [SerializeField] private Ease _ease;

    private void Start()
    {
        transform.DORotate(_targetRotate, _duration)
            .SetEase(_ease)
            .SetLoops(_loops, _loopType);
    }
}