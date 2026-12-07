using UnityEngine;
using System.Collections;

[RequireComponent(typeof(AudioSource))]
public class GameFeelController : MonoBehaviour
{
    public static GameFeelController Instance { get; private set; }

    [Header("ヒットストップタイム（秒）")]
    [SerializeField] private float _stopTime = 0.1f;
    [Header("カメラ設定")]
    [SerializeField] private Transform _cameraPosition;
    private Vector3 _originalCameraPosition;
    [SerializeField] private float _shakePower = 0.2f;

    [Header("SE")]
    [SerializeField] private AudioClip _catSE;
    [SerializeField] private AudioClip _justSE;
    [SerializeField] private AudioClip _goodSE;
    [SerializeField] private AudioClip _missSE;

    private AudioSource _audioSource;
    private Coroutine _hitStopCoroutine;
    private Coroutine _shakeCameraCoroutine;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        Instance = this;
        _audioSource = GetComponent<AudioSource>();
        _originalCameraPosition = _cameraPosition.position;
    }

    public void CatMeow()
    {
        if (_catSE == null) return;
        _audioSource.pitch = Random.Range(0.9f, 1.15f);
        PlaySE(_catSE);
    }

    public void OnJustParry()
    {
        PlaySE(_justSE);
        StartHitStop();
        ShakeCameraCoroutine();
    }

    public void OnGoodParry()
    {
        PlaySE(_goodSE);
    }

    public void OnMiss()
    {
        PlaySE(_missSE);
    }

    private void StartHitStop()
    {
        if (_hitStopCoroutine != null)
        {
            StopCoroutine(_hitStopCoroutine);
        }
        _hitStopCoroutine = StartCoroutine(StopTimeCoroutine());
    }
    private System.Collections.IEnumerator StopTimeCoroutine()
    {
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(_stopTime);
        Time.timeScale = 1f;
        _hitStopCoroutine = null;
    }

    private void ShakeCameraCoroutine()
    {
        if (_cameraPosition == null) return;
        if(_shakeCameraCoroutine != null)
        {
            StopCoroutine(_shakeCameraCoroutine);
        }
        _shakeCameraCoroutine = StartCoroutine(ShakeCamera());
    }

    private System.Collections.IEnumerator ShakeCamera()
    {
        float elapsedTime = 0f;
        while (elapsedTime < _stopTime)
        {
            float x = Random.Range(-1f, 1f) * _shakePower;
            float y = Random.Range(-1f, 1f) * _shakePower;
            _cameraPosition.position = _originalCameraPosition + new Vector3(x, y, 0f);
            elapsedTime += Time.unscaledDeltaTime;
            yield return null;
        }
        _cameraPosition.position = _originalCameraPosition;
        _shakeCameraCoroutine = null;
    }

    private void PlaySE(AudioClip clip)
    {
        if (clip == null) return;
        _audioSource.pitch = 1f;
        _audioSource.PlayOneShot(clip);
    }
}
