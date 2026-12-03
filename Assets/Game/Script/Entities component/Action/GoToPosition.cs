using NaughtyAttributes;
using UnityEngine;

public class GoToPosition : MonoBehaviour
{
    Vector3 _startPos;

    [SerializeField] bool _startMove;
    [SerializeField] Clock _clock;

    //2D
    [SerializeField] bool _use2D;
    [SerializeField, EnableIf(nameof(_use2D))] RectTransform _targetTransform2D;
    [SerializeField, EnableIf(nameof(_use2D))] bool _useFixPosition2D;
    private bool Use2DFix => _use2D && _useFixPosition2D;
    private bool Use2DNotFix => _use2D && _useFixPosition2D == false;
    [SerializeField, EnableIf(nameof(_use2D))] Vector2 _offsetToFinalPos2D;
    [SerializeField, EnableIf(nameof(Use2DFix))] Vector2 _goalPos2D;
    [SerializeField, EnableIf(nameof(Use2DNotFix))] RectTransform _finalPosWithTransform2D;

    //3D
    [SerializeField] bool _use3D;
    [SerializeField, EnableIf(nameof(_use3D))] Transform _targetTransform3D;
    [SerializeField, EnableIf(nameof(_use3D))] bool _useFixPosition3D;
    private bool Use3DFix => _use3D && _useFixPosition3D;
    private bool Use3DNotFix => _use3D && _useFixPosition3D == false;
    [SerializeField, EnableIf(nameof(_use3D))] Vector3 _offsetToFinalPos3D;
    [SerializeField, EnableIf(nameof(Use3DFix))] Vector3 _goalPos3D;
    [SerializeField, EnableIf(nameof(Use3DNotFix))] Transform _finalPosWithTransform3D;

    public Vector3 GoalPosAll
    {
        get
        {
            if(_use2D)
            {
                return GoalPos2D;
            }
            if(_use3D)
            {
                return GoalPos3D;
            }
            return new Vector3();
        }
    }

    public Vector3 FinalPosAll
    {
        get
        {
            if (_use2D)
            {
                return FinalPos2D;
            }
            if (_use3D)
            {
                return FinalPos3D;
            }
            return new Vector3();
        }
    }

    public Vector3 CurrentPosAll
    {
        get
        {
            if (_use2D)
            {
                return CurrentPos2D;
            }
            if (_use3D)
            {
                return CurrentPos3D;
            }
            return new Vector3();
        }
        set
        {
            if (_use2D)
            {
                CurrentPos2D = new Vector2(value.x, value.y);
            }
            if (_use3D)
            {
                CurrentPos3D = value;
            }
        }
    }

    public Vector2 GoalPos2D
    {
        get
        {
            if (Use2DFix)
            {
                return _goalPos2D;
            }
            else
            {
                return _finalPosWithTransform2D.position;
            }
        }
    }
    public Vector3 GoalPos3D
    {
        get
        {
            if (Use3DFix)
            {
                return _goalPos3D;
            }
            else
            {
                return _finalPosWithTransform3D.position;
            }
        }
    }
    public Vector2 FinalPos2D => GoalPos2D + _offsetToFinalPos2D;
    public Vector3 FinalPos3D => GoalPos3D + _offsetToFinalPos3D;

    public Vector2 CurrentPos2D
    {
        get { return _targetTransform2D.position; }
        set { _targetTransform2D.position = value; }
    }
    public Vector3 CurrentPos3D
    {
        get {  return _targetTransform3D.position; }
        set {  _targetTransform3D.position = value; }
    }

    public Vector3 StartPos => _startPos;

    public bool StartMove
    {
        get { return _startMove; }
        set
        {
            if(value)
            {
                if (_startMove)
                {
                    _startMove = value;
                    _clock.ResetClock();
                    _clock.OnFinish += End;
                    _startPos = CurrentPosAll;
                }
            }
            else { _startMove = value; }
        }
    }

    public float ProcessTime => _clock.TimeProcess;

    void Reset()
    {
        _startMove = false;

        _use2D = false;
        _targetTransform2D = null;
        _useFixPosition2D = true;
        _offsetToFinalPos2D = new Vector2(0f,0f);
        _goalPos2D = new Vector2(0f,0f);
        _finalPosWithTransform2D = null;

        //3D
        _use3D = true;
        _targetTransform3D = null;
        _useFixPosition3D = true;
        _offsetToFinalPos3D = new Vector3(0f,0f,0f);
        _goalPos3D = new Vector3(1f, 0f, 0f);
        _finalPosWithTransform3D = null;
}

    // Update is called once per frame
    void Update()
    {
        if(_startMove)
        {
            Vector3 currentPos = Vector3.Lerp(StartPos, FinalPosAll, ProcessTime);
            CurrentPosAll = currentPos;
        }
    }

    void End()
    {
        _startMove = false;
        _clock.OnFinish -= End;
        CurrentPosAll = FinalPosAll;
    }
}
