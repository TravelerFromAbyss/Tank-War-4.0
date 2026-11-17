using UnityEngine;

namespace Destructible
{
    public class Destructible: MonoBehaviour
    {
        // Values
        public string type;
        public float maxHealth;
        public float health;
        public int[] position = new int[2];
        public Sprite[] sprites;
        protected int spriteNum;
        
        // Interactions
        public GameObject creator;
        
        // Components
        public SpriteRenderer surfaceSpriteRenderer, 
                              sideSpriteRenderer;

        protected void Start()
        {
            sprites = Resources.LoadAll<Sprite>("images/destructible/" + type);
            spriteNum = sprites.Length;
            // var childSpriteRenderer = GetComponentsInChildren<SpriteRenderer>();
            // surfaceSpriteRenderer = childSpriteRenderer[0];
            // sideSpriteRenderer = childSpriteRenderer[1];
        }
        
        protected void Update()
        {
            if (health <= 0)
            {
                Destroy(gameObject);
            }
        }

        public void Initialize(int i, int j, string tp, float maxHp, GameObject obj)
        {
            position[0] = i; position[1] = j;
            type = tp;
            maxHealth = maxHp;
            health = maxHealth;
            creator = obj;
        }

        protected void OnTriggerEnter2D(Collider2D otherCollider)
        {
            if (otherCollider.CompareTag("Bullet"))
            {
                var bulletCreator = otherCollider.gameObject.GetComponent<BulletScript>().creator;
                if (bulletCreator != gameObject)
                    health -= bulletCreator.GetComponent<Tank.TankScript>().GetDamage("bullet").Key;
            }
        }
    }
}