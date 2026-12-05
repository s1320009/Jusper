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

    private float _coolTimer;
    private float _parryTimer;
    private bool _isParrying;
    private bool _isJustParry;
    private MeshRenderer _meshRenderer;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _meshRenderer = GetComponent<MeshRenderer>();
        SetMaterial(_normalMaterial);
    }

    // Update is called once per frame
    void Update()
    {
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

    private void OnTriggerEnter(Collider other)
    {
        if(!other.TryGetComponent<Jasper>(out Jasper cat)) return;
        if (!cat.IsAlive) return;

        if(_isParrying)
        {
            if(_parryTimer <= _justParry)
            {
                _isJustParry = true;
                SetMaterial(_justMaterial);
                cat.OnJustParry();
            }
            else if (_parryTimer <= _goodParry)
            {
                _isJustParry = false;
                cat.OnGoodParry();
            }
        }
        else
        {
            cat.OnHit();
        }
    }

    private void SetMaterial(Material mat)
    {
        if (_meshRenderer != null && mat != null)
        {
            _meshRenderer.material = mat;
        }
    }
}
