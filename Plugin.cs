using BepInEx;
using GorillaLocomotion;
using Photon.Pun;
using UnityEngine;
using Utilla;
using Valve.VR;

namespace JoystickFlyThing
{
	[BepInPlugin(PluginInfo.GUID, PluginInfo.Name, PluginInfo.Version)]
    [BepInDependency("org.legoandmars.gorillatag.utilla")]
    public class Plugin : BaseUnityPlugin
	{
        public static Vector3 pos;
        bool fly;
        public float speed = 12f;
        void Start() => Utilla.Events.RoomLeft += Left;
        void Left(object sender, Events.RoomJoinedArgs e) => fly = false;
        public void JoyFly()
        {
            Noclip();
            float lx = ControllerInputPoller.instance.leftControllerPrimary2DAxis.x;
            float ly = ControllerInputPoller.instance.leftControllerPrimary2DAxis.y;
            float ry = ControllerInputPoller.instance.rightControllerPrimary2DAxis.y;

            if (lx < 0.1f && lx > -0.1f && ly < 0.1f && ly > -0.1f && ry < 0.1f && ry > -0.1f)
                GorillaTagger.Instance.rigidbody.transform.position = pos;
            else
                pos = GorillaTagger.Instance.rigidbody.transform.position;

            GorillaTagger.Instance.rigidbody.linearVelocity = Vector3.zero;

            GorillaTagger.Instance.rigidbody.transform.position += GTPlayer.Instance.headCollider.transform.right * (Time.deltaTime * (lx * speed));
            GorillaTagger.Instance.rigidbody.transform.position += GTPlayer.Instance.headCollider.transform.forward * (Time.deltaTime * (ly * speed));
            GorillaTagger.Instance.rigidbody.transform.position += new Vector3(0f, Time.deltaTime * (ry * speed), 0f);
        }
        public void Noclip()
        {
            if (ControllerInputPoller.instance.rightControllerIndexFloat > 0.5)
                foreach (MeshCollider meshCollider in Resources.FindObjectsOfTypeAll<MeshCollider>())
                    meshCollider.enabled = false;
            else
                foreach (MeshCollider meshCollider in Resources.FindObjectsOfTypeAll<MeshCollider>())
                    meshCollider.enabled = true;
        }
        void Update()
        {
            if (!PhotonNetwork.InRoom)
                return;
            if (!NetworkSystem.Instance.GameModeString.Contains("MODDED_"))
                return;
            if (SteamVR_Actions.gorillaTag_LeftJoystickClick.stateDown)
            {
                fly = !fly;
                pos = GorillaTagger.Instance.rigidbody.transform.position;
            }
            if (fly)    
                JoyFly();
        }
    }
}