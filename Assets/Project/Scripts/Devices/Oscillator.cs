using UnityEngine;

public class Oscillator : MonoBehaviour
{
    [SerializeField] private ParticleSystem dustPS;
    [SerializeField] private AudioSource movementAudio;
    [SerializeField] private AudioSource hitAudio;
    private Vector3 initialPos;
    float moveSpeed = 0.001f;
    private bool isMoving = false;
    private bool isActive = false;

    private void Awake()
    {
        initialPos = transform.localPosition;
    }

    private void Update()
    {
        if (isMoving)
        {
            Vector3 currentPos = transform.localPosition;
            if (isActive)
            {
                currentPos.z -= moveSpeed * Time.deltaTime;
                transform.localPosition = currentPos;
            }
            else
            {
                transform.localPosition = Vector3.MoveTowards(currentPos, initialPos, moveSpeed * Time.deltaTime);
            }
        }
        else
        {
            enabled = false;
        }

    }

    public void Activate()
    {
        enabled = true;
        isActive = true;
        isMoving = true;

        movementAudio.Play();
    }

    public void Deactivate()
    {
        isActive = false;
        isMoving = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isMoving || other.isTrigger)
            return;

        Debug.Log(other);
        dustPS.Play();
        isMoving = false;

        hitAudio.Play();
        movementAudio.Stop();
    }
}
