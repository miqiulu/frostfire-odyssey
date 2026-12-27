using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{

    private float maxSpeed = 7f;
    private float minSpeed = 0.5f;
    private float jumpForce = 15f;
    private float moveInput;
    private bool downGround = true;
    private bool leftGround = true;
    private bool rightGround = true;
    private bool upGround = false;
    public LayerMask GroundLayer;
    private float rayLength = 0.28f;
    private float downRayLength = 0.4f;
    private float speed;
    private float landAcceleration = 0.6f;
    private float airAcceleration = 0.6f;
    private float landFrictionAcceleration = 0.3f;
    private float airFrictionAcceleration = 0.3f;
    private Rigidbody2D rb;
    private Animator anim;
    private int Temperature;
    private int counter = 0;
    private int coinNumber = 0;
    public int targetCoin;
    public bool jump;



    // Start is called before the first frame update
    void Start()
    {
        PlayerPrefs.SetInt("Level", SceneManager.GetActiveScene().buildIndex);
        rb = GetComponent<Rigidbody2D>();
        jumpForce = 0f;
        Temperature = 50;
        rb.velocity = new Vector2(0, 0);
        downGround = false;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Trap")) Die();
        else if (other.CompareTag("Exit")) NextLevel();
        else if (other.CompareTag("Coin")) Addcoin();

    }

    // Update is called once per frame
    void Update()
    {
        if (Temperature >= 100 || Temperature <= 0) Die();

        Temperature = PlayerPrefs.GetInt("temperature");

        if (Temperature >= 55 && Temperature <= 85) jumpForce = (Temperature - 50) * 0.6f;
        else if (Temperature <= 45 && Temperature >= 15) jumpForce = -(Temperature - 50) * 0.6f;
        else if (Temperature < 15 || Temperature > 85) jumpForce = 21;
        else jumpForce = 0;



        float x = transform.position.x;
        float y = transform.position.y;
        float z = transform.position.z;
        Vector3 left = new Vector3(x - 0.15f, y, z);
        Vector3 right = new Vector3(x + 0.15f, y, z);
        Vector3 up = new Vector3(x, y + 0.29f, z);
        Vector3 down = new Vector3(x, y - 0.29f, z);

        bool downGround0 = Physics2D.Raycast(transform.position, Vector2.down, downRayLength, GroundLayer);
        bool downGround1 = Physics2D.Raycast(left, Vector2.down, downRayLength, GroundLayer);
        bool downGround2 = Physics2D.Raycast(right, Vector2.down, downRayLength, GroundLayer);
        if (downGround0 || downGround1 || downGround2) downGround = true;
        else downGround = false;

        bool upGround0 = Physics2D.Raycast(transform.position, Vector2.up, rayLength, GroundLayer);
        bool upGround1 = Physics2D.Raycast(left, Vector2.down, downRayLength, GroundLayer);
        bool upGround2 = Physics2D.Raycast(right, Vector2.down, downRayLength, GroundLayer);
        if (upGround0 || upGround1 || upGround2) upGround = true;
        else upGround = false;

        bool leftGround0 = Physics2D.Raycast(transform.position, Vector2.left, rayLength, GroundLayer);
        bool leftGround1 = Physics2D.Raycast(up, Vector2.left, rayLength, GroundLayer);
        bool leftGround2 = Physics2D.Raycast(down, Vector2.left, rayLength, GroundLayer);
        if (leftGround0 || leftGround1 || leftGround2) leftGround = true;
        else leftGround = false;

        bool rightGround0 = Physics2D.Raycast(transform.position, Vector2.right, rayLength, GroundLayer);
        bool rightGround1 = Physics2D.Raycast(up, Vector2.right, rayLength, GroundLayer);
        bool rightGround2 = Physics2D.Raycast(down, Vector2.right, rayLength, GroundLayer);
        if (rightGround0 || rightGround1 || rightGround2) rightGround = true;
        else rightGround = false;

        if(leftGround2 && rightGround2)
        {
            leftGround = false; rightGround = false;
        }

        if (leftGround1 && rightGround1)
        {
            leftGround = false; rightGround = false;
        }


        if (Input.GetKey(KeyCode.A) && Input.GetKey(KeyCode.D)) moveInput = 0;
        else if (Input.GetKey(KeyCode.A)) moveInput = -1;
        else if (Input.GetKey(KeyCode.D)) moveInput = 1;
        else moveInput = 0;

        if (moveInput == 1 && downGround == true) speed += landAcceleration / 30;
        else if (moveInput == -1 && downGround == true) speed -= landAcceleration / 30;
        else if (moveInput == 1 && downGround == false) speed += airAcceleration / 30;
        else if (moveInput == -1 && downGround == false) speed -= airAcceleration / 30;
        else if (moveInput == 0 && speed >= -minSpeed && speed <= minSpeed) speed = 0;
        else if (moveInput == 0 && downGround == true && speed > minSpeed) speed -= landFrictionAcceleration / 30;
        else if (moveInput == 0 && downGround == true && speed < -minSpeed) speed += landFrictionAcceleration / 30;
        else if (moveInput == 0 && downGround == false && speed > minSpeed) speed -= airFrictionAcceleration / 30;
        else if (moveInput == 0 && downGround == false && speed < -minSpeed) speed += airFrictionAcceleration / 30;
        if (speed > maxSpeed) speed = maxSpeed;
        else if (speed < -maxSpeed) speed = -maxSpeed;

        if (leftGround == true && speed <= 0) speed = 0;
        if (rightGround == true && speed >= 0) speed = 0;


        if (downGround && jump) rb.velocity = new Vector2(speed, jumpForce);
        else if (upGround) rb.velocity = new Vector2(speed, -1);
        else rb.velocity = new Vector2(speed, rb.velocity.y);

        //if (Input.GetKeyDown("space") && downGround == true ) rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        //if (upGround == true && rb.velocity.y > 0) rb.velocity = new Vector2(speed, 0);
    }

    void FixedUpdate()
    {
        counter += 1;
    }

    void Addcoin()
    {
        if (counter > 30) coinNumber += 1;
        counter = 0;
    }

    void Die()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void NextLevel()
    {
        if (coinNumber == targetCoin)  SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}

