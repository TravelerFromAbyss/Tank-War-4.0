using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Tank
{
    public interface IActionMapUser
    {
        void OnActionMapSwitched(string actionMapName);
    }

    public class TankScript : MonoBehaviour
    {
        // Values
        [Header("HP and Resources")]
        public float maxHp = 1000.0f;
        public float hp;
        public int  maxAmmunition = 80;
        public int ammunition;
        public int maxMine = 10;
        public int mine;

        [Header("Movement")]
        public int initDirNum;
        public string actionMapName;
        public string spriteSeriesName;

        [Header("Fight")]
        private readonly Dictionary<string, float> _damagePercent = new Dictionary<string, float>
        {
            {"bullet", 0.2f},
            {"mine", 1.0f}
        };
        public float baseAtk = 100.0f;
        public float atkStability = 10f;
        public float baseCritRate = 0.05f;
        public float baseCritDam = 0.5f;
        public float baseDef = 0f;
        public float baseSpeed = 13f;
        public List<States.State> states = new List<States.State>();
        
        // Interactions
        [Header("Interactions")]
        public TankMoveScript moveScript;
        public TankBodyScript bodyScript;
        public TankTurretScript turretScript;
        public TankAttackScript attackScript;
        
        // Components
        [Header("Components")]
        private SpriteRenderer[] _sprites;
        private readonly Material[] _materials = new Material[2];
        
        // Controls
        [Header("Controls")]
        public PlayerInput playerInput;
        public InputActionAsset inputActionAsset;
        public InputActionMap tankActionMap;
        
        
        private void OnDestroy()
        {
            // Clean up the action map when destroyed
            tankActionMap?.Disable();
        }
        
        // Start is called before the first frame update
        private void Start()
        {
            hp = maxHp;
            ammunition = maxAmmunition;
            mine = 2;
            
            tankActionMap = inputActionAsset.FindActionMap(actionMapName);
            tankActionMap.Enable();

            _sprites = GetComponentsInChildren<SpriteRenderer>();
            _materials[0] = _sprites[0].material;
            _materials[1] = _sprites[1].material;
            
            moveScript.enabled = true;
            bodyScript.enabled = true;
            turretScript.enabled = true;
            attackScript.enabled = true;
        }
        
        // Update is called once per frame
        private void Update()
        {
            for (var i = states.Count - 1; i >= 0; i--)
            {
                var s = states[i];
                if (s.Tick(Time.deltaTime) <= 0)
                {
                    RemoveState(i);
                }
            }
        }

        // Initialization
        public void Initialize(int dirNum, string actionMap, string spriteName)
        {
            initDirNum = dirNum;
            actionMapName = actionMap;
            spriteSeriesName = spriteName;
        }

        // Game Interactions
        public void TakeDamage(float damage, Vector3 pos, bool crit, string type,
            TankScript attacker = null, float vampireRation = 0f)
        {
            if (hp <= 0f) return;
            var hpBefore = hp;
            hp -= damage * (20f / (20f + GetDef()));
            var hpLost = hpBefore - Mathf.Max(0f, hp);
            if (AllowsLifeSteal(type) && hpLost > 0f && vampireRation > 0f &&
                attacker != null && attacker != this && attacker.hp > 0f)
            {
                var recovery = Mathf.Min(hpLost * vampireRation, attacker.GetMaxHp() - attacker.hp);
                if (recovery > 0f) attacker.HpRecover(recovery);
            }
            Effects.DamagePopup.Create(pos, damage, crit, type);
            StartCoroutine(FlashEffect());
            if (hp <= 0) Defeated();
        }

        private static bool AllowsLifeSteal(string type)
        {
            return type == "bullet";
        }

        public void HpRecover(float hpAdd)
        {
            hp = Mathf.Clamp(hp + hpAdd, 0f, GetMaxHp());
            Effects.RecoverPopup.Create(transform.position, hpAdd);
        }

        public void ResourceAdd(int addition, string tp)
        {
            var type = GetType();
            // Get the field info for the field name
            var obj = type.GetField(tp, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            var objMax = type.GetField("max" + char.ToUpper(tp[0]) + tp[1..], BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            if (obj == null || objMax == null) return;
            
            // Set the field value
            var newVal = Mathf.Clamp((int)obj.GetValue(this) + addition, 0, (int)objMax.GetValue(this));
            obj.SetValue(this, Convert.ChangeType(newVal, obj.FieldType));
            // Wait for impletion;
        }

        private void Defeated()
        {
            Destroy(gameObject);
        }
        
        // States control
        public void AddState(States.State s)
        {
            states.Add(s);
            s.OnAdd();
        }

        public void RemoveState(int index)
        {
            states[index].OnRemove();
            states.RemoveAt(index);
        }
        
        // Get Values
        public KeyValuePair<float, bool> GetDamage(string type)
        {
            var random = new System.Random();
            var damage = _damagePercent[type] * GetAtk() * (1 + (float)(random.NextDouble() - 0.5) * (2 / atkStability));
            var crit = random.NextDouble() <= GetCritRate();
            damage *= 1 + (crit ? GetCritDam() : 0);
            
            return new KeyValuePair<float, bool>(damage, crit);
        }

        private float GetAtk()
        {
            return (baseAtk + states.Sum(s => s.AddAtk)) * (1.0f + states.Sum(s => s.AddAtkPercent));
        }
        
        private float GetMaxHp()
        {
            return (maxHp + states.Sum(s => s.AddHp)) * (1.0f + states.Sum(s => s.AddHpPercent));
        }

        private float GetDef()
        {
            return (baseDef + states.Sum(s => s.AddDef)) * (1.0f + states.Sum(s => s.AddDefPercent));
        }

        public float GetSpeed()
        {
            return (baseSpeed + states.Sum(s => s.AddSpeed)) * (1.0f + states.Sum(s => s.AddSpeedPercent));
        }

        private float GetCritRate()
        {
            return baseCritRate + states.Sum(s => s.AddCritRate);
        }

        private float GetCritDam()
        {
            return baseCritDam + states.Sum(s => s.AddCritDam);
        }
        
        // Effects
        private IEnumerator FlashEffect()
        {
            for (var i = 0; i < _sprites.Length; i++)
            {
                _materials[i].color += new Color(0.8f, 0.8f, 0.8f, 0.0f);
            }

            yield return new WaitForSeconds(0.1f);

            for (var i = 0; i < _sprites.Length; i++)
            {
                _materials[i].color -= new Color(0.8f, 0.8f, 0.8f, 0.0f);
            }
        }
    }
}
