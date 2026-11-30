using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletScript : MonoBehaviour
{
    // Values
    public float thrustMag = 100.0f, vDesired = 10.0f, launchSpeed = 5.0f, thrustDelay = 2f;
    
    private Vector2 _initialVelocity, _thrust;
    private float _resistanceCo, _theta;
    private bool _isThrusting;
    private Transform _tracingTarget;
    private float _vampireRation;
    private bool _exploded;
    public float colliderRelativeXOffset;
    public float colliderAbsoluteYOffset;
    [SerializeField] private Sprite vampireSprite;
    
    // Interactions
    [HideInInspector] public GameObject creator;
    [SerializeField] private ParticleSystem thrustParticles;
    [SerializeField] private GameObject explosion;
    
    // Components
    public Rigidbody2D rigidBody;
    public Collider2D bulletCollider;
    public SpriteRenderer spriteRenderer;
    
    private void Awake()
    {
        // Ensure particles are OFF when the bullet is spawned
        thrustParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        explosion.SetActive(false);
    }
    
    // Start is called before the first frame update
    private void Start()
    {
        rigidBody = GetComponent<Rigidbody2D>();
        bulletCollider = GetComponent<Collider2D>();
        bulletCollider.enabled = false;
        
        var thetaInRad = _theta * Mathf.Deg2Rad;
        bulletCollider.offset = new Vector2(colliderAbsoluteYOffset * Mathf.Sin(thetaInRad) + colliderRelativeXOffset,  
            colliderAbsoluteYOffset * Mathf.Cos(thetaInRad));
        
        bulletCollider.enabled = true;
        
        _resistanceCo = thrustMag / vDesired;
        rigidBody.velocity = (new Vector2(Mathf.Cos(_theta * Mathf.Deg2Rad), Mathf.Sin(_theta * Mathf.Deg2Rad))) * launchSpeed + 
                             _initialVelocity;
        
        Invoke(nameof(ApplyThrust), thrustDelay);
    }

    // Update is called once per frame
    private void Update()
    {
        var thetaInRad = _theta * Mathf.Deg2Rad;
        bulletCollider.offset = new Vector2(colliderAbsoluteYOffset * Mathf.Sin(thetaInRad) + colliderRelativeXOffset,  
                                            colliderAbsoluteYOffset * Mathf.Cos(thetaInRad));
    }

    private void FixedUpdate()
    {
        if (_tracingTarget != null)
            SteerTowardsTarget();

        var reducedTheta = Mathf.Atan2(Mathf.Sin(_theta * Mathf.Deg2Rad) * 4.0f / 5, Mathf.Cos(_theta * Mathf.Deg2Rad));
        _thrust = (new Vector2(Mathf.Cos(reducedTheta), Mathf.Sin(reducedTheta))) * (_isThrusting ? thrustMag: 0.0f);
        
        transform.rotation = Quaternion.Euler(0, 0, reducedTheta * Mathf.Rad2Deg);
        var resistance = -_resistanceCo * rigidBody.velocity;

        rigidBody.AddForce(_thrust + resistance);
    }

    private void SteerTowardsTarget()
    {
        var offset = (Vector2)_tracingTarget.position - rigidBody.position;
        var velocity = rigidBody.velocity;
        if (offset.sqrMagnitude < 0.000001f || velocity.sqrMagnitude < 0.000001f) return;

        var heading = Mathf.Atan2(velocity.y, velocity.x) * Mathf.Rad2Deg;
        var desired = Mathf.Atan2(offset.y, offset.x) * Mathf.Rad2Deg;
        var angleDifference = Mathf.DeltaAngle(heading, desired);
        if (Mathf.Abs(angleDifference) > 60f) return;
        var angle = heading + angleDifference * 0.05f;
        var radians = angle * Mathf.Deg2Rad;
        var direction = new Vector2(Mathf.Cos(radians), Mathf.Sin(radians));
        rigidBody.velocity = direction * velocity.magnitude;

        // Convert world heading back to the angle used by the projected thrust and sprite.
        _theta = Mathf.Atan2(direction.y * 5f / 4f, direction.x) * Mathf.Rad2Deg;
    }

    private void OnTriggerEnter2D(Collider2D otherCollider)
    {
        if (_exploded) return;

        if (otherCollider.CompareTag("Edge"))
        {
            Explode();
        }

        if (otherCollider.CompareTag("Obstacles"))
        {
            var obsType = otherCollider.gameObject.GetComponent<Destructible.Destructible>().type;
            if (obsType == "shrub") return;
            Explode();
        }

        if (otherCollider.CompareTag("Tank"))
        {
            var tank =  otherCollider.gameObject;
            if (tank == creator) return;
            
            if (creator == null)
            {
                Explode();
                return;
            }
            var attacker = creator.GetComponent<Tank.TankScript>();
            var (damage, crit) = attacker.GetDamage("bullet");
            damage *= (rigidBody.velocity - tank.GetComponent<Rigidbody2D>().velocity).magnitude / vDesired * 1.1f;
            tank.GetComponent<Tank.TankScript>().TakeDamage(damage, transform.position, crit, "bullet", attacker, _vampireRation);
            Explode();
        }

        if (otherCollider.CompareTag("Bullet"))
        {
            var tank =  otherCollider.GetComponent<BulletScript>().creator;
            if (tank == creator) return;
            Explode();
        }
    }
    
    public void Initialize(GameObject tank, Vector2 initVelocity, float angle, Transform tracingTarget = null, float vampireRation = 0f)
    {
        _tracingTarget = tracingTarget;
        _vampireRation = vampireRation;
        creator = tank;
        _initialVelocity = initVelocity;
        _theta = angle;
        if (_vampireRation > 0f && vampireSprite != null)
        {
            spriteRenderer.sprite = vampireSprite;
        }
    }
    
    private void ApplyThrust()
    {
        if (!spriteRenderer.enabled) return;
        _isThrusting = true;
        // bulletCollider.enabled = true;
        if (thrustParticles != null && !thrustParticles.isPlaying)
            thrustParticles.Play();
    }

    private void Explode()
    {
        _exploded = true;
        bulletCollider.enabled = false;
        _tracingTarget = null;
        _isThrusting = false;
        rigidBody.velocity = Vector2.zero;
        spriteRenderer.enabled = false;
        thrustParticles.Stop();
        explosion.SetActive(true);
        Destroy(gameObject, 0.4f);
    }
}
