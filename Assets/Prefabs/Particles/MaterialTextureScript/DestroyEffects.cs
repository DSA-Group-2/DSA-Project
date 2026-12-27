using UnityEngine;
namespace Nexus.FPS
{
    public class DestroyEffects : MonoBehaviour
    {
        public float time = 5;

        private float timer;
        public bool randomiseTime;
        public float RandomAmount;
        // Start is called before the first frame update
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {
            timer += Time.deltaTime;
            if (randomiseTime)
            {
                if (timer > time + Random.Range(-RandomAmount, RandomAmount))
                    Destroy(gameObject);
            }
            else
            {
                if (timer > time)
                    Destroy(gameObject);
            }
        }
    }
}