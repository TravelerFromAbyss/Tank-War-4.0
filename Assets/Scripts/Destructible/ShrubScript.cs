using UnityEngine;

namespace Destructible
{
    public class ShrubScript : Destructible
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

        private new void OnTriggerEnter2D(Collider2D otherCollider)
        {
            if (otherCollider.CompareTag("Bullet")) return;
            base.OnTriggerEnter2D(otherCollider);
        }
        
        private void OnDestroy()
        {
            if (mapGenerator == null) return;
            var mapScript = mapGenerator.GetComponent<MapGeneration>();
            mapScript.UpdateCurrentMap(position[0], position[1], 's', ' ');
        }
    }
}
