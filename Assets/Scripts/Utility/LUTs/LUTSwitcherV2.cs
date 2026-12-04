using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class LUTSwitcherV2 : MonoBehaviour
{
    [System.Serializable]
    public struct LUTData
    {
        public Texture2D LUTTex;
        public float contribution;
        public LUTData(Texture2D LUTTex, float contribution)
        {
            this.LUTTex = LUTTex;
            this.contribution = contribution;
        }
    }

    const string InputActionNamePrefix = "LUTToggle"; // Prefix for input action names

    [SerializeField] LUTData[] luts;
    Volume globalVolume;

    private void Awake()
    {
        globalVolume = FindAnyObjectByType<Volume>();
        if (globalVolume == null) Debug.LogError("No Volume found in the scene. LUTs will not work.", this);
    }

    public void SwitchLUT(InputAction.CallbackContext context)
    {
        if (!context.performed) return;
        
        // Assuming input actions are named "LUTToggle1", "LUTToggle2", "LUTToggle3", etc.
        // The prefix "LUTToggle" is assumed to be "LUTToggle"
        var index = int.Parse(context.action.name[InputActionNamePrefix.Length..]) - 1;
        SwitchLUT(index);
    }

    public void SwitchLUT(int index)
    {
        if (index < 0 || index >= luts.Length)
        {
            Debug.LogError("Invalid LUT index: " + index);
            return;
        }
        var lutData = luts[index];
        
    }
}
