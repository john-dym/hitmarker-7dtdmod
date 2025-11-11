using UnityEngine;
using UnityEngine.UI;

namespace HitMarker
{
    public class HitMarkerUI : MonoBehaviour
    {
        private static HitMarkerUI instance;
        public static HitMarkerUI Instance
        {
            get
            {
                if (instance == null)
                {
                    GameObject go = new GameObject("HitMarkerUI");
                    instance = go.AddComponent<HitMarkerUI>();
                    DontDestroyOnLoad(go);
                }
                return instance;
            }
        }

        private GameObject hitMarkerObject;
        private GameObject killMarkerObject;
        private Canvas canvas;
        
        private float hitMarkerTimer = 0f;
        private float killMarkerTimer = 0f;
        private const float MARKER_DURATION = 0.2f;

        void Awake()
        {
            CreateCanvas();
            CreateHitMarker();
            CreateKillMarker();
        }

        void CreateCanvas()
        {
            GameObject canvasGO = new GameObject("HitMarkerCanvas");
            canvasGO.transform.SetParent(transform);
            
            canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 1000; // High value to render on top
            
            CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            
            canvasGO.AddComponent<GraphicRaycaster>();
        }

        void CreateHitMarker()
        {
            hitMarkerObject = new GameObject("HitMarker");
            hitMarkerObject.transform.SetParent(canvas.transform);
            
            RectTransform rectTransform = hitMarkerObject.AddComponent<RectTransform>();
            rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            rectTransform.pivot = new Vector2(0.5f, 0.5f);
            rectTransform.sizeDelta = new Vector2(50, 50);
            rectTransform.anchoredPosition = Vector2.zero;
            
            // Simple X marker using Unity's built-in sprites
            CreateCrosshairLines(hitMarkerObject, Color.white);
            
            hitMarkerObject.SetActive(false);
        }

        void CreateKillMarker()
        {
            killMarkerObject = new GameObject("KillMarker");
            killMarkerObject.transform.SetParent(canvas.transform);
            
            RectTransform rectTransform = killMarkerObject.AddComponent<RectTransform>();
            rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            rectTransform.pivot = new Vector2(0.5f, 0.5f);
            rectTransform.sizeDelta = new Vector2(60, 60);
            rectTransform.anchoredPosition = Vector2.zero;
            
            // Red X for kills
            CreateCrosshairLines(killMarkerObject, Color.red);
            
            killMarkerObject.SetActive(false);
        }

        void CreateCrosshairLines(GameObject parent, Color color)
        {
            // Create an X shape with two lines
            for (int i = 0; i < 2; i++)
            {
                GameObject line = new GameObject("Line" + i);
                line.transform.SetParent(parent.transform);
                
                RectTransform rect = line.AddComponent<RectTransform>();
                rect.anchorMin = new Vector2(0.5f, 0.5f);
                rect.anchorMax = new Vector2(0.5f, 0.5f);
                rect.pivot = new Vector2(0.5f, 0.5f);
                rect.sizeDelta = new Vector2(40, 3);
                rect.anchoredPosition = Vector2.zero;
                rect.localRotation = Quaternion.Euler(0, 0, 45 + (i * 90));
                
                Image image = line.AddComponent<Image>();
                image.color = color;
            }
        }

        public void ShowHitMarker(bool isCritical)
        {
            hitMarkerTimer = MARKER_DURATION;
            hitMarkerObject.SetActive(true);
            
            // Make critical hits yellow
            if (isCritical)
            {
                foreach (Transform child in hitMarkerObject.transform)
                {
                    Image img = child.GetComponent<Image>();
                    if (img != null) img.color = Color.yellow;
                }
            }
            else
            {
                foreach (Transform child in hitMarkerObject.transform)
                {
                    Image img = child.GetComponent<Image>();
                    if (img != null) img.color = Color.white;
                }
            }
        }

        public void ShowKillMarker(bool isCritical)
        {
            killMarkerTimer = MARKER_DURATION * 2; // Show longer for kills
            killMarkerObject.SetActive(true);
        }

        void Update()
        {
            // Handle hit marker timer
            if (hitMarkerTimer > 0)
            {
                hitMarkerTimer -= Time.deltaTime;
                if (hitMarkerTimer <= 0)
                {
                    hitMarkerObject.SetActive(false);
                }
            }
            
            // Handle kill marker timer
            if (killMarkerTimer > 0)
            {
                killMarkerTimer -= Time.deltaTime;
                if (killMarkerTimer <= 0)
                {
                    killMarkerObject.SetActive(false);
                }
            }
        }
    }
}