using NUnit.Framework;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Animations.Rigging;
public class RigManager : MonoBehaviour
{

    public RigBuilder RigBuilder;
    public List<RigLayer> RigLayers;

    [SerializeField] private PlayerController playerController;

    Animator animator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        RigLayers = RigBuilder.layers;
       RigLayers[0].active = false;
       // RigLayers[1].active = false;
    }

    private void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        playerController = GetComponent<PlayerController>();
    }

    // Update is called once per frame
    void Update()
    {
        bool isSprinting = animator.GetBool("isSprinting");
        bool isAiming = animator.GetBool("isAiming");

        if (isSprinting)
        {
            Debug.Log("This should be activated");
            RigLayers[1].active = true;
        }
        else if (isAiming)
        {
            RigLayers[0].active = true;
            RigLayers[1].active = true;
        }
        else
        {
            RigLayers[0].active = false;
           // RigLayers[1].active = false;
        }
    }




    private void WalkAnimationEvent() {
      //  RigLayers[0].active = true;
      //  RigLayers[1].active = true;
        
    
    
    }

   
}
