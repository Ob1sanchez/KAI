using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class DeathAnimation : MonoBehaviour
{
    [Header("Configuración")]
    public float deathDuration = 0.35f;
    public float shakeIntensity = 8f;
    public float shakeDuration = 0.15f;

    private Image backgroundImage;

    private void Awake()
    {
        backgroundImage = GetComponent<Image>();
    }

    // Llamado cuando la unidad muere
    public void PlayDeath()
    {
        StartCoroutine(DeathRoutine());
    }

    // Llamado cuando la unidad recibe daño (opcional)
    public void PlayHitShake()
    {
        StartCoroutine(ShakeRoutine());
    }

    private IEnumerator DeathRoutine()
    {
        // Desactivar raycast para que no se pueda clickear mientras muere
        if (backgroundImage != null) backgroundImage.raycastTarget = false;

        Vector3 startScale = transform.localScale;
        Vector3 endScale = Vector3.zero;
        float elapsed = 0f;

        while (elapsed < deathDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / deathDuration;
            
            // Escala hacia 0 con curva suave
            transform.localScale = Vector3.Lerp(startScale, endScale, t * t);
            
            // Rotación ligera para efecto de "caída"
            transform.Rotate(0, 0, -200f * Time.deltaTime);
            
            yield return null;
        }

        Destroy(gameObject);
    }

    private IEnumerator ShakeRoutine()
    {
        Vector3 originalPos = transform.localPosition;
        float elapsed = 0f;

        while (elapsed < shakeDuration)
        {
            elapsed += Time.deltaTime;
            float x = Random.Range(-1f, 1f) * shakeIntensity;
            float y = Random.Range(-1f, 1f) * shakeIntensity;
            
            transform.localPosition = originalPos + new Vector3(x, y, 0);
            yield return null;
        }

        transform.localPosition = originalPos;
    }
}