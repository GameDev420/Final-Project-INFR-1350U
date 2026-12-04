using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Rendering;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

public class LUTSwitcher : MonoBehaviour
{
    const bool ReserveZeroIndexForNoLUT = true;

    [Tooltip("If enabled, will disable post-processing when any LUT is active (since it causes visual artifacts).")]
    [SerializeField] bool disablePostProcessing = true;
    [SerializeField] string inputActionNamePrefix = "LUTToggle";
    [SerializeField] RenderTexture mainCamOutputTex;
    [Tooltip("i.e. the camera outputting to the render texture, NOT the LUT camera.")]
    [SerializeField] Camera mainOutputCam;
    [SerializeField] Camera firstPersonCamera;
    [SerializeField] Camera LUTCamera;
    [SerializeField] Image screenOverlayImage;
    [SerializeField] Material[] LUTMaterials;
    // ^ yes I am aware we should only use one material and change the texture/settings, but this is easier if we change the shader's variables later.
    [SerializeField] bool[] urpLUTEnabled;
    
    Volume postProcessing;

    void Start()
    {
        postProcessing = FindAnyObjectByType<Volume>();
        if (postProcessing == null && disablePostProcessing) Debug.LogWarning("No Volume component found in the scene. Post-processing will be enabled when switching LUTs.", this);

        mainOutputCam.gameObject.SetActive(true);
        LUTCamera.gameObject.SetActive(false); // Assuming we start with no LUT. Could probably make this whole system easier with the identity LUT, but I digress

        firstPersonCamera.allowMSAA = mainOutputCam.allowMSAA;
        firstPersonCamera.allowHDR = mainOutputCam.allowHDR;
        firstPersonCamera.allowDynamicResolution = mainOutputCam.allowDynamicResolution;

        // Only the overlay camera should render post processing
        mainOutputCam.GetUniversalAdditionalCameraData().renderPostProcessing = false;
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
        if (index < 0 || index > (ReserveZeroIndexForNoLUT ? length + 1 : length))
        {
            Debug.LogWarning("Invalid LUT index: " + index, this);
            return;
        }

        // No LUT
        if (index == (ReserveZeroIndexForNoLUT ? 0 : -1))
        {
            if (screenOverlayImage != null)
            {
                if (screenOverlayImage.enabled) screenOverlayImage.enabled = false;
                screenOverlayImage.material = null;
            }

            if (disablePostProcessing && postProcessing != null) postProcessing.enabled = true;

            // I've given up on performance for this :(
            mainOutputCam.targetTexture = firstPersonCamera.targetTexture = null;
            LUTCamera.gameObject.SetActive(false);

            if (postProcessing != null && postProcessing.profile != null && postProcessing.profile.TryGet(out ColorLookup lookup))
            {
                lookup.active = false;
                lookup.Release();
            }

            if (disablePostProcessing) firstPersonCamera.GetUniversalAdditionalCameraData().renderPostProcessing = true;
        }
        // Otherwise apply the LUT material
        else
        {
            if (screenOverlayImage != null)
            {
                if (screenOverlayImage.enabled) screenOverlayImage.enabled = false;
                screenOverlayImage.material = null;
            }

            if (disablePostProcessing && postProcessing != null) postProcessing.enabled = true;
            mainOutputCam.targetTexture = firstPersonCamera.targetTexture = null;
            LUTCamera.gameObject.SetActive(false);

            // Apply LUT via URP Volume
            if (urpLUTEnabled[ReserveZeroIndexForNoLUT ? index - 1 : index])
            {
                firstPersonCamera.GetUniversalAdditionalCameraData().renderPostProcessing = true;
                if (postProcessing != null && postProcessing.profile != null && postProcessing.profile.TryGet(out ColorLookup lookup))
                {
                    var mat = LUTMaterials[ReserveZeroIndexForNoLUT ? index - 1 : index];
                    lookup.texture.value = mat.GetTexture("_LUT");
                    lookup.contribution.value = mat.GetFloat("_Contribution");
                    lookup.active = true;

                    lookup.SetAllOverridesTo(true);
                }
            }
            // Apply LUT through shader/material implementation
            else
            {
                if (screenOverlayImage != null)
                {
                    screenOverlayImage.material = LUTMaterials[ReserveZeroIndexForNoLUT ? index - 1 : index];
                    if (!screenOverlayImage.enabled) screenOverlayImage.enabled = true;
                }

                if (disablePostProcessing && postProcessing != null) postProcessing.enabled = false;

                mainOutputCam.targetTexture = firstPersonCamera.targetTexture = mainCamOutputTex;
                LUTCamera.gameObject.SetActive(true);

                if (postProcessing != null && postProcessing.profile != null && postProcessing.profile.TryGet(out ColorLookup lookup))
                {
                    lookup.active = false;
                    lookup.Release();
                }

                if (disablePostProcessing) firstPersonCamera.GetUniversalAdditionalCameraData().renderPostProcessing = false;
            }
        }
    }
}
