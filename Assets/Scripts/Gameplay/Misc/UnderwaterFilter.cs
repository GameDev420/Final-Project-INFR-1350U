using UnityEngine;
using UnityEngine.Rendering.Universal;

public class UnderwaterFilter : MonoBehaviour
{
    [SerializeField] string filterName;
    [SerializeField] UniversalRendererData rendererData;
    ScriptableRendererFeature feature;

    private void Start()
    {
        feature = rendererData.rendererFeatures.Find(x => x.name == filterName);
        if (feature != null) feature.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(Utility.UnderwaterTag) && feature != null) feature.SetActive(true);
    }
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(Utility.UnderwaterTag) && feature != null) feature.SetActive(false);
    }

    void OnDestroy()
    {
        if (Application.isEditor && feature != null) feature.SetActive(false);
    }
}
