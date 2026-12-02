using UnityEngine;

public class UpdateTransform : MonoBehaviour
{
    [SerializeField] bool _setThis;
    [SerializeField] bool _setOther;

    [SerializeField] Transform _transform;

    void Update()
    {
        if (_setThis)
        {
            transform.position = _transform.position;
            transform.rotation = _transform.rotation;
            transform.localScale = _transform.localScale;
        }

        if (_setOther)
        {
            _transform.position = transform.position;
            _transform.rotation = transform.rotation;
            _transform.localScale = transform.localScale;
        }
    }
}
