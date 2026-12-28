using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.InputSystem;

public class playerMove : MonoBehaviour
{
    Vector3 Screenshake;
    public enum OSTYPE
    {
        DESKTOP,
        XR_RUNTIME,
        CAVE
    }

    [SerializeField]
    public OSTYPE LaunchType;
    public float speed = 3.0F;
    Transform Camparent;
    public Vector2 MouseSensitivity;
    private Vector3 moveDirection = Vector3.zero;
    private CharacterController controller;
    float ylook;
    float timeval;
    public InputActionAsset PI;


    [SerializeField]
    GameObject CaveCamInstance;
    [SerializeField]
    GameObject XRCamInstance;
    InputActionMap PLRACT;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        PLRACT = PI.FindActionMap("PLAYER");
        PLRACT.Enable();
        if (LaunchType == OSTYPE.XR_RUNTIME)
        {
            CaveCamInstance.SetActive(false);
            XRCamInstance.SetActive(true);
        }
        else
        {
            CaveCamInstance.SetActive(true);
            Camparent = CaveCamInstance.transform;
            XRCamInstance.SetActive(false);
        }
        //Internally reference the character controller component (Hopefully) attached to the player
        controller = GetComponent<CharacterController>();

        //Checks for if running on desktop, then lockes the cursor
        if(LaunchType == OSTYPE.DESKTOP)
        {
            Cursor.lockState = CursorLockMode.Locked;
        }

        //For the sin waves related to the camera shake function
        timeval = 0;
    }

    void Update()
    {
        //loop the camera shake value by increments of 10, just in case the player plays the game
        //for idek how long, and the computer has to multiply unreasonably long numbers
        timeval = timeval < 10 ? timeval + Time.deltaTime : 0;

        //Slowly interpolate the screenshake value to zero, and if it gets close enough just set it to zero
        //This is because I don't want it haning at a really small number, forever approaching zero but never reaching it
        Screenshake = Screenshake.magnitude > 0.01f ? Vector2.Lerp(Screenshake, Vector2.zero, Time.deltaTime) : Vector2.zero;

        //Set the sine wave value for both the x and y axis
        Vector2 SinVal = new Vector2(Mathf.Sin(Time.time* 5f)* 5f, Mathf.Sin(Time.time * 7f));

        //If not using the cave system...
        if(LaunchType != OSTYPE.CAVE)
        {
            //Apply looking up and down
            ylook = Mathf.Clamp(ylook - PLRACT.FindAction("Mouse").ReadValue<Vector2>().y * MouseSensitivity.y, -89, 89);
        }

        if(Camparent != null)
        {
            //Before I update the camera looking up and down, as well as the shaking variable,
            //I need to first check if it was referenced in the editor
            Camparent.localRotation = Quaternion.Euler(ylook * MouseSensitivity.x + SinVal.x * Screenshake.y, SinVal.y * Screenshake.x, Mathf.Sin(Time.time * 20) * Screenshake.z);
        }

        //Rotate the player based on the mouse's movement
        transform.Rotate(0, PLRACT.FindAction("Mouse").ReadValue<Vector2>().x, 0);

        //I would just multiply transform.forward by the z value of MoveDirection and transform.right by the x value
        //but this works too I guess
        print(PLRACT);
        //NVM I CHANGED IT
        moveDirection = new Vector3(PLRACT.FindAction("Move").ReadValue<Vector2>().x, 0, PLRACT.FindAction("Move").ReadValue<Vector2>().y);

        Transform facing = LaunchType == OSTYPE.XR_RUNTIME ? XRCamInstance.transform : transform;
        Vector3 forward = new Vector3(facing.forward.x, 0, facing.forward.z);
        moveDirection = forward * moveDirection.z + Vector3.Cross(forward, Vector3.up) * -moveDirection.x;
        moveDirection *= speed;

        //Apply the movement to the character controller
        controller.Move(moveDirection * Time.deltaTime);
    }

    public void ShakeCam(Vector2 Shakeamt)
    {
        //If it's not in vr
        if(LaunchType != OSTYPE.XR_RUNTIME)
        {
            //Apply the shave value
            Screenshake = new Vector3(Shakeamt.x, Shakeamt.y, Shakeamt.x);
            timeval = Random.Range(0, 5f);
        }
    }
}
