using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MineScript : MonoBehaviour
{
    // Values
    public string spriteSeriesName;

    public float fadeDuration;
    public float fadeTimer;
    [SerializeField] private AnimationCurve fadeCurve;

    public bool exploded = false;
    
    // Interactions
    [HideInInspector] public GameObject creator;
    [SerializeField] private GameObject explosion;
    
    // Components
    public Collider2D mineCollider;
    public SpriteRenderer spriteRenderer;

    private void Awake()
    {
        explosion.SetActive(false);
    }
    
    // Start is called before the first frame update
    private void Start()
    {
        spriteRenderer.sprite = Resources.Load<Sprite>("images/" + spriteSeriesName + "/mine");
    }

    // Update is called once per frame
    private void Update()
    {
        if (fadeTimer <= fadeDuration)
        {
            var t = fadeTimer / fadeDuration;
            var col = spriteRenderer.color;
            col.a = fadeCurve.Evaluate(t);
            spriteRenderer.color = col;
            fadeTimer += Time.deltaTime;
        }
    }

    public void Initialize(GameObject tank, string spriteSeries)
    {
        creator =  tank;
        spriteSeriesName = spriteSeries;
    }

    private void OnTriggerEnter2D(Collider2D otherCollider)
    {
        if (otherCollider.CompareTag("Tank") && otherCollider.gameObject != creator)
        {
            if (spriteRenderer.enabled)
            {
                fadeTimer = fadeDuration + 0.1f;
                var col = spriteRenderer.color;
                col.a = 1.0f;
                spriteRenderer.color = col;
                Explode();
                var (damage, crit) = creator.GetComponent<Tank.TankScript>().GetDamage("mine");
                otherCollider.gameObject.GetComponent<Tank.TankScript>().TakeDamage(damage, transform.position, crit, "mine");
            }
            else if(!exploded)
            {
                exploded = true;
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Tank")) return;
        mineCollider.isTrigger = true;
        if (exploded) return;
        exploded = true;
        mineCollider.isTrigger = true;
    }
    
    private void Explode()
    {
        mineCollider.isTrigger = false;
        spriteRenderer.enabled = false;
        explosion.SetActive(true);
        Destroy(gameObject, 0.8f); 
    }
}
