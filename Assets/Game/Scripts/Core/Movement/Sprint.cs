namespace FPS.Movement
{
    using System.Collections;
    using UnityEngine;

    public class Sprint : MonoBehaviour
    {
        [SerializeField][Range(1f, 10f)] private float sprintSpeed = 2.4f;
        public float SprintSpeed { get { return sprintSpeed; } }
        [SerializeField][Range(0.1f, 5f)] private float staminaDecreaseRate = 1f;
        [SerializeField][Range(0.1f, 5f)] private float staminaIncreaseRate = 0.5f;
        [SerializeField][Range(0f, 100f)] private float maxStamina = 100f;
        [SerializeField] public float currentStamina;

        private bool isRunning;

        private Coroutine staminaCoroutine;

        private void Start()
        {
            currentStamina = maxStamina;
        }

        public bool Run()
        {
            if (Input.GetKeyDown(KeyCode.LeftShift) && CanRun() && !isRunning)
            {
                StartRun();
            }
            else if (Input.GetKeyUp(KeyCode.LeftShift) || !CanRun())
            {
                StopRun();
            }

            return isRunning;
        }

        private void StartRun()
        {
            isRunning = true;
            if (staminaCoroutine != null)
            {
                StopCoroutine(staminaCoroutine);
            }
            staminaCoroutine = StartCoroutine(HandleStamina());
        }

        private void StopRun()
        {
            isRunning = false;
            if (staminaCoroutine != null)
            {
                StopCoroutine(staminaCoroutine);
            }
            staminaCoroutine = StartCoroutine(HandleStamina());
        }

        private IEnumerator HandleStamina()
        {
            while (true)
            {
                if (isRunning)
                {
                    currentStamina -= staminaDecreaseRate;
                    if (currentStamina <= 0)
                    {
                        StopRun();
                    }
                }
                else
                {
                    currentStamina += staminaIncreaseRate * 0.1f;
                    if (currentStamina >= maxStamina)
                    {
                        currentStamina = maxStamina;
                        yield break;
                    }
                }

                currentStamina = Mathf.Clamp(currentStamina, 0f, maxStamina);
                yield return new WaitForSeconds(0.1f);
            }
        }

        private bool CanRun()
        {
            return currentStamina > 5f;
        }
    }

}