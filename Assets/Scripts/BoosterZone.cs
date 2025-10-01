using UnityEngine;

public class BoosterZone : MonoBehaviour
{
    [SerializeField] ParticleSystem ps;
    [SerializeField] AudioSource audioS;
    [SerializeField] Light spot, mainLight;
    [SerializeField] float timeToWarp = 5f;
    float timeInZone = 0f;
    bool inZone = false;
    Rigidbody rb;
    void Update()
    {
        if (timeInZone >= timeToWarp)
        {
            Invoke("LoadLevel", 2f);
        }
        if (inZone)
        {
            timeInZone += Time.deltaTime;
            spot.intensity = 10/(rb.linearVelocity.magnitude + 0.01f);
        }
    }
    void OnTriggerEnter(Collider other)
    {
        Debug.Log("You entered the warp zone!\n Stay inside for 5 seconds to warp!");
        ps.Play();
        audioS.Play();
        spot.enabled = true;
        mainLight.intensity = 0.5f;
        inZone = true;
        rb = other.gameObject.GetComponent<Rigidbody>();
    }
    void OnTriggerExit(Collider other)
    {
        inZone = false;
        spot.enabled = false;
        mainLight.intensity = 2f;
        timeInZone = 0f;
    }
    void LoadLevel()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Blank");
    }
}
