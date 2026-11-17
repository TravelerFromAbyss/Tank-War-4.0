using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ColorUtility = UnityEngine.ColorUtility;

namespace UI
{
    public class PickupProcessScript : MonoBehaviour
    {
        // Values
        [Header("Values")] public float process;
        public float animTime = 0.3f;
        public float moveOffset = 30f;
        private Vector2 _basePosition;
        public bool ending;

        // Interactions
        [Header("Interactions")] public Image radialIndicator;
        public Image radialEdge;

        // Components
        [Header("Components")] public RectTransform rect;


        // Start is called before the first frame update
        private void Start()
        {
            process = 0;
            ending = false;
            _basePosition = rect.anchoredPosition;
            StartCoroutine(AnimateIn());
        }

        // Update is called once per frame
        private void Update()
        {
            radialIndicator.fillAmount = process;
        }

        private IEnumerator AnimateIn()
        {
            var startPos = _basePosition;
            var endPos = _basePosition + new Vector2(0, moveOffset);

            Color startColorI = radialIndicator.color, startColorE = radialEdge.color;
            startColorI.a = startColorE.a = 0f;
            Color endColorI = radialIndicator.color, endColorE = radialEdge.color;

            rect.anchoredPosition = startPos;
            radialIndicator.color = startColorI;
            radialEdge.color = startColorE;


            for (var t = 0f; t <= animTime; t += Time.deltaTime)
            {
                if (ending)
                    yield break;
                var lerp = t / animTime;

                rect.anchoredPosition = Vector2.Lerp(startPos, endPos, lerp);
                radialIndicator.color = Color.Lerp(startColorI, endColorI, lerp);
                radialEdge.color = Color.Lerp(startColorE, endColorE, lerp);

                yield return null;
            }

            rect.anchoredPosition = endPos;
            radialIndicator.color = endColorI;
            radialEdge.color = endColorE;
        }

        public void Ending(bool picked)
        {
            if (ending) return;
            ending = true;
            StartCoroutine(AnimateOut(picked));
        }

        private IEnumerator AnimateOut(bool picked)
        {
            var startPos = rect.anchoredPosition;
            var endPos = _basePosition;

            Color startColorI = radialIndicator.color, startColorE = radialEdge.color;
            Color endColorI = radialIndicator.color, endColorE = radialEdge.color;
            endColorI.a = endColorE.a = 0f;

            for (var t = 0f; t <= animTime; t += Time.deltaTime)
            {
                var lerp = t / animTime;

                rect.anchoredPosition = Vector2.Lerp(startPos, endPos, lerp);
                radialIndicator.color = Color.Lerp(startColorI, endColorI, lerp);
                radialEdge.color = Color.Lerp(startColorE, endColorE, lerp);

                if (!picked)
                {
                    process = Mathf.Lerp(1f, 0f, lerp);
                }

                yield return null;
            }

            Destroy(gameObject);
        }

        public void Initialize(string colorString)
        {
            if (ColorUtility.TryParseHtmlString(colorString, out var color))
            {
                color.a = 0.8f;
                radialIndicator.color = color;
            }
            else
            {
                Debug.Log("Failed to parse color string.");
            }
        }
    }
}