using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityTemplateProjects;  // Important: Add this for SimpleCameraController

public class playEffects : MonoBehaviour
{
    [Header("Crack Animation")]
    public Material crackMaterial;           // Assign your crack material here
    public float crackDuration = 1.5f;       // How long the crack takes to fully spread

    [Header("Camera Shake")]
    public SimpleCameraController cameraController;  // Reference to camera
    public float shakeDuration = 0.25f;
    public float shakeMagnitude = 0.2f;

    private bool isAnimating = false;

    // Start is called before the first frame update
    void Start()
    {
        // Set initial growth to 0 (no crack visible)
        if (crackMaterial != null)
        {
            crackMaterial.SetFloat("_GrowthValue", 0f);
        }

        if (cameraController == null)
        {
            cameraController = Camera.main.GetComponent<SimpleCameraController>(); 
        }


    }

    // Update is called once per frame
    void Update()
    {
        // Press SPACE to play effects
        if (Input.GetKeyDown(KeyCode.Space) && !isAnimating)
        {
            ParticleSystem[] particles = GetComponentsInChildren<ParticleSystem>();

            foreach (ParticleSystem ps in particles)
            {
                ps.Play();
            }


            if (!cameraController != null)
            {
                cameraController.Shake(shakeDuration, shakeMagnitude);
            }

            StartCoroutine(AnimateCrack());

        }

    }

    private IEnumerator AnimateCrack()
    {
        isAnimating = true;
        float elapsed = 0f;

        while (elapsed < crackDuration)
        {
            elapsed += Time.deltaTime;
            float progress = elapsed / crackDuration;  // 0 to 1

            // Update shader
            if (crackMaterial != null)
            {
                crackMaterial.SetFloat("_GrowthValue", progress);
            }

            yield return null;  // Wait one frame, then continue
        }

        // Ensure we end at exactly 1.0
        if (crackMaterial != null)
        {
            crackMaterial.SetFloat("_GrowthValue", 1f);
        }

        isAnimating = false;
    }
}

