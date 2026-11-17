using UnityEngine;
using UnityEngine.InputSystem;

namespace Tank
{
    public struct ShootContext
    {
        public int multiShoot;
        public float vampireRation;
        public bool tracing;
    }
        
    public class TankAttackScript : MonoBehaviour, IActionMapUser
    {
        // Values
        [Header("Times")]
        public float fireDelay = 0.2f, mineDelay = 0.5f;
        private float _fireCooldown, _mineCooldown;
        
        [Header("Position")]
        public Vector3 fireOffset = new Vector3(0f, 0.3f, 0.1f);

        public float muliShotSpacing = 0.5f;
    
        // Interactions
        [Header("Tank")]
        public GameObject tank;
        private TankScript _tankScript;
        private TankMoveScript _tankMove;
        public TankTurretScript turret;
        
        [Header("Weapon")]
        public GameObject bullet;
        public GameObject mine;
    
        // Controls
        [Header("Controls")]
        private InputActionMap _actionMap;
        private InputAction _fire;
        private InputAction _mine;


        private void OnEnable()
        {
            _tankMove = tank.GetComponent<TankMoveScript>();
            _tankScript = tank.GetComponent<TankScript>();

            _actionMap = _tankScript.tankActionMap;
            _fire = _actionMap.FindAction("Fire");
            _mine = _actionMap.FindAction("Mine");
            _fire.Enable();
            _mine.Enable();
        }

        private void OnDisable()
        {
            _fire.Disable();
            _mine.Disable();
        }
    
        // Start is called before the first frame update
        private void Start()
        {
            _fireCooldown = 0.0f;
            _mineCooldown = 0.0f;
        }

        // Update is called once per frame
        private void Update()
        {
            transform.position = turret.transform.position;
            _fireCooldown -= _fireCooldown > 0f ? Time.deltaTime : 0;
            _mineCooldown -= _mineCooldown > 0f ? Time.deltaTime : 0;

            if (_fire.IsPressed() && _fireCooldown <= 0f)
            {
                Fire();
                _fireCooldown = fireDelay;
            }
        
            if (_mine.IsPressed() && _mineCooldown <= 0f)
            {
                Mine();
                _mineCooldown = mineDelay;
            }
        }

        // ReSharper disable Unity.PerformanceAnalysis
        private void Fire()
        {
            if (_tankScript.ammunition <= 0) return;
            
            _tankScript.ammunition--;
            var dirAngle = turret.directionNum * 22.5f;

            var ctx = new ShootContext()
            {
                multiShoot = 1,
                vampireRation = 0,
                tracing = false
            };

            foreach (var s in _tankScript.states)
            {
                s.ApplyOnFire(ref ctx);
            }
            SpawnShell(dirAngle, ctx);
        }

        private void SpawnShell(float dirAngle, ShootContext ctx)
        {
            var num = ctx.multiShoot;

            for (var i = 0; i < num; i++)
            {
                Vector2 t = Quaternion.Euler(0, 0, dirAngle) * Vector2.right;
                var right = new Vector3(-t.y, t.x, 0);
                var spacingOffset = right * (i - 0.5f * (num - 1)) * muliShotSpacing;

                var bullet1 = Instantiate(bullet, transform.position + fireOffset + spacingOffset,
                    Quaternion.Euler(0, 0, dirAngle));
                bullet1.GetComponent<BulletScript>()
                    .Initialize(tank, _tankMove.rigidBody.velocity, dirAngle);
                
                turret.Recoil(fireDelay - 0.1f, new Vector3(Mathf.Cos(dirAngle * Mathf.Deg2Rad),  Mathf.Sin(dirAngle * Mathf.Deg2Rad) * 4.0f / 5, 0.0f));
            }
            
            
        }

        // ReSharper disable Unity.PerformanceAnalysis
        private void Mine()
        {
            if (_tankScript.mine <= 0) return;
            _tankScript.mine--;
            var pos = new Vector3(transform.position.x, transform.position.y, 2);
            var mine1 = Instantiate(mine, pos, Quaternion.identity);
            mine1.GetComponent<MineScript>().Initialize(tank, _tankScript.spriteSeriesName);
            
            _mineCooldown = mineDelay;
        }
    
        public void OnActionMapSwitched(string actionMapName)
        {
            Debug.Log($"Weapon switching to {actionMapName}");
            var playerInput = GetComponentInParent<PlayerInput>();
            _fire?.Disable();
            _mine?.Disable();
            _fire = playerInput.actions["Fire"];
            _mine = playerInput.actions["Mine"];
            _fire?.Enable();
            _mine?.Enable();
        }
    }
}
