using Tank.Ghost;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Tank
{
    public class TankMoveScript : MonoBehaviour
    {
        // Values
        [Header("Movement")]
        public float a0 = 3f;
        public float moveDelayTime = 0.2f;
        public float ghostDelay = 0.1f;
        private Vector2 _direction;
        private float _ghostCoolDown;
        private Vector2 _preDir;
        [HideInInspector] public int directionNum;

        [Header("Dodge")] 
        public float dodgeDelay = 3.0f;
        public float dodgeForce = 3.0f;
        private float _dodgeCoolDown;

        // Interactions
        [Header("Interactions")]
        public TankScript tank;
        public GameObject tankGhost;
        public GameObject tankBody;
        public GameObject tankTurret;
    
        // Components
        [Header("Components")]
        public Rigidbody2D rigidBody;
        public Collider2D[] colliders;

        // Controls
        [Header("Controls")]
        [SerializeField] private PlayerInput playerInput;
        private InputActionMap _actionMap;
        private InputAction _move;
        private InputAction _dodge;


        private void OnEnable()
        {
            playerInput = GetComponent<PlayerInput>();

            _actionMap = tank.tankActionMap;
            _move = _actionMap.FindAction("Move");
            _dodge = _actionMap.FindAction("Dodge");
            _move.Enable();
            _dodge.Enable();
        }

        private void OnDisable()
        {
            _move.Disable();
            _dodge.Disable();
        }

        // Start is called before the first frame update
        private void Start()
        {
            rigidBody = GetComponent<Rigidbody2D>();
            colliders = GetComponents<Collider2D>();
        
            foreach (var col in colliders)
            {
                col.enabled = false;
            }
            colliders[tank.initDirNum].enabled = true;
            directionNum = tank.initDirNum;
            _direction = Vector2.zero;
        }

        // Update is called once per frame
        private void Update()
        {
            _preDir = _move.ReadValue<Vector2>();
            _preDir.Normalize(); 
            var angle = Mathf.Atan2(_preDir.y, _preDir.x) * Mathf.Rad2Deg;

            if (_dodge.ReadValue<float>() > 0 && _dodgeCoolDown <= 0f)
            {
                Dodge();
            }
            else if (_dodgeCoolDown <= dodgeDelay - moveDelayTime)
            {
                if (_preDir != Vector2.zero){
                    directionNum = ((int)angle + 360) / 45 % 8;
                
                    foreach (var col in colliders)
                    {
                        col.enabled = false;
                    }
                    colliders[directionNum].enabled = true;
                }
                _direction = _preDir * new Vector2(1.0f, 4.0f / 5);
            }
        
            if (_dodgeCoolDown > 0.0f)
            {
                _dodgeCoolDown -= Time.deltaTime;
            }
        }

        private void FixedUpdate()
        {
            rigidBody.velocity += (_direction * tank.GetSpeed() - rigidBody.velocity) * (a0 * Time.fixedDeltaTime);
            if (rigidBody.velocity.magnitude > 26.0f && _ghostCoolDown <= 0f)
            {
                var ghost = Instantiate(tankGhost, transform.position, Quaternion.identity);
                ghost.GetComponent<TankGhostScript>().Initialize(tankBody, tankTurret);
                _ghostCoolDown = ghostDelay;
            }
            if (_ghostCoolDown > 0f)
                _ghostCoolDown -= Time.deltaTime;;
        }

        private void Dodge()
        {
            if (_preDir == Vector2.zero) return;
            rigidBody.AddForce(_preDir * new Vector2(1.0f, 4.0f / 5) * dodgeForce, ForceMode2D.Impulse);
            _dodgeCoolDown = dodgeDelay;
        }
    
        public void SwitchActionMap(string actionMapName)
        {
            Debug.Log($"Move switching to {actionMapName}");
            playerInput.SwitchCurrentActionMap(actionMapName);
            _move?.Disable();
            _dodge?.Disable();
            _move = playerInput.actions["Move"];
            _dodge = playerInput.actions["Dodge"];
            _move?.Enable();
            _dodge?.Enable();
        }
    }
}
