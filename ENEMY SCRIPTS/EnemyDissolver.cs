using UnityEngine;
using System.Collections;
public class EnemyDissolver : MonoBehaviour
{
    public Material dissolveMaterial;
    public float dissolveDuration = 2f;
    public GameObject dissolveParticles;

    private SkinnedMeshRenderer[] renderers;
    private Material[][] originalMaterials; // store all original materials for each renderer

    private void Awake()
    {
        renderers = GetComponentsInChildren<SkinnedMeshRenderer>();

        // Cache the original materials
        originalMaterials = new Material[renderers.Length][];
        for (int i = 0; i < renderers.Length; i++)
        {
            originalMaterials[i] = renderers[i].materials;
        }
    }
    //          renderers[i].material.SetTexture("_base_taxture", originalMaterials[i][0].GetTexture("_MainTex"));
    public void TriggerDissolve()
    {
        for (int i = 0; i < renderers.Length; i++)
        {
            Material[] newMats = new Material[renderers[i].materials.Length];

            for (int j = 0; j < newMats.Length; j++)
            {
                Material originalMat = originalMaterials[i][j];
                Material dissolveMat = new Material(dissolveMaterial);

                if (originalMat.HasProperty("_MainTex"))
                {
                    dissolveMat.SetTexture("_base_taxture", originalMat.GetTexture("_MainTex"));
                }

                newMats[j] = dissolveMat;
            }

            renderers[i].materials = newMats;
        }
        if (dissolveParticles != null)
        {
            Instantiate(dissolveParticles, transform);
        }
        StartCoroutine(DissolveRoutine());
    }

    private IEnumerator DissolveRoutine()
    {
        float elapsed = 0f;
        while (elapsed < dissolveDuration)
        {
            elapsed += Time.deltaTime;
            float dissolveAmount = Mathf.Clamp01(elapsed / dissolveDuration);

            foreach (var rend in renderers)
            {
                foreach (var mat in rend.materials)
                {
                    mat.SetFloat("_visble_amount", dissolveAmount);
                }
            }

            yield return null;
        }

        // Instead of destroying, you might disable for pooling
        //gameObject.SetActive(false);
    }

    public void ResetMaterials()
    {
        for (int i = 0; i < renderers.Length; i++)
        {
            renderers[i].materials = originalMaterials[i];
        }
    }
}