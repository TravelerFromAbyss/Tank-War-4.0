using System.Globalization;
using TMPro;
using UnityEngine;

namespace Effects
{
    public class DamagePopup : MonoBehaviour
    {
        // Values
        [SerializeField] private AnimationCurve popUpCurve, fadeCurve;
        private Vector3 _oriPos;
        private float _timer;
        public float popupDistance = 5f, popupSize = 0.3f,
            popupDuration = 0.5f, fadeDuration = 1f,
            popupShake = 2f;

        private Color _textCol;
        private bool _crit;
    
        // Components
        public TextMeshPro textMesh;
    
        private void Awake()
        {
            textMesh = GetComponent<TextMeshPro>();
            _oriPos =  transform.position;
            _textCol = textMesh.color;
        }

        // Update is called once per frame
        private void Update()
        {
            _timer += Time.deltaTime;
            if (_timer <= popupDuration)
            {
                var progress = Mathf.Clamp01(_timer / popupDuration);
                var curveValue = popUpCurve.Evaluate(progress);
                transform.position = _oriPos + (popupDistance * curveValue) * new Vector3(
                    Random.Range(-popupShake, popupShake), 1f, 0f).normalized;
                transform.localScale = Vector3.one * (popupSize * curveValue * (_crit ? 1.5f : 1f)); 
            }
            else if  (_timer <= popupDuration + fadeDuration)
            {
                var progress = Mathf.Clamp01((_timer - popupDuration) / fadeDuration);
                var curveValue = fadeCurve.Evaluate(progress);
                _textCol.a = curveValue;
                textMesh.color = _textCol;
            }
            else
            {
                Destroy(gameObject);
            }

        }
    
    
        public static DamagePopup Create(Vector3 pos, float damage, bool crit, string type)
        {
            var damagePopupTransform = Instantiate(GameAssets.Instance.damagePopup, pos, Quaternion.identity);
            var damagePopup = damagePopupTransform.GetComponent<DamagePopup>();
            damagePopup.Initialize(damage, crit);
            return damagePopup;
        }
    
        private void Initialize(float damage, bool crit)
        {
            textMesh.SetText(Mathf.Round(damage).ToString(CultureInfo.InvariantCulture));
            _crit = crit;
        }
    }
}
