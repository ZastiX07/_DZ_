    using UnityEngine;

    public class Platform : MonoBehaviour
    {
        [SerializeField] private Vector3 _size = new Vector3(5f, 0.2f, 5f);

        private void Awake()
        {
            transform.localScale = _size;
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (collision.collider.TryGetComponent(out Cube cube))
            {
                cube.OnTouchPlatform();
            }
        }

        public float GetSize()
        {
            return _size.x;
        }
    }