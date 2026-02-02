using UnityEngine;

public class MovementManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField]
    private int speed = 5;
    public Vector3 jump;
    public float jumpForce = 2.0f;


    public bool isGrounded;
    Rigidbody rb;

    // Seuil pour considérer qu'une rotation est différente de 0 (en degrés)
    private const float rotationEpsilon = 0.01f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        jump = new Vector3(0.0f, 2.0f, 0.0f);
    }

    void OnCollisionStay()
    {
        isGrounded = true;
    }

    // Normalise un angle (0..360) en -180..180
    private static float NormalizeAngle(float angle)
    {
        if (angle > 180f) angle -= 360f;
        return angle;
    }

    // Retourne true si la capsule est tournée sur X ou Y (au?delà d'un petit epsilon)
    private bool IsRotatedOnXY()
    {
        Vector3 e = transform.eulerAngles;
        float rx = NormalizeAngle(e.x);
        float ry = NormalizeAngle(e.y);
        return Mathf.Abs(rx) > rotationEpsilon || Mathf.Abs(ry) > rotationEpsilon;
    }

    // Update is called once per frame
    void Update()
    {
        // Avancer / Reculer (W / S)
        if (Input.GetKey(KeyCode.W))
        {
            Vector3 forward = transform.forward;
            if (IsRotatedOnXY())
            {
                // Empêche tout mouvement vertical en W lorsque la capsule est tournée sur X ou Y
                forward.y = 0f;
                if (forward.sqrMagnitude > 0.0001f) forward.Normalize();
            }
            transform.Translate(forward * speed * Time.deltaTime, Space.World);
        }
        if (Input.GetKey(KeyCode.S))
        {
            Vector3 back = -transform.forward;
            if (IsRotatedOnXY())
            {
                back.y = 0f;
                if (back.sqrMagnitude > 0.0001f) back.Normalize();
            }
            transform.Translate(back * speed * Time.deltaTime, Space.World);
        }

        // Gauche / Droite inchangés (A / D)
        if (Input.GetKey(KeyCode.A))
        {
            transform.Translate(Vector3.left * speed * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.D))
        {
            transform.Translate(Vector3.right * speed * Time.deltaTime);
        }
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.AddForce(jump * jumpForce, ForceMode.Impulse);
            isGrounded = false;
        }
    }
}
