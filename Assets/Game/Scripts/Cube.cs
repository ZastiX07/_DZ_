using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Renderer))]
public class Cube : MonoBehaviour
{
    private float _timeToLive = 0f;
    private bool _hasTouched = false;
    private Renderer _renderer;
    private static Color _globalColor;

    private void Awake()
    {
        _renderer = GetComponent<Renderer>();

        Rigidbody rigidbody = GetComponent<Rigidbody>();
        rigidbody.useGravity = true;
    }

    private void Start()
    {
        _renderer.material.color = _globalColor;
    }

    public static void SetGlobalColor(Color color)
    {
        _globalColor = color;
    }

    public void OnTouchPlatform()
    {
        if (!_hasTouched)
        {
            _hasTouched = true;
            _timeToLive = Random.Range(2f, 5f);
            _renderer.material.color = Random.ColorHSV();
        }
    }

    private void Update()
    {
        if (_hasTouched)
        {
            _timeToLive -= Time.deltaTime;
            if (_timeToLive <= 0f)
            {
                Destroy(gameObject);
            }
        }
    }
}