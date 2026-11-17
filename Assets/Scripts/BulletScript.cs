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
    public float colliderRelativeXOffset;
    public float colliderAbsoluteYOffset;
    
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
        var reducedTheta = Mathf.Atan2(Mathf.Sin(_theta * Mathf.Deg2Rad) * 4.0f / 5, Mathf.Cos(_theta * Mathf.Deg2Rad));
        _thrust = (new Vector2(Mathf.Cos(reducedTheta), Mathf.Sin(reducedTheta))) * (_isThrusting ? thrustMag: 0.0f);
        
        transform.rotation = Quaternion.Euler(0, 0, reducedTheta * Mathf.Rad2Deg);
        var resistance = -_resistanceCo * rigidBody.velocity;

        rigidBody.AddForce(_thrust + resistance);
    }

    private void OnTriggerEnter2D(Collider2D otherCollider)
    {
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
            
            bulletCollider.isTrigger = false;
            var (damage, crit) = creator.GetComponent<Tank.TankScript>().GetDamage("bullet");
            damage *= (rigidBody.velocity - tank.GetComponent<Rigidbody2D>().velocity).magnitude / vDesired * 1.1f;
            tank.GetComponent<Tank.TankScript>().TakeDamage(damage, transform.position, crit, "bullet");
            Explode();
        }

        if (otherCollider.CompareTag("Bullet"))
        {
            var tank =  otherCollider.GetComponent<BulletScript>().creator;
            if (tank == creator) return;
            Explode();
        }
    }
    
    public void Initialize(GameObject tank, Vector2 initVelocity, float angle)
    {
        creator = tank;
        _initialVelocity = initVelocity;
        _theta = angle;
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
        _isThrusting = false;
        rigidBody.velocity = Vector2.zero;
        spriteRenderer.enabled = false;
        thrustParticles.Stop();
        explosion.SetActive(true);
        Destroy(gameObject, 0.4f);
    }
}
