using UnityEngine;
using TMPro;

public class LightingToggleUI : MonoBehaviour
{
    [System.Serializable]
    public struct ToggleUIData
    {
        public string ToggleDisplayName;
        public string ShaderFloatName;
        public bool IsActive;
        public TMP_Text[] NameTexts { get; }
        public Animator TextAnim { get; }
        public ToggleUIData(string _ToggleName, string _ShaderFloatName, bool _IsActive, TMP_Text[] _NameTexts, Animator _TextAnim)
        {
            ToggleDisplayName = _ToggleName;
            ShaderFloatName = _ShaderFloatName;
            IsActive = _IsActive;
            NameTexts = _NameTexts;
            TextAnim = _TextAnim;
        }
    }

    [SerializeField] bool showIndexBeforePrefix = true;
    [SerializeField] string toggleNamePrefix = " - ";
    [SerializeField] string animatorIsActiveBoolName = "IsActive";
    [SerializeField] RectTransform togglePrefab;
    [Space]
    [SerializeField] RectTransform toggleParent;
    [SerializeField] ToggleUIData[] nameTexts = new ToggleUIData[0];

    private void Awake()
    {
        if (togglePrefab != null && nameTexts != null && nameTexts.Length > 0)
        {
            for (int i = 0; i < nameTexts.Length; i++)
            {
                var obj = Instantiate(togglePrefab, toggleParent);

                nameTexts[i] = new ToggleUIData(
                    nameTexts[i].ToggleDisplayName,
                    nameTexts[i].ShaderFloatName,
                    nameTexts[i].IsActive,
                    obj.GetComponentsInChildren<TMP_Text>(),
                    obj.GetComponentInChildren<Animator>()
                );

                var text = (showIndexBeforePrefix ? (i + 1).ToString() : "") + toggleNamePrefix + nameTexts[i].ToggleDisplayName;
                
                for (int j = 0; j < nameTexts[i].NameTexts.Length; j++)
                    if (nameTexts[i].NameTexts[j] != null)
                        nameTexts[i].NameTexts[j].text = text;
            }
        }
    }

    private void OnEnable() => LightingModelNotifier.SubscribeToModelChange(OnLightingModelChanged);
    private void OnDisable() => LightingModelNotifier.UnsubscribeFromModelChange(OnLightingModelChanged);

    void OnLightingModelChanged(LightingModelNotifier.ToggleData toggleData)
    {
        for (int i = 0; i < nameTexts.Length; i++)
        {
            if (nameTexts[i].ShaderFloatName == toggleData.FloatName)
            {
                var currentToggle = nameTexts[i];

                currentToggle.IsActive = toggleData.FloatValue == 1;

                var text = (showIndexBeforePrefix ? (i + 1).ToString() : "") + toggleNamePrefix + currentToggle.ToggleDisplayName;

                // Update all text components for this toggle
                if (currentToggle.NameTexts != null)
                    for (int j = 0; j < currentToggle.NameTexts.Length; j++)
                        if (currentToggle.NameTexts[j] != null)
                            currentToggle.NameTexts[j].text = text;

                if (currentToggle.TextAnim != null)
                    currentToggle.TextAnim.SetBool(animatorIsActiveBoolName, currentToggle.IsActive);

                nameTexts[i] = currentToggle;

                break;
            }
        }
    }
}
