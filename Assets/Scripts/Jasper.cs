using Unity.VectorGraphics;
using UnityEngine;

public class Jasper : MonoBehaviour
{
    [SerializeField] private Transform _startPos;
    [SerializeField] private Transform _middlePos;
    [SerializeField] private Transform _endPos;
    [SerializeField] private float _total = 1f;
    private float _timer;
    private bool _isJumping;

    private Rigidbody _rigidbody;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _timer = 0f;
        _isJumping = true;
        _rigidbody = GetComponent<Rigidbody>();
        _rigidbody.isKinematic = true;
    }

    // Update is called once per frame
    void Update()
    {
        if(_isJumping)
        {
            _timer += Time.deltaTime;

            Vector3 position = CalcBezier();
            transform.position = position;

            if (_timer >= _total)
            {
                _isJumping = false;
                _rigidbody.isKinematic = false;
                Destroy(gameObject, 2f);
            }
        }
    }

    private Vector3 CalcBezier()
    {
        float t = Mathf.Clamp01(_timer / _total);
        float u = 1 - t;
        float tt = t * t;
        float uu = u * u;
        Vector3 result = uu * _startPos.position + 2 * u * t * _middlePos.position + tt * _endPos.position;
        return result;
    }
}
