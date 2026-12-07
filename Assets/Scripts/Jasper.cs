using Unity.VectorGraphics;
using UnityEngine;

public class Jasper : MonoBehaviour
{
    [SerializeField] private Vector3 _startPos;
    [SerializeField] private Vector3 _middlePos;
    [SerializeField] private Vector3 _endPos;
    [SerializeField] private float _total;
    private float _timer;
    private bool _isAlive;
    public bool IsAlive => _isAlive;

    private Rigidbody _rigidbody;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        GameFeelController.Instance?.CatMeow();
        _rigidbody = GetComponent<Rigidbody>();
    }

    public void SetRoute(Vector3 start, Vector3 middle, Vector3 end, float total)
    {
        _startPos = start;
        _middlePos = middle;
        _endPos = end;
        _total = total;

        _timer = 0f;
        _isAlive = true;
        _rigidbody.isKinematic = true;
    }

    // Update is called once per frame
    void Update()
    {
        if(_isAlive)
        {
            _timer += Time.deltaTime;

            Vector3 position = CalcBezier();
            transform.position = position;

            if (_timer >= _total)
            {
                _isAlive = false;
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
        Vector3 result = uu * _startPos + 2 * u * t * _middlePos + tt * _endPos;
        return result;
    }

    public void OnJustParry()
    {
        _isAlive = false;
        _rigidbody.isKinematic = false;
        _rigidbody.AddForce(new Vector3(0f, 8f, 15f), ForceMode.Impulse);
        Destroy(gameObject, 3f);
    }

    public void OnGoodParry()
    {
        _isAlive = false;
        _rigidbody.isKinematic = false;
        _rigidbody.AddForce(new Vector3(0f, 1f, 2f), ForceMode.Impulse);
        Destroy(gameObject, 1f);
    }

    public void OnHit()
    {
        _isAlive = false;
        _rigidbody.isKinematic = false;
        Destroy(gameObject, 0.5f);
    }
}
