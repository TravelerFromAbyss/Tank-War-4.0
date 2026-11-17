using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Tank
{
    public class TankTurretScript : MonoBehaviour,  IActionMapUser
    {
        // Values
        public Sprite[] directionSprites;
        public float deltaTheta; // The angle from the tank body in counterclockwise direction, in degree
        public float dTheta = 200.0f;
        private float _theta;
        public int directionNum;
        [HideInInspector] public int spriteNum;

        public Vector3[] offsetVectors;

        public float recoilDistance = 0.3f;
        private Vector3 _recoilOffset = Vector3.zero;
        [SerializeField] private AnimationCurve recoilCurve;
    
        // Interactions
        public TankScript tank;
        public TankBodyScript tankBody;
    
        // Components
        public SpriteRenderer spriteRenderer;
    
        // Controls
        private InputActionMap _actionMap;
        private InputAction _rotate;

        private void OnEnable()
        {
            _actionMap = tank.tankActionMap;
            _rotate = _actionMap.FindAction("Rotate");
            _rotate.Enable();
        }

        private void OnDisable()
        {
            _rotate.Disable();
        }
    
        // Start is called before the first frame update
        private void Start()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            directionSprites = Resources.LoadAll<Sprite>("images/" + 
                                                         tank.spriteSeriesName + "/" + 
                                                         tank.spriteSeriesName + "_turret");
            spriteNum = directionSprites.Length;
        }

        // Update is called once per frame
        private void Update()
        {
            var targetPos = tankBody.transform.position +
                            offsetVectors[tankBody.directionNum] + 
                            _recoilOffset;
            transform.position = targetPos;
        
            // Find the sprite with angle closest to the turret angle, which is relatively fixed to the body
            var bodyAngle = tankBody.directionNum * 45.0f;
            // Debug.LogFormat("{0}, mod: {1}", bodyAngle + deltaTheta, (bodyAngle + deltaTheta) % 360.0f);
            _theta = (bodyAngle + deltaTheta + 360.0f) % 360.0f;
            directionNum = (int)System.Math.Round(_theta * spriteNum / 360.0f ) % spriteNum;
        
            spriteRenderer.sprite = directionSprites[directionNum];

        
            var rotDir = _rotate.ReadValue<float>();
            deltaTheta += rotDir * dTheta * Time.deltaTime;
            deltaTheta %= 360.0f;

        }

        public void Recoil(float recoilDuration, Vector3 fireDirection)
        {
            StartCoroutine(RecoilCoroutine(recoilDuration, fireDirection));
        }

        private IEnumerator RecoilCoroutine(float recoilDuration, Vector3 fireDirection)
        {
            for (var t = 0f; t < recoilDuration; t += Time.deltaTime)
            {
                var progress = Mathf.Clamp01(t / recoilDuration);
                var curveValue = recoilCurve.Evaluate(progress); 
                _recoilOffset = -fireDirection * (recoilDistance * curveValue);
                yield return null;
            }
                
            _recoilOffset = Vector3.zero;
        }

        public float GetTheta()
        {
            return _theta;
        }

        public void OnActionMapSwitched(string actionMapName)
        {
            Debug.Log($"Turret switching to {actionMapName}");
            var playerInput = GetComponentInParent<PlayerInput>();
            _rotate?.Disable();
            _rotate = playerInput.actions["Rotate"];
            _rotate?.Enable();
        }
    }
}
