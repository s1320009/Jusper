using UnityEngine;
using UnityEngine.UIElements;

public class CatSpawner : MonoBehaviour
{
    [SerializeField] private GameObject _catPrefab;
    [SerializeField] private Transform _startPos;
    [SerializeField] private Transform _endPos;
    [SerializeField] private Transform[] _middlePos;
    private int _currentIndex;
    private float _timer;
    [SerializeField] private float _spawnInterval = 1f;
    private bool _isSpawning;

    public bool IsSpawning => _isSpawning;

    enum CatMove
    {
        Right = 0,
        Left = 1,
        Up = 2,
        Down = 3
    }

    struct CatProp
    {
        public CatMove catMove;
        public float spawnTiming;
        public float total;
    }

    CatProp[] catProps = new CatProp[]
        {
            new CatProp { catMove = CatMove.Right, spawnTiming = 2f, total = 1f },
            new CatProp { catMove = CatMove.Left, spawnTiming = 2f, total = 1f },
            new CatProp { catMove = CatMove.Up, spawnTiming = 2f, total = 1f },
            new CatProp { catMove = CatMove.Down, spawnTiming = 2f, total = 1f }
        };

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _currentIndex = 0;
        _timer = 0f;
        _isSpawning = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (_isSpawning)
        {
            _timer += Time.deltaTime;

            if (_timer >= catProps[_currentIndex].spawnTiming * _spawnInterval)
            {
                SpawnCat(catProps[_currentIndex]);
                _currentIndex++;
                _timer = 0f;

                if (_currentIndex >= catProps.Length)
                {
                    _currentIndex = 0;
                    _spawnInterval = Mathf.Max(0.1f, _spawnInterval * 0.9f);
                }
            }
        }
    }

    void SpawnCat(CatProp catProp)
    {
        GameObject cat = Instantiate(_catPrefab, _startPos.position, Quaternion.identity);
        Jasper jasper = cat.GetComponent<Jasper>();
        Vector3 middlePos = _middlePos[(int)catProp.catMove].position;
        jasper.SetRoute(_startPos.position, middlePos, _endPos.position, catProp.total);
    }

    public void StopSpawn()
    {
        _isSpawning = false;
    }
}
