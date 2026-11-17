using UnityEngine;

namespace Tank.Ghost
{
    public class TurretGhostScript : MonoBehaviour
    {
        // Interactions
        private TankGhostScript _ghostScript;
        
        // Components
        public SpriteRenderer spriteRenderer;
        
        // Start is called before the first frame update
        private void Start()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            _ghostScript = GetComponentInParent<TankGhostScript>();
        }
        
        public void Initialize(SpriteRenderer sr, Vector3 position)
        {
            spriteRenderer.sprite = sr.sprite;
            transform.position = position;
        }

        // Update is called once per frame
        private void Update()
        {
            var t = _ghostScript.fadeTimer / _ghostScript.fadeDuration;
            var col = spriteRenderer.color;
            col.a = Mathf.Lerp(1f, 0f, t);
            spriteRenderer.color = col;
        }
    }
}
