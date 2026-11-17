using UnityEngine;

namespace Tank
{
    public class TankBodyScript : MonoBehaviour
    {
        // Values
        public Sprite[] directionSprites;
        public int directionNum;

        // Interactions
        public TankScript tank;
        public TankMoveScript tankMove;

        // Components
        public SpriteRenderer spriteRenderer;

        // Start is called before the first frame update
        private void Start()
        {
            directionSprites = Resources.LoadAll<Sprite>("images/" + 
                                                         tank.spriteSeriesName + "/" + 
                                                         tank.spriteSeriesName + "_body");
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        // Update is called once per frame
        private void Update()
        {
            directionNum = tankMove.directionNum;
            spriteRenderer.sprite = directionSprites[directionNum];
        }
    }
}

