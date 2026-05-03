using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class Target : MonoBehaviour
{
    private Rigidbody rb;
    private float maxTorque = 2.0f;
    private float xRange = 4.0f;
    private GameManager script;
    public int value = 1;
    public ParticleSystem particle;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        script = GameObject.Find("Game Manager").GetComponent<GameManager>();
        rb = GetComponent<Rigidbody>();
        transform.position = RandomPosition();
        rb.AddForce(RandomForce(),ForceMode.Impulse);
        rb.AddTorque(RandomTorque(),ForceMode.Impulse);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnMouseDown()
    {
        if (!script.gameOver)
        {
            Instantiate(particle, transform.position, particle.transform.rotation);
            Destroy(gameObject);
            if (value > 0) 
            {
                script.UpdateScore(value);
            }
            else
            {
                script.EndGame();
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if(value > 0)
        {
            script.score -= 10;
        }
        Destroy(gameObject);
    }

    Vector3 RandomPosition()
    {
        return new Vector3(Random.Range(-xRange,xRange),-2.0f);
    }

    Vector3 RandomForce()
    {
        return Vector3.up*Random.Range(9.0f,15.0f);
    }

    Vector3 RandomTorque()
    {
        return new Vector3(Random.Range(-maxTorque, maxTorque), Random.Range(-maxTorque, maxTorque), Random.Range(-maxTorque, maxTorque));
    }

}
