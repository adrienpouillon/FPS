using NaughtyAttributes;
using UnityEngine;
using UnityEngine.UIElements;

public class Controlable : MonoBehaviour
{
    [SerializeField] float _scalePowerForceFrame;
    [SerializeField, ReadOnly] Vector3 _dirForceFrame;

    [SerializeField] float _scalePowerMomentFrame;
    [SerializeField, ReadOnly] Vector3 _dirMomentFrame;

    [SerializeField] float _scalePowerForceConst;
    [SerializeField] Vector3 _dirForceConst;
    Vector3 _forceConst;

    [SerializeField] float _scalePowerMomentConst;
    [SerializeField] Vector3 _dirMomentConst;
    Quaternion _momentConst;

    [SerializeField] bool _useGravity;
    [SerializeField, EnableIf(nameof(_useGravity))] Vector3 _signGravity;
    [SerializeField, EnableIf(nameof(_useGravity))] float _scalePowerGravity;

    [SerializeField] bool _useRigidbody;
    [SerializeField, EnableIf(nameof(_useRigidbody))] Rigidbody _rigidbody;

    [SerializeField] bool _useCharacterController;
    [SerializeField, EnableIf(nameof(_useCharacterController))] CharacterController _characterController;

    [SerializeField] bool _useRawController;
    [SerializeField, EnableIf(nameof(_useRawController))] Transform _rawController;

    [SerializeField] bool _useDebugForce;
    [SerializeField] bool _useDebugMoment;

    void Reset()
    {
        _scalePowerForceFrame = 1f;
        _dirForceFrame = new Vector3(0f, 0f, 0f);

        _scalePowerMomentFrame = 1f;
        _dirMomentFrame = new Vector3(0f, 0f, 0f);

        _scalePowerForceConst = 1000;
        _dirForceConst = new Vector3(0f, 0f, 0f);

        _scalePowerMomentConst = 1000;
        _dirMomentConst = new Vector3(0f, 0f, 0f);

        _useGravity = true;
        _signGravity = Vector3.up;
        _scalePowerGravity = 1f;

        _rigidbody = GetComponentInParent<Rigidbody>();
        _useRigidbody = _rigidbody != null;

        _characterController = GetComponentInParent<CharacterController>();
        _useCharacterController = _characterController != null;

        Rigidbody rigidbody = GetComponentInParent<Rigidbody>();
        if (rigidbody != null)
        {
            _rawController = rigidbody.transform;
        }
        _useRawController = _rawController != null;

        _useDebugForce = false;
        _useDebugMoment = false;
    }

    void Awake()
    {
        if (_rigidbody == null) _rigidbody = null;
        if (_characterController == null) _characterController = null;
        if (_rawController == null) _rawController = null;
    }

    public void SetPosition(Vector3 position)
    {
        if (_useRigidbody)
        {
            _rigidbody.position = position;
        }

        if (_useCharacterController)
        {
            _characterController.transform.position = position;
        }

        if(_useRawController)
        {
            _rawController.position = position;
        }
    }

    public void SetRotation(Vector3 rotation)
    {
        if (_useRigidbody)
        {
            _rigidbody.rotation = Quaternion.Euler(rotation);
        }

        if (_useCharacterController)
        {
            _characterController.transform.rotation = Quaternion.Euler(rotation);
        }

        if (_useRawController)
        {
            _rawController.rotation = Quaternion.Euler(rotation);
        }
    }

    public void SetForward(Vector3 forward)
    {
        if (_useRigidbody)
        {
            _rigidbody.transform.forward = forward;
        }

        if (_useCharacterController)
        {
            _characterController.transform.forward = forward;
        }

        if (_useRawController)
        {
            _rawController.forward = forward;
        }
    }

    public void ActiveGravity(bool gravity, Vector3 signGravity, float scalePowerGravity)
    {
        if (_useGravity)
        {
            if (gravity)
            {
                RemoveForceToConst(_signGravity, _scalePowerGravity);
                AddForceToConst(signGravity, scalePowerGravity);
            }
            else
            {
                RemoveForceToConst(_signGravity, _scalePowerGravity);
            }
        }
        else if (gravity)
        {
            AddForceToConst(signGravity, scalePowerGravity);
        }
        _signGravity = signGravity;
        _scalePowerGravity = scalePowerGravity;
        _useGravity = gravity;
    }
    public void ActiveGravity(bool gravity)
    {
        if (_useGravity != gravity)
        {
            if (gravity)
            {
                AddForceToConst(_signGravity, _scalePowerGravity);
            }
            else
            {
                RemoveForceToConst(_signGravity, _scalePowerGravity);
            }
        }
        _useGravity = gravity;
    }

    public void AddForceToFrame(Vector3 dirFrame, float speedFrame)
    {
        _dirForceFrame += dirFrame * speedFrame;
    }

    public void AddForceToConst(Vector3 dirConst, float speedConst)
    {
        _dirForceConst += dirConst * speedConst;
    }

    public void AddMomentToFrame(Vector3 dirFrame, float speedFrame)
    {
        _dirMomentFrame += dirFrame * speedFrame;
    }

    public void AddMomentToConst(Vector3 dirConst, float speedConst)
    {
        _dirMomentConst += dirConst * speedConst;
    }

    public void RemoveForceToConst(Vector3 dirConst, float speedConst)
    {
        _dirForceConst -= dirConst * speedConst;
    }

    public void RemoveMomentToConst(Vector3 dirConst, float speedConst)
    {
        _dirMomentConst -= dirConst * speedConst;
    }

    void Update()
    {
        if (_useRigidbody)
        {
            ApplyForceRidigbody();
            ApplyMomentRidigbody();
        }

        if (_useCharacterController)
        {
            ApplyForceCharacterController();
            ApplyMomentCharacterController();
        }

        if (_useRawController)
        {
            ApplyForceRawController();
            ApplyMomentRawController();
        }
    }

    void ApplyForceRidigbody()
    {
        _rigidbody.AddForce(GetForce(_scalePowerForceFrame, _scalePowerForceConst));
    }

    void ApplyMomentRidigbody()
    {
        _rigidbody.rotation *= GetMoment(_scalePowerMomentFrame, _scalePowerMomentConst);
    }

    void ApplyForceCharacterController()
    {
        _characterController.Move(GetForce(_scalePowerForceFrame, _scalePowerForceConst));
    }

    void ApplyMomentCharacterController()
    {
        _characterController.transform.rotation *= GetMoment(_scalePowerMomentFrame, _scalePowerMomentConst);
    }

    void ApplyForceRawController()
    {
        _rawController.position += GetForce(_scalePowerForceFrame, _scalePowerForceConst);
    }

    void ApplyMomentRawController()
    {
        _rawController.rotation *= GetMoment(_scalePowerMomentFrame, _scalePowerMomentConst);
    }

    Vector3 GetForce(float scalePowerForceFrame, float scalePowerForceConst)
    {
        Vector3 force = _dirForceFrame * scalePowerForceFrame;
        Vector3 forceConst = _dirForceConst * Time.deltaTime * scalePowerForceConst;

        if(_useDebugForce)
        {
            Debug.Log("Next Force Frame" + _dirForceFrame);
            Debug.Log("Next Force Const" + _dirForceConst);
            Debug.Log("Next Force All" + (force + forceConst));
        }
        _dirForceFrame = new Vector3(0f, 0f, 0f);
        return force + forceConst;
    }

    Quaternion GetMoment(float scalePowerMomentFrame, float scalePowerMomentConst)
    {
        float deltaTime = Time.deltaTime;
        Quaternion moment = GetQuaternion(_dirMomentFrame, deltaTime, scalePowerMomentFrame);
        Quaternion momentConst = GetQuaternion(_dirMomentConst, deltaTime, scalePowerMomentConst);

        if (_useDebugMoment)
        {
            Debug.Log("Prev Moment Frame" + _dirMomentFrame);
            Debug.Log("Prev Moment Const" + _dirMomentConst);
            Debug.Log("Next Moment All" + (moment * momentConst));
        }
        _dirForceFrame = new Vector3(0f, 0f, 0f);

        return moment * momentConst;
    }

    Quaternion GetQuaternion(Vector3 dirMoment, float deltaTime, float scalePowerMoment)
    {
        Vector3 momentFrame = dirMoment * Time.deltaTime * scalePowerMoment;
        if (Mathf.Approximately(momentFrame.x, 0f) && Mathf.Approximately(momentFrame.y, 0f) && Mathf.Approximately(momentFrame.z, 0f))
        {
            return Quaternion.identity;
        }
        else
        {
            return Quaternion.Euler(momentFrame);
        }
    }

    public Vector3 GetPosition()
    {
        if (_useRigidbody)
        {
            return _rigidbody.position;
        }

        if (_useCharacterController)
        {
            return _characterController.transform.position;
        }

        if (_useRawController)
        {
            return _rawController.position;
        }
        return Vector3.zero;
    }

    public Vector3 GetForward()
    {
        if (_useRigidbody)
        {
            return _rigidbody.transform.forward;
        }

        if (_useCharacterController)
        {
            return _characterController.transform.forward;
        }

        if (_useRawController)
        {
            return _rawController.forward;
        }
        return Vector3.zero;
    }
}
