using UnityEngine;

namespace Destructible
{
    public class RockScript : Destructible
    {
        
        // Interaction
        public GameObject mapGenerator; 
            
        // Start is called before the first frame update
        private new void Start()
        {
            base.Start();
            mapGenerator = creator;
        }

        // Update is called once per frame
        private new void Update()
        {
            base.Update();
        }

        private void OnDestroy()
        {
            if (mapGenerator == null) return;
            var mapScript = mapGenerator.GetComponent<MapGeneration>();
            mapScript.UpdateCurrentMap(position[0], position[1], 'r', ' ');
        }
        
        private new void OnTriggerEnter2D(Collider2D otherCollider)
        {
            base.OnTriggerEnter2D(otherCollider);
            
            if (health <= 0) return;
            var num = (spriteNum - (int)Mathf.Ceil(spriteNum * (health / maxHealth))) / 2;
            surfaceSpriteRenderer.sprite = sprites[10 + num];
            sideSpriteRenderer.sprite = sprites[num];
        }
    }
}
