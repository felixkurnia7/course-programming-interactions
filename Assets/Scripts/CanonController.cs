using Unity.Cinemachine;
using UnityEngine;

public class CanonController : MonoBehaviour
{
    [SerializeField]
    private Transform barrel;
    [SerializeField]
    private Transform projectileSpawn;
    [SerializeField]
    private Transform wheelFrontRight;
    [SerializeField]
    private Transform wheelFrontLeft;
    [SerializeField]
    private Transform wheelBackRight;
    [SerializeField]
    private Transform wheelBackLeft;

    public GameObject projectilePrefab;
    public float projectileForce = 50f;
    public float projectileTorque = 10f;
    public float shotDelay = 1f;

    public float aimSpeed = 10f;
    public float aimRotationMin = -10f;
    public float aimRotationMax = 10f;

    public float turnSpeed = 30f;
    public float turnRotationMin = -30f;
    public float turnRotationMax = 30f;

    private SimpleControls _simpleControls;
    private Vector2 _aimRoataion = Vector2.zero;
    private Vector2 _turnRotation;
    private Vector2 _wheelRoatation = Vector2.zero;
    [SerializeField] private bool isAimClamped = true;
    [SerializeField] private bool isTurnClamped = true;
    private float _lastShotTime;

    private void Awake()
    {
        _simpleControls = new SimpleControls();
        _turnRotation = transform.localEulerAngles;
        turnRotationMin += _turnRotation.y;
        turnRotationMax += _turnRotation.y;
    }

    private void OnEnable()
    {
        _simpleControls.Enable();
        _simpleControls.gameplay.fire.performed += ctx =>
        {
            Fire();
        };
        _simpleControls.gameplay.menu.performed += ctx =>
        {
            MenuManager.Instance.ToggleMenu();
        };
    }

    private void OnDisable()
    {
        _simpleControls.Disable();
    }

    private void Update()
    {
        Vector2 move = _simpleControls.gameplay.move.ReadValue<Vector2>();
        Aim(move.y);
        Turn(move.x);

        _lastShotTime += Time.deltaTime;
    }

    private void Aim(float aimDirection)
    {
        float scaledAimSpeed = aimSpeed * Time.deltaTime;
        float aimAmount = aimDirection * scaledAimSpeed;

        if (!isAimClamped)
        {
            _aimRoataion.x += aimAmount;
        }
        else
            _aimRoataion.x = Mathf.Clamp(_aimRoataion.x + aimAmount, aimRotationMin, aimRotationMax);
        
        barrel.localEulerAngles = _aimRoataion;
    }

    private void Turn(float turnDirection)
    {
        float scaledTurnSpeed = turnSpeed * Time.deltaTime;
        float turnAmount = turnDirection * scaledTurnSpeed;

        if (!isTurnClamped)
        {
            _turnRotation.y += turnAmount;
        }
        else
            _turnRotation.y = Mathf.Clamp(_turnRotation.y + turnAmount, turnRotationMin, turnRotationMax);

        transform.localEulerAngles = _turnRotation;

        _wheelRoatation.x = _turnRotation.y;
        wheelFrontLeft.localEulerAngles = -_wheelRoatation;
        wheelFrontRight.localEulerAngles = _wheelRoatation;
        wheelBackLeft.localEulerAngles = _wheelRoatation;
        wheelBackRight.localEulerAngles = -_wheelRoatation;
    }

    private void Fire()
    {
        if (_lastShotTime < shotDelay) return;

        _lastShotTime = 0f;
        var canonBall = Instantiate(projectilePrefab, projectileSpawn.position, projectileSpawn.rotation);
        var rigidbody = canonBall.GetComponent<Rigidbody>();
        rigidbody.AddTorque(Random.insideUnitSphere.normalized * projectileTorque, ForceMode.Impulse);
        rigidbody.AddForce(projectileSpawn.forward * projectileForce, ForceMode.Impulse);
    }
}
