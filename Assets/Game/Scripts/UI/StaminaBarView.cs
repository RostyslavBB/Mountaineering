using UnityEngine;
using UnityEngine.UI;
using Zenject;

// Смуга стаміни в лівому верхньому куті екрана.
// Будує свій Canvas сама, тож у сцені достатньо порожнього об'єкта з цим компонентом.
public class StaminaBarView : MonoBehaviour
{
    [Header("Розмір і позиція")]
    [SerializeField] private Vector2 _size = new(360f, 22f);
    [SerializeField] private Vector2 _offset = new(40f, -40f);
    [SerializeField] private float _border = 3f;

    [Header("Кольори")]
    [SerializeField] private Color _backgroundColor = new(0.08f, 0.09f, 0.14f, 0.85f);
    [SerializeField] private Color _fullColor = new(0.35f, 0.85f, 0.45f);
    [SerializeField] private Color _midColor = new(0.95f, 0.8f, 0.25f);
    [SerializeField] private Color _lowColor = new(0.95f, 0.35f, 0.25f);
    [SerializeField] private Color _exhaustedColor = new(0.85f, 0.15f, 0.15f);
    [SerializeField] private Color _trailColor = new(1f, 1f, 1f, 0.55f);

    [Header("Анімація")]
    [Tooltip("Як швидко основна смуга доганяє реальне значення")]
    [SerializeField] private float _fillSpeed = 12f;
    [Tooltip("Пауза, після якої біла «тінь» витраченої стаміни починає зменшуватись")]
    [SerializeField] private float _trailDelay = 0.4f;
    [SerializeField] private float _trailSpeed = 2.5f;
    [Tooltip("Через скільки секунд повна смуга стає напівпрозорою")]
    [SerializeField] private float _hideWhenFullDelay = 1.5f;
    [SerializeField] private float _fullAlpha = 0.35f;
    [SerializeField] private float _exhaustedPulseSpeed = 8f;

    private PlayerStamina _stamina;

    private CanvasGroup _group;
    private RectTransform _fill;
    private RectTransform _trail;
    private Image _fillImage;

    private float _shown = 1f;
    private float _trailValue = 1f;
    private float _lastTarget = 1f;
    private float _trailHoldUntil;
    private float _fullSince;

    [Inject]
    public void Construct(PlayerStamina stamina)
    {
        _stamina = stamina;
    }

    private void Awake()
    {
        Build();
    }

    private void Update()
    {
        if (_stamina == null) return;

        float target = _stamina.Normalized;
        float dt = Time.unscaledDeltaTime;

        // Біла «тінь» після різкої витрати (стрибок) трохи тримається,
        // щоб було видно, скільки щойно витрачено, а потім сповзає до реального значення.
        if (_lastTarget - target > 0.02f)
            _trailHoldUntil = Time.time + _trailDelay;

        if (target >= _trailValue)
            _trailValue = target;
        else if (Time.time >= _trailHoldUntil)
            _trailValue = Mathf.MoveTowards(_trailValue, target, _trailSpeed * dt);

        _lastTarget = target;

        _shown = Mathf.Lerp(_shown, target, 1f - Mathf.Exp(-_fillSpeed * dt));

        SetWidth(_fill, _shown);
        SetWidth(_trail, Mathf.Max(_trailValue, _shown));

        _fillImage.color = GetFillColor(target);

        UpdateAlpha(target, dt);
    }

    private Color GetFillColor(float value)
    {
        if (_stamina.IsExhausted)
        {
            float pulse = (Mathf.Sin(Time.time * _exhaustedPulseSpeed) + 1f) * 0.5f;
            return Color.Lerp(_exhaustedColor, _lowColor, pulse * 0.6f);
        }

        return value > 0.5f
            ? Color.Lerp(_midColor, _fullColor, (value - 0.5f) * 2f)
            : Color.Lerp(_lowColor, _midColor, value * 2f);
    }

    private void UpdateAlpha(float value, float dt)
    {
        if (value < 0.999f) _fullSince = Time.time;

        float targetAlpha = Time.time - _fullSince > _hideWhenFullDelay ? _fullAlpha : 1f;
        _group.alpha = Mathf.MoveTowards(_group.alpha, targetAlpha, dt * 3f);
    }

    private static void SetWidth(RectTransform rect, float value)
    {
        rect.anchorMax = new Vector2(Mathf.Clamp01(value), 1f);
    }

    private void Build()
    {
        var canvasObject = new GameObject("StaminaCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(CanvasGroup));
        canvasObject.transform.SetParent(transform, false);

        var canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        _group = canvasObject.GetComponent<CanvasGroup>();
        _group.interactable = false;
        _group.blocksRaycasts = false;

        RectTransform frame = CreateImage("StaminaBar", canvasObject.transform, _backgroundColor).rectTransform;
        frame.anchorMin = frame.anchorMax = frame.pivot = new Vector2(0f, 1f);
        frame.anchoredPosition = _offset;
        frame.sizeDelta = _size + Vector2.one * (_border * 2f);

        RectTransform area = new GameObject("Area", typeof(RectTransform)).GetComponent<RectTransform>();
        area.SetParent(frame, false);
        area.anchorMin = Vector2.zero;
        area.anchorMax = Vector2.one;
        area.offsetMin = Vector2.one * _border;
        area.offsetMax = -Vector2.one * _border;

        _trail = CreateBar("Trail", area, _trailColor).rectTransform;

        _fillImage = CreateBar("Fill", area, _fullColor);
        _fill = _fillImage.rectTransform;

        // Тонка світла смужка зверху — легкий об'єм.
        Image shine = CreateImage("Shine", _fill, new Color(1f, 1f, 1f, 0.18f));
        shine.rectTransform.anchorMin = new Vector2(0f, 0.6f);
        shine.rectTransform.anchorMax = Vector2.one;
        shine.rectTransform.offsetMin = shine.rectTransform.offsetMax = Vector2.zero;
    }

    private static Image CreateBar(string name, Transform parent, Color color)
    {
        Image image = CreateImage(name, parent, color);
        RectTransform rect = image.rectTransform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.pivot = new Vector2(0f, 0.5f);
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        return image;
    }

    private static Image CreateImage(string name, Transform parent, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);

        Image image = go.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        return image;
    }
}
