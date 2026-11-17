using System.Globalization;
using TMPro;
using UnityEngine;

namespace Effects
{
    public class RecoverPopup : MonoBehaviour
    {
        // Values
        private Vector3 _oriPos;
        private float _timer;

        public float popupDistance = 5f,
                     popupSize = 0.3f,
                     popupDuration = 0.5f;

        private Color _textCol;
    
        // Components
        public TextMeshPro textMesh;
    
        private void Awake()
        {
            textMesh = GetComponent<TextMeshPro>();
            _oriPos =  transform.position;
            _textCol = textMesh.color;
            transform.localScale = Vector3.one * popupSize;
        }

        // Update is called once per frame
        private void Update()
        {
            _timer += Time.deltaTime;
            if (_timer <= popupDuration)
            {
                var progress = Mathf.Clamp01(_timer / popupDuration);
                transform.position = _oriPos + Vector3.up * (popupDistance * progress) ;
                _textCol.a = 1 - progress;
                textMesh.color = _textCol;
            }
            else
            {
                Destroy(gameObject);
            }
        }
    
    
        public static RecoverPopup Create(Vector3 pos, float recover)
        {
            var recoverPopupTransform = Instantiate(GameAssets.Instance.recoverPopup, pos, Quaternion.identity);
            var recoverPopup = recoverPopupTransform.GetComponent<RecoverPopup>();
            recoverPopup.Initialize(recover);
            return recoverPopup;
        }
    
        private void Initialize(float recover)
        {
            textMesh.SetText("+" + Mathf.Round(recover).ToString(CultureInfo.InvariantCulture));
        }
    }
}
