using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Rendering;
using UnityEngine.InputSystem;

public class LUTSwitcher : MonoBehaviour
{
    const bool ReserveZeroIndexForNoLUT = true;

    [Tooltip("If enabled, will disable post-processing when any LUT is active (since it causes visual artifacts).")]
    [SerializeField] bool disablePostProcessing = true;
    [SerializeField] string inputActionNamePrefix = "LUTToggle";
    [SerializeField] Image screenOverlayImage;
    [SerializeField] Material[] LUTMaterials;
    // ^ yes I am aware we should only use one material and change the texture/settings, but this is easier if we change the shader's variables later.
    
    Volume postProcessing;

    void Start()
    {
        postProcessing = FindAnyObjectByType<Volume>();
        if (postProcessing == null && disablePostProcessing) Debug.LogWarning("No Volume component found in the scene. Post-processing will be enabled when switching LUTs.", this);
    }

    public void SwitchLUT(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            // Assuming input actions are named "LUTToggle1", "LUTToggle2", "LUTToggle3", etc.
            int index = int.Parse(context.action.name[inputActionNamePrefix.Length..]) - 1;
            SwitchLUT(index);
        }
    }

    void SwitchLUT(int index)
    {
        var length = ReserveZeroIndexForNoLUT ? LUTMaterials.Length - 1 : LUTMaterials.Length;

        // Return if index is invalid
        if (index < 0 || index > (ReserveZeroIndexForNoLUT ? length : length - 1))
        {
            Debug.LogWarning("Invalid LUT index: " + index, this);
            return;
        }

        // No LUT
        if (ReserveZeroIndexForNoLUT && index == 0)
        {
            if (screenOverlayImage != null)
            {
                if (screenOverlayImage.enabled) screenOverlayImage.enabled = false;
                screenOverlayImage.material = null;
            }

            if (disablePostProcessing && postProcessing != null) postProcessing.enabled = true;
        }
        // Otherwise apply the LUT material
        else
        {
            if (screenOverlayImage != null)
            {
                screenOverlayImage.material = LUTMaterials[ReserveZeroIndexForNoLUT ? index - 1 : index];
                if (!screenOverlayImage.enabled) screenOverlayImage.enabled = true;
            }

            if (disablePostProcessing && postProcessing != null) postProcessing.enabled = false;

        }
    }
}
