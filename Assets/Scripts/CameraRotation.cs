using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraRotation : MonoBehaviour
{


    [SerializeField] Vector2 MouseRotation;
    public Vector3 LookRotation;
    public float LookSpeed;
    public Transform aimTarget;
    public CinemachineCamera freeLookCam;
    public Vector3 freelookEuler;
    public CinemachineOrbitalFollow orbitalFollow;

    public CinemachineInputAxisController inputAxisController;
    public Transform aimCam;
    public Vector3 targetPoint;
    public Quaternion aimCamRotation;
    public Vector3 initialPosition;
    [SerializeField] Transform shoulderFollow;
    [SerializeField] PlayerController playerController;
    RaycastHit hit; 

   


    private bool isSnapped = false;
    [SerializeField] private float hAxisOffset;
    [SerializeField] private float vAxisOffset;



    [SerializeField] WeaponRecoil recoil;


    [SerializeField] Animator animator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       
     
       // animator = playerController.GetComponent<Animator>();
      // freeLookCam.ForceCameraPosition(new Vector3(2,4,6), aimCam.rotation);
        initialPosition = transform.localPosition;
        



    }

    void Awake()
    {
        orbitalFollow = freeLookCam.GetComponent<CinemachineOrbitalFollow>();
        inputAxisController = freeLookCam.GetComponent<CinemachineInputAxisController>();
        hAxisOffset = freeLookCam.transform.eulerAngles.y - orbitalFollow.HorizontalAxis.Value;
        vAxisOffset = orbitalFollow.VerticalAxis.Value - aimCam.eulerAngles.x;
    }


    void cameraRotation(Vector2 MouseRotate)
    {

      


        //transform.rotation = Quaternion.Slerp(transform.rotation, freeLookCam.rotation, 10 * Time.deltaTime);
        if (animator.GetBool("isAiming"))
        {

            inputAxisController.enabled = false;

            // Quaternion freeLookRotationY = Quaternion.Euler(0f, freeLookCam.eulerAngles.y, 0f);
            //  Quaternion freeLookRotationX = Quaternion.Euler(freeLookCam.eulerAngles.x, 0f, 0f);

            if (!isSnapped)
            {
                if (Physics.Raycast(freeLookCam.transform.position, freeLookCam.transform.forward, out hit, 200f))
                {


                   // targetPoint = hit.point;



                }

                else {
                   // targetPoint = freeLookCam.position + (freeLookCam.forward * 200f);

                
                
                
                }



                   LookRotation.y = freeLookCam.transform.eulerAngles.y;
              LookRotation.x = freeLookCam.transform.eulerAngles.x;
               //LookRotation.z = freeLookCam.transform.eulerAngles.z;
  

                if (LookRotation.x > 300) {
                    LookRotation.x -= 360;
                
                
                }


           //   transform.localRotation = Quaternion.Euler(LookRotation.x, 0f, 0f);
             // transform.parent.rotation = Quaternion.Euler(0f, LookRotation.y, 0f);


               // Debug.Log("Value of LookRotationX before snapping: " + LookRotation.x);
                



                isSnapped = true;

            }


               
            //if(freeLookCam.transform.position != aimCam.position || freeLookCam.transform.rotation != aimCam.rotation)
            //{
            //   freeLookCam.ForceCameraPosition(aimCam.position, aimCam.rotation);
            //}





            // transform.parent.rotation = Quaternion.Slerp(transform.parent.rotation, freeLookCam.rotation, 10 * Time.deltaTime);
            //transform.parent.LookAt(aimTarget);
            // if (MouseRotate.sqrMagnitude < 0.01f)
            // {

            //    return;
            //}




            LookRotation.y += MouseRotate.x * LookSpeed;

            
            
            if (animator.GetBool("isFiring"))
            {
                //  //  Debug.Log(animator.GetBool("isFiring"));
                LookRotation.x -= recoil.upRecoilWeaponOffset * Time.deltaTime;
            //   // Debug.Log("IsFiring");


            }
            //else

            //  Debug.Log(animator.GetBool("isFiring"));

            LookRotation.x = Mathf.Clamp(LookRotation.x - MouseRotate.y * LookSpeed, -45, 45);  //subtract lookrotation.x by mouse y to invert the camera movement.
                                                                                                //Clamp it between -45 and 45 degrees to limit the vertical rotation.
                                                                                               
            transform.localRotation = Quaternion.Euler(LookRotation.x, 0f, 0f);
            transform.parent.rotation = Quaternion.Euler(0f, LookRotation.y, 0f);


            










            // transform.parent.rotation = 
            // Quaternion.Euler(0f, transform.rotation.eulerAngles.y, 0f);


            // Vector3 parentEuler = transform.parent.localEulerAngles;
            // parentEuler.y = transform.localEulerAngles.y;  // copy only child's Y
            // transform.parent.localEulerAngles = parentEuler;


            //Vector3 parentEuler = transform.parent.eulerAngles;
            //parentEuler.y = transform.eulerAngles.y;   // match child's world Y rotation
            //transform.parent.eulerAngles = parentEuler;

        }

        else {

            isSnapped = false;
            inputAxisController.enabled = true;

            //if (!alignedWithAimCam) { 

            //        Debug.Log("The aim cam position is: " + aimCam.position + " and the aim cam rotation is: " + aimCam.localEulerAngles);
            //    freeLookCam.ForceCameraPosition(aimCam.position, aimCam.rotation);
            //        alignedWithAimCam = true;

            //}


        }

        
    }


    void SetFreecamRotation() {

        var aimCamEuler = aimCam.eulerAngles;

        

        var hAxisValue = Mathf.DeltaAngle(0, aimCamEuler.y); //clamp the horizontal axis value between -180 and 180 degrees
        var vAxisValue = Mathf.Clamp(Mathf.DeltaAngle(0, aimCamEuler.x + vAxisOffset) , -10f, 45f); //



        if (playerController.aimReleased)
        {

            Debug.Log("The value of the pitch is: " + aimCamEuler.x);

            orbitalFollow.HorizontalAxis.Value = hAxisValue - hAxisOffset; //subtract the horizontal axis value by the offset to align the freelook camera with the aim camera
                                                                           //the offset is needed because the freelook cam axis and yaw rotation are not aligned when the game starts.
            orbitalFollow.VerticalAxis.Value = vAxisValue;
            playerController.aimReleased = false;
        }


    }
    // Update is called once per frame
    void LateUpdate()
    {
        MouseRotation = playerController.MouseRotation;
        cameraRotation(MouseRotation);
        SetFreecamRotation();

        //
        //(freeLookCam.position, freeLookCam.forward * 10f, Color.green);
        //Debug.DrawRay(transform.position, transform.forward * 10f, Color.yellow);

        aimCamRotation = aimCam.rotation;
        freelookEuler = freeLookCam.transform.eulerAngles;

        if (animator.GetBool("isCrouched"))
        {
            transform.position = shoulderFollow.position;



        }
        else transform.localPosition = initialPosition;

        
    }

    private void Update()
    {
       
    }



}


