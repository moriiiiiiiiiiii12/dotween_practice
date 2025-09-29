using UnityEngine;
using DG.Tweening;


class Colorer : MonoBehaviour
{
    [SerializeField] private MeshRenderer _renderer;
    [SerializeField] private Color _targetColorer;
    [SerializeField] private float _duration;
    [SerializeField] private int _loops;
    [SerializeField] private LoopType _loopType;

    private void Start()
    {
        _renderer.material.DOColor(_targetColorer, _duration).SetLoops(-1, LoopType.Yoyo);
    }
}