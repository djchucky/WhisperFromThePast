using FPS.Audio;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

namespace FPS.Core
{
    public class Flashlight : MonoBehaviour
    {
        Light flashlight;
        AudioManager audioManager;
        GameManager gameManager;
        Coroutine batteryCoroutine;
        bool isFlashlightOn = false;
        public bool IsFlashlightOn { get { return isFlashlightOn; } set { isFlashlightOn = value; } }
        public bool canTurn = true;

        [SerializeField] Camera mainCam;
        [SerializeField] Vector3 cameraOffset;
        [SerializeField] float rotationSpeed = 5f;
        [SerializeField] Transform parentTransform;

        [Header("Light properties")]
        [SerializeField] float maxIntensity = 10f;
        public float MaxIntensity { get { return maxIntensity; } }
        [SerializeField] float currentIntensity;
        public float CurrentIntensity { get { return currentIntensity; } }
        [SerializeField] float maxAngle = 17.5f;
        public float MaxAngle { get { return maxAngle; } }
        [SerializeField] float currentAngle;
        public float CurrentAngle { get {  return currentAngle; } }

        [Header("Decrease Properties")]
        [SerializeField] float drainBatteryTime = 0.5f;
        [SerializeField] float decreaseRateIntensity = 0.1f;
        [SerializeField] float decreaseRateAngle = 0.1f;

        [Header("Sound FX")]
        [SerializeField] AudioClip[] flashlightFX;

        [Header("Raycast setting")]
        [SerializeField] float maxDistance = 5f;
        [SerializeField] LayerMask whatToExclude;
        [SerializeField] float damage = 3f;
         
        void Start()
        {
            gameManager = FindAnyObjectByType<GameManager>();
            audioManager = FindFirstObjectByType<AudioManager>();
            flashlight = GetComponent<Light>();          
            currentIntensity = maxIntensity;
            currentAngle = maxAngle;
            flashlight.intensity = currentIntensity;


            if (flashlight == null)
            {
                Debug.Log("Flashlight is null");
            }

            flashlight.enabled = false;
        }

        private void Update()
        {
            if (gameManager.IsGameOver()) return;
            ToggleFlashlight();
            RotationDelay();
            
            //Raycast Fixed Update 
            RaycastFlashlight();

        }

        private void FixedUpdate()
        {
            //RaycastFlashlight();
        }

        private void RotationDelay()
        {
            // Calcola la nuova posizione con offset
            Vector3 targetPosition = mainCam.transform.position + mainCam.transform.TransformDirection(cameraOffset);

            // Interpola la posizione della flashlight verso quella della camera
            parentTransform.position = Vector3.Lerp(parentTransform.position, targetPosition, rotationSpeed * Time.deltaTime);

            // Interpola la rotazione della flashlight verso quella della camera
            Quaternion targetRotation = mainCam.transform.rotation;
            parentTransform.rotation = Quaternion.Slerp(parentTransform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        private void ToggleFlashlight()
        {
            if (Input.GetKeyDown(KeyCode.F) && currentIntensity > 0 && canTurn) //can turn per cinematica carillon
            {
                isFlashlightOn = !isFlashlightOn;

                if (isFlashlightOn)
                {
                    audioManager.PlaySfxEffect(flashlightFX[0], 0.3f);
                    flashlight.enabled = true;
                    if (batteryCoroutine != null)
                    {
                        StopCoroutine(batteryCoroutine);
                    }
                    batteryCoroutine = StartCoroutine(DecreaseBattery());
                }
                else
                {
                    audioManager.PlaySfxEffect(flashlightFX[1], 0.3f);
                    if (batteryCoroutine != null)
                    {
                        StopCoroutine(batteryCoroutine);
                    }
                    flashlight.enabled = false;
                }
            }
        }

        IEnumerator DecreaseBattery()
        {
            while (isFlashlightOn && currentIntensity > 0)
            {
                float targetIntensity = Mathf.Max(currentIntensity - decreaseRateIntensity, 0);
                float targetAngle = Mathf.Max(currentAngle - decreaseRateAngle, 0);

                float elapsedTime = 0f;
                while (elapsedTime < drainBatteryTime)
                {
                    // Smoothly decrease intensity and angle without sudden changes
                    flashlight.intensity = Mathf.Lerp(currentIntensity, targetIntensity, elapsedTime / drainBatteryTime);
                    flashlight.spotAngle = Mathf.Lerp(currentAngle, targetAngle, elapsedTime / drainBatteryTime);

                    elapsedTime += Time.deltaTime;
                    yield return null;
                }

                currentIntensity = targetIntensity;
                currentAngle = targetAngle;
                flashlight.intensity = currentIntensity;
                flashlight.spotAngle = currentAngle;

                // Avoid turning off the light unless the intensity is exactly 0
                if (currentIntensity <= 0.01f)
                {
                    flashlight.intensity = 0.01f;
                    flashlight.spotAngle = 1f;  // Smallest possible spot angle
                }

                yield return new WaitForSeconds(drainBatteryTime);
            }

            // Only turn off the flashlight if the intensity reaches exactly zero
            if (currentIntensity <= 0.01f)
            {
                flashlight.enabled = false;
                isFlashlightOn = false;
            }
        }

        public void RestoreIntensity(float intensityValue)
        {
            currentIntensity = Mathf.Clamp(currentIntensity + intensityValue, 0, maxIntensity);
            if (currentIntensity > 0 && !flashlight.enabled && isFlashlightOn)
            {
                flashlight.enabled = true;
            }
        }

        public void RestoreAngle(float angleRestore)
        {
            currentAngle = Mathf.Clamp(currentAngle + angleRestore, 0, maxAngle);
        }

        private void RaycastFlashlight()
        {
            if (isFlashlightOn)
            {
                RaycastHit[] hits;
                hits = Physics.RaycastAll(transform.position, transform.forward, maxDistance, ~whatToExclude);

                for(int i = 0; i < hits.Length; i++)
                {
                    RaycastHit hit = hits[i];
                    I_Damageable damageable = hit.transform.GetComponent<I_Damageable>();
                    if (damageable != null)
                    {
                        damageable.Damage(damage);
                    }

                }

            }
        }
    }
}