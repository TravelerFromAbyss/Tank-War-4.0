using UnityEngine;

namespace Tank.Ghost
{
    public class TankGhostScript : MonoBehaviour
    {
        // Values
        public float fadeDuration = 0.5f;
        public float fadeTimer;
        
        // Interactions
        public BodyGhostScript bodyGhost;
        public TurretGhostScript turretGhost;
        
        // Start is called before the first frame update
        private void Start()
        {
            fadeTimer = 0.0f;
        }
        
        // ReSharper disable Unity.PerformanceAnalysis
        public void Initialize(GameObject body, GameObject turret)
        {
            var bodySr = body.GetComponent<SpriteRenderer>();
            var bodyPos = body.transform.position;
            bodyGhost.Initialize(bodySr, bodyPos);
            
            var turretSr =  turret.GetComponent<SpriteRenderer>();
            var turretPos = turret.transform.position;
            turretGhost.Initialize(turretSr, turretPos);
        }

        // Update is called once per frame
        private void Update()
        {
            fadeTimer += Time.deltaTime;
            if (fadeTimer >=  fadeDuration)
                Destroy(gameObject);
        }
    }
}
