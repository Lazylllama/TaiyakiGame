using System;
using Interfaces;
using UnityEngine;

public class PickupsHandler : MonoBehaviour, IPickup {
	private Rigidbody rb;
	private Collider  collider;

	private void Awake() {
		rb       = GetComponent<Rigidbody>();
		collider = GetComponent<Collider>();
	}

	public void Pickup() {
		var holdPoint = PlayerController.Instance.holdPoint;

		rb.isKinematic   = true;
		collider.enabled = false;

		transform.localPosition = Vector3.zero;
		transform.position      = holdPoint.position;

		transform.SetParent(holdPoint);
	}

	public void Drop() {
		rb.isKinematic   = false;
		collider.enabled = true;

		transform.SetParent(null);
	}
}