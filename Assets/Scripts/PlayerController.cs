using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Events;

public class PlayerController : MonoBehaviour
{
    [Header("Movements Parameters")]
    [SerializeField]
    private int desireWay = 1;
    [SerializeField]
    private float wayDistance = 2f;
    [SerializeField]
    private float horizontalSmooth = 10f;
    [SerializeField]
    private float jumpHeight = 2f;
    [SerializeField]
    private float gravity = -9.8f;

    // Hiden
    private CharacterController controller;
    private Vector3 moveInput;
    private Vector3 velocity;

    [Header("Timer Parameters")]
    [SerializeField]
    private float time = 0.01f;
    private float timer = 0.0f;

    [Header("Audio Parameters")]
    [SerializeField]
    private AudioClip jumpSoundClip;
    [SerializeField]
    private AudioClip deathSoundClip;

    private AudioSource audioSource;

    [Header("References")]
    [SerializeField]
    private GameManager gameManager;

    [Header("Death Event")]
    public UnityEvent onPlayerDeath;

    private bool perdu = false;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        controller = GetComponent<CharacterController>();
        audioSource = GetComponent<AudioSource>();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        if ( timer >= time )
        {
            if (context.ReadValue<Vector2>() == new Vector2(-1, 0))
            {
                desireWay = Mathf.Max(desireWay - 1, 0);
            }
            else if (context.ReadValue<Vector2>() == new Vector2(1, 0))
            {
                desireWay = Mathf.Min(desireWay + 1, 2);
            }
            
            timer = 0.0f;
        }
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        Debug.Log($"Jumping{context.performed} - Is Grounded {controller.isGrounded}");
        if (context.performed && controller.isGrounded)
        {
            Debug.Log("We are supposed to jump");
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);  

            audioSource.clip = jumpSoundClip;
            audioSource.Play();
        }
    }

    public void OnDeath()
    {
        perdu = true;
        audioSource.clip = deathSoundClip;
        audioSource.Play();
        Debug.Log("player Controller : Game Over");
    }

    // Update is called once per frame
    void Update()
    {
        // timer pour les inputs de mouvements horizontaux
        timer += Time.deltaTime;

        // Application des mouvements horizontaux selon la voie desiré
        Vector3 move = new Vector3(moveInput.x, 0, moveInput.y);
        float targetX = (desireWay - 1) * wayDistance;
        float newX = Mathf.Lerp(transform.position.x, targetX, horizontalSmooth * Time.deltaTime);
        move.x = (newX - transform.position.x) / Time.deltaTime;
        
        controller.Move(move * Time.deltaTime);

        // Application de la gravité sur le joueur
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        // Verification de défaite
        if (transform.position.z < -10 && !perdu)
        {
            onPlayerDeath?.Invoke();
        }
    }

    private void OnTriggerEnter(Collider other) {
        if (other.gameObject.CompareTag("Harvestable"))
        {
            gameManager.AddMoney(other.gameObject.GetComponent<HarvestableComportement>().GetValue());
            Destroy(other.gameObject);
        }
    }
}
