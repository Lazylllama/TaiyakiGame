using Interfaces;
using UnityEngine;

public class LightSwitchHandler : MonoBehaviour, IInteractable {
	[SerializeField] private Light[]    lightSources;
	[SerializeField] private GameObject leverObject;

	[SerializeField] private LeanTweenType leverAnimationType  = LeanTweenType.easeInOutExpo;
	[SerializeField] private float         leverAnimationSpeed = 0.5f;

	[SerializeField] private float leverOnAngle  = 45f;
	[SerializeField] private float leverOffAngle = 135f;

	[SerializeField] private bool isOn;

	private bool isInteracting;

	public void Interact() {
		if (isInteracting) return;
		isInteracting = true;
		isOn          = !isOn;

		LeanTween.rotateZ(leverObject, isOn ? leverOnAngle : leverOffAngle, leverAnimationSpeed)
		         .setEase(leverAnimationType)
		         .setOnComplete(() => {
			                        foreach (var lightSource in lightSources) {
				                        lightSource.enabled = isOn;
			                        }

			                        isInteracting = false;
		                        });
	}
}