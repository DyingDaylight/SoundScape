using TMPro;
using UnityEngine;

public class TextJitter : MonoBehaviour
{
    public TMP_Text textMeshPro;
    // Define a range for the jitter
    public float jitterMagnitude = 1f;
    public float jitterSpeed = 1f;

    void Start()
    {
        // Get the TMP component if not already assigned
        if (textMeshPro == null) textMeshPro = GetComponent<TMP_Text>();
    }

    void Update()
    {
        // Force the mesh to update if text changes, then apply effect in LateUpdate
        textMeshPro.ForceMeshUpdate(); 
    }

    // Use LateUpdate to modify the mesh after TMP has generated it
    void LateUpdate()
    {
        // Ensure the text object is not null
        if (textMeshPro == null) return;

        TMP_TextInfo textInfo = textMeshPro.textInfo;
        
        // Iterate through all characters
        for (int i = 0; i < textInfo.characterCount; i++)
        {
            TMP_CharacterInfo charInfo = textInfo.characterInfo[i];

            // Check if the character is visible
            if (!charInfo.isVisible) continue;

            // Optional: Use rich text tags to apply effect to specific sections
            // This is more complex and usually involves custom tag parsing

            // Get the index of the first vertex of the character
            int vertexIndex = charInfo.vertexIndex;

            // Get the current mesh vertices
            Vector3[] vertices = textInfo.meshInfo[charInfo.materialReferenceIndex].vertices;

            // Calculate a random offset for the jitter
            // Using Time.time ensures the jitter changes over time
            Vector3 offset = Wobble(Time.time + i * 0.1f) * jitterMagnitude;

            // Apply the offset to the four vertices that form the character
            vertices[vertexIndex + 0] += offset;
            vertices[vertexIndex + 1] += offset;
            vertices[vertexIndex + 2] += offset;
            vertices[vertexIndex + 3] += offset;
        }

        // Re-upload the modified vertices to the mesh
        for (int i = 0; i < textInfo.meshInfo.Length; i++)
        {
            textMeshPro.UpdateGeometry(textInfo.meshInfo[i].mesh, i);
        }
    }

    Vector2 Wobble(float time)
    {
        // Use Sin/Cos for a looping, wavy effect
        return new Vector2(Mathf.Sin(time * jitterSpeed), Mathf.Cos(time * jitterSpeed));
    }
}
