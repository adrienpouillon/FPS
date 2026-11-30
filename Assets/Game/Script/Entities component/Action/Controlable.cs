using NaughtyAttributes;
using UnityEngine;

public class Controlable : MonoBehaviour
{
    [SerializeField] float _scalePowerForceFrameRigidBody;
    [SerializeField] float _scalePowerForceFrameCharacterController;
    [SerializeField] float _speedForceFrame;
    [SerializeField] Vector3 _dirForceFrame;

    [SerializeField] float _scalePowerMomentFrameRigidBody;
    [SerializeField] float _scalePowerMomentFrameCharacterController;
    [SerializeField] float _speedMomentFrame;
    [SerializeField] Vector3 _dirMomentFrame;

    [SerializeField] float _scalePowerForceConstRigidBody;
    [SerializeField] float _scalePowerForceConstCharacterController;
    [SerializeField] float _speedForceConst;
    [SerializeField] Vector3 _dirForceConst;
    Vector3 _forceConst;

    [SerializeField] float _scalePowerMomentConstRigidBody;
    [SerializeField] float _scalePowerMomentConstCharacterController;
    [SerializeField] float _speedMomentConst;
    [SerializeField] Vector3 _dirMomentConst;
    Quaternion _momentConst;

    [SerializeField] bool _useRigidbody;
    [SerializeField, EnableIf(nameof(_useRigidbody))] Rigidbody _rigidbody;

    [SerializeField] bool _useCharacterController;
    [SerializeField, EnableIf(nameof(_useCharacterController))] CharacterController _characterController;

    void Reset()
    {
        _scalePowerForceFrameRigidBody = 1;
        _scalePowerForceFrameCharacterController = 1;
        _speedForceFrame = 0;
        _dirForceFrame = new Vector3(0f, 0f, 0f);

        _scalePowerMomentFrameRigidBody = 1;
        _scalePowerMomentFrameCharacterController = 1;
        _speedMomentFrame = 0;
        _dirMomentFrame = new Vector3(0f, 0f, 0f);

        _scalePowerForceConstRigidBody = 1;
        _scalePowerForceConstCharacterController = 1;
        _speedForceConst = 1;
        _dirForceConst = new Vector3(0f, 0f, 1f);

        _scalePowerMomentConstRigidBody = 1;
        _scalePowerMomentConstCharacterController = 1;
        _speedMomentConst = 1;
        _dirMomentConst = new Vector3(0f, 0f, 1f);

        _rigidbody = GetComponent<Rigidbody>();
        _useRigidbody = _rigidbody != null;

        _characterController = GetComponent<CharacterController>();
        _useCharacterController = _characterController != null;

    }

    void Awake()
    {
        if (_rigidbody == null) _rigidbody = null;
        if (_characterController == null) _characterController = null;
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
    }

    public void AddForceToFrame(float speedFrame, Vector3 dirFrame)
    {
        _speedForceFrame += speedFrame;
        _dirForceFrame += dirFrame;
    }

    public void AddForceToConst(float speedConst, Vector3 dirConst)
    {
        _speedForceConst += speedConst;
        _dirForceConst += dirConst;
        _forceConst = _dirForceConst * _speedForceConst;
    }

    public void RemoveForceToConst(float speedConst, Vector3 dirConst)
    {
        _speedForceConst -= speedConst;
        _dirForceConst -= dirConst;
        _forceConst = _dirForceConst * _speedForceConst;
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
        }
    }

    void ApplyForceRidigbody()
    {
        Vector3 force;
        if (_speedForceFrame != 0f)
        {
            force = _dirForceFrame * _speedForceFrame * Time.deltaTime * _scalePowerForceFrameRigidBody;
            _speedForceFrame = 0f;
            _dirForceFrame = new Vector3(0f, 0f, 0f);
        }
        else
        {
            force = new Vector3(0f, 0f, 0f);
        }

        Vector3 forceConst = _forceConst * Time.deltaTime * _scalePowerForceConstRigidBody;
        Vector3 forceAll = force + forceConst;
        _rigidbody.AddForce(forceAll);
    }

    void ApplyMomentRidigbody()
    {
        Quaternion moment;
        if (_speedForceFrame != 0f)
        {
            moment = Quaternion.Euler(_dirMomentFrame * _speedMomentFrame * Time.deltaTime * _scalePowerMomentFrameRigidBody);
            _speedForceFrame = 0f;
            _dirForceFrame = new Vector3(0f, 0f, 0f);
        }
        else
        {
            moment = Quaternion.identity;
        }

        Quaternion momentConst = _momentConst * Time.deltaTime * _scalePowerMomentConstRigidBody;
        Quaternion momentAll = moment + momentConst;
        _rigidbody.MoveRotation(momentAll);
    }

        void ApplyForceCharacterController()
    {
        Vector3 translate = _dirForceFrame * _speedForceFrame * Time.deltaTime * _scalePowerForceFrameCharacterController;
        Vector3 translateConst = _forceConst * Time.deltaTime * _scalePowerForceConstCharacterController;
        Vector3 translateAll = translate + translateConst;
        _characterController.Move(translateAll);
    }
}
