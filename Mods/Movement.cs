using System;
using System.Collections.Generic;
using System.Text;
using GorillaLocomotion;
using UnityEngine;

namespace StupidTemplate.Mods
{
    internal class Movement
    {

        public static void GodSpeed()
        {
            GTPlayer.Instance.maxJumpSpeed = 35f;
        }

        public static void FastSpeed()
        {
            GTPlayer.Instance.maxJumpSpeed = 22f;
        }

        public static void MosaSpeed()
        {
            GTPlayer.Instance.maxJumpSpeed = 9f;
        }

        public static void SpeedBoost()
        {
            GTPlayer.Instance.maxJumpSpeed = 15f;
        }

        public static void Fly()
        {
            if (ControllerInputPoller.instance.rightControllerPrimaryButton)
            {
                GTPlayer.Instance.transform.position += GTPlayer.Instance.headCollider.transform.forward * Time.deltaTime * 20f;
                GTPlayer.Instance.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
            }
        }
        public static GameObject lplat, rplat;
        public static void Platforms()
        {
            if (ControllerInputPoller.instance.rightGrab & rplat == null)
            {
                rplat = GameObject.CreatePrimitive(PrimitiveType.Cube);
                rplat.transform.localScale = new Vector3(0.025f, 0.3f, 0.4f);
                rplat.transform.rotation = GorillaTagger.Instance.rightHandTransform.rotation;
                rplat.transform.position = GorillaTagger.Instance.rightHandTransform.position;
                rplat.GetComponent<Renderer>().material.shader = Shader.Find("Gorillatag/UberShader");
                rplat.GetComponent<Renderer>().material.color = Color.blue;
            }
            if (ControllerInputPoller.instance.leftGrab && lplat == null)
            {
                lplat = GameObject.CreatePrimitive(PrimitiveType.Cube);
                lplat.transform.localScale = new Vector3(0.025f, 0.3f, 0.4f);
                lplat.transform.rotation = GorillaTagger.Instance.leftHandTransform.rotation;
                lplat.transform.position = GorillaTagger.Instance.leftHandTransform.position;
                lplat.GetComponent<Renderer>().material.shader = Shader.Find("Gorillatag/UberShader");
                lplat.GetComponent<Renderer>().material.color = Color.blue;
            }
            if (ControllerInputPoller.instance.rightGrab && rplat != null)
            {
                rplat.Destroy();
                rplat = null;
            }
            if (ControllerInputPoller.instance.leftGrab && lplat != null)
            {
                lplat.Destroy();
                lplat = null;
            }
        }
    }
}