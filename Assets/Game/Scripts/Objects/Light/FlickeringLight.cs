using System.Collections;
using UnityEngine;

namespace FPS.Core
{
    public class FlickeringLight : MonoBehaviour
    {
        Light lightObject;
        bool isFlickering = false;
        [SerializeField] float timeDelay;
        [SerializeField] float minRandomValue = 0.01f;
        [SerializeField] float maxRandomValue = 2f;


        private void Start()
        {
            lightObject = GetComponent<Light>();
        }

        void Update()
        {
            FlickerStart();
        }

        private void FlickerStart()
        {
            if (isFlickering == false)
            {
                StartCoroutine(FlickerLight());
            }
        }

        IEnumerator FlickerLight()
        {
            TurnOff();
            yield return new WaitForSeconds(timeDelay);
            TurnOn();
            yield return new WaitForSeconds(timeDelay);
            isFlickering = false;

        }

        private void TurnOn()
        {
            lightObject.enabled = true;
            timeDelay = Random.Range(minRandomValue, maxRandomValue);
        }

        private void TurnOff()
        {
            isFlickering = true;
            lightObject.enabled = false;
            timeDelay = Random.Range(minRandomValue, maxRandomValue);
        }
    }
}
