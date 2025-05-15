using UnityEngine;
using System.Collections;

namespace Assets.Scripts.Observation_tools
{
	public class ObservationTool : MonoBehaviour
	{
        [SerializeField] private float detectionRadious;
        [SerializeField] private float detectionYOffset;

        private SphereCollider detector;
		private GameObject detectionSphere;

        private bool active = false;


        protected virtual void Awake()
        {
            CreateDetector();
        }
        


        public void ShowRadious()
        {
			detectionSphere.SetActive(true);
        }
        public void HideRadious()
        {
            detectionSphere.SetActive(false);
        }

		protected virtual void CreateDetector()
		{

            detector = gameObject.AddComponent<SphereCollider>();
            BoxCollider boxCollider = gameObject.GetComponent<BoxCollider>();
            Vector3 detectCenter = new Vector3(boxCollider.center.x, 0+detectionYOffset, boxCollider.center.z);
            detector.center = detectCenter;
            detector.radius = detectionRadious;
            detector.isTrigger = true;

            detectionSphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            detectionSphere.transform.SetParent(transform);
            detectionSphere.transform.localPosition = detector.center;
            detectionSphere.transform.localScale = Vector3.one * detector.radius * 2f;

            Renderer sphereRenderer = detectionSphere.GetComponent<Renderer>();

            sphereRenderer.material.shader = Shader.Find("Universal Render Pipeline/Complex Lit");
            sphereRenderer.material.SetFloat("_Surface", 1); 
            sphereRenderer.material.SetOverrideTag("RenderType", "Transparent");
            sphereRenderer.material.SetFloat("_Blend", 0);
            sphereRenderer.material.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            sphereRenderer.material.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            sphereRenderer.material.SetInt("_ZWrite", 0);
            sphereRenderer.material.DisableKeyword("_ALPHATEST_ON");
            sphereRenderer.material.EnableKeyword("_ALPHABLEND_ON");
            sphereRenderer.material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            sphereRenderer.material.renderQueue = 3000;

            Color lightBlue = new Color(0.5f, 0.8f, 1f, 0.1f);
            sphereRenderer.material.color = lightBlue;


        }

        public void  Activate()
        {
            this.HideRadious();
            active = true;
        }

        public void SetActive(bool active)
        {
            this.active = active;
            GetComponent<SphereCollider>().enabled = active;
        }

        protected virtual void OnTriggerEnter(Collider collider)
        {
            if (!active || collider.gameObject.tag != "Poacher") return;
            
            ObservationManager.manager.PoacherDetected(collider.gameObject);
            PoacherBehavior pb =  collider.gameObject.GetComponent<PoacherBehavior>();
            if (pb != null) pb.UpdateVisibility(true);
            
        }
        protected virtual void OnTriggerExit(Collider collider)
        {
            if (!active || collider.gameObject.tag != "Poacher") return;
            PoacherBehavior pb = collider.gameObject.GetComponent<PoacherBehavior>();
            if (pb != null) pb.UpdateVisibility(false);

        }

    }
}