using TMPro;
using UnityEngine;

public class Player : MonoBehaviour
{
    [Header("判定時間（秒）")]
    [Tooltip("6フレーム=0.1秒")]
    [SerializeField] private float _justParry = 0.1f;
    [SerializeField] private float _goodParry = 0.25f;

    [Tooltip("クールタイム（秒）")]
    [SerializeField] private float _parryCoolTime = 0.2f;

    [Header("見た目用マテリアル")]
    [SerializeField] private Material _justMaterial;
    [SerializeField] private Material _goodMaterial;
    [SerializeField] private Material _normalMaterial;
    [Header("ライフ")]
    [SerializeField] private int _life = 3;
    [SerializeField] private TextMeshProUGUI _lifeText;

    private float _coolTimer;
    private float _parryTimer;
    private bool _isParrying;
    private bool _isJustParry;
    private int _score;
    private int _combo;
    private MeshRenderer _meshRenderer;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _meshRenderer = GetComponent<MeshRenderer>();
        SetMaterial(_normalMaterial);
        if (_lifeText != null) _lifeText.text = $"LIFE : {_life}";
    }

    // Update is called once per frame
    void Update()
    {
        if (GameManager.Instance?.IsGameOver == true) return;

        if(_coolTimer > 0)
        {
            _coolTimer -= Time.deltaTime;
            return;
        }

        if(_isParrying)
        {
            _parryTimer += Time.deltaTime;
            if(_parryTimer > _goodParry)
            {
                _isParrying = false;
                _parryTimer = 0;
                _coolTimer = _parryCoolTime;
                SetMaterial(_normalMaterial);
            }
        } else
        {
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
            {
                _isParrying = true;
                _isJustParry = false;
                _parryTimer = 0;
                SetMaterial(_goodMaterial);
            }
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if(!other.TryGetComponent<Jasper>(out Jasper cat)) return;
        if (!cat.IsAlive) return;

        if(_isParrying)
        {
            if(_parryTimer <= _justParry)
            {
                _isJustParry = true;
                GameFeelController.Instance?.OnJustParry();
                SetMaterial(_justMaterial);
                cat.OnJustParry();
                GameManager.Instance?.OnJust();
            }
            else if (_parryTimer <= _goodParry)
            {
                Debug.Log("GOOD!");
                _isJustParry = false;
                GameFeelController.Instance?.OnGoodParry();
                cat.OnGoodParry();
                GameManager.Instance?.OnGood();
            }
        }
        else
        {
            if(_life > 0)
            {
                _life--;
            }
            if (_lifeText != null) _lifeText.text = $"LIFE : {_life}";

            if (_life <= 0)
            {
                Debug.Log("GAME OVER!");
                FindFirstObjectByType<CatSpawner>()?.StopSpawn(); // 猫の生成を止める
                GameManager.Instance?.GameOver();
            }
            GameManager.Instance?.OnMiss();
            GameFeelController.Instance?.OnMiss();
            cat.OnHit();
        }

        _coolTimer = 0;
    }

    private void SetMaterial(Material mat)
    {
        if (_meshRenderer != null && mat != null)
        {
            _meshRenderer.material = mat;
        }
    }
}
