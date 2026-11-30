using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using Interfaces;
using UnityEngine;

public class DoorHandler : MonoBehaviour, IInteractable {
	[SerializeField] [OptionalField] private GameObject doorRotate;

	[SerializeField] private bool isUnlocked;

	[SerializeField] private float openSpeed;
	[SerializeField] private float openAngle  = 90;
	[SerializeField] private float closeAngle = 0;

	[SerializeField] private LeanTweenType openAnimationType;

	[SerializeField] private bool doorOpen;

	private bool tweening;

	private void Awake() {
		if (doorRotate == null) doorRotate = gameObject;
	}

	public void Interact() {
		if (doorOpen) {
			ToggleDoor(openAngle, closeAngle);
		} else {
			if (!isUnlocked) return;
			ToggleDoor(closeAngle, openAngle);
		}
	}

	private void ToggleDoor(float from, float to) {
		if (tweening) return;

		tweening = true;
		doorOpen = !doorOpen;

		LeanTween.value(doorRotate, from, to, openSpeed)
		         .setEase(openAnimationType)
		         .setOnUpdate((val) => { doorRotate.transform.localRotation = Quaternion.Euler(0, val, 0); })
		         .setOnComplete(() => { tweening                            = false; });
	}
}