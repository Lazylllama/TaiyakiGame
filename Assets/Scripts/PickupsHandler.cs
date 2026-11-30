using System;
using Interfaces;
using UnityEngine;

public class PickupsHandler : MonoBehaviour, IPickup {
	private Rigidbody rb;
	private Collider  collider;
	private Transform holdPoint;

	private Vector3    spawnPosition;
	private Quaternion spawnRotation;

	private float radius;

	private void Awake() {
		rb       = GetComponent<Rigidbody>();
		collider = GetComponent<Collider>();

		collider.excludeLayers |= (1 << LayerMask.NameToLayer("Player"));

		spawnPosition = transform.position;
		spawnRotation = transform.rotation;
	}

	private void Start() {
		holdPoint = PlayerController.Instance.holdPoint;

		var e = collider.bounds.extents;
		radius = Mathf.Max(e.x, e.y, e.z);
	}

	private void Update() {
		if (transform.position.y < -10f) {
			transform.position = spawnPosition;
			transform.rotation = spawnRotation;
		}
	}

	public void Pickup() {
		rb.isKinematic   = true;
		rb.interpolation = RigidbodyInterpolation.None;

		collider.enabled = false;

		transform.SetParent(holdPoint);

		transform.localPosition = Vector3.zero;
		transform.position      = holdPoint.position;
	}

	public void Drop() {
		var from      = Camera.main != null ? Camera.main.transform.position : holdPoint.position;
		var to        = holdPoint.position;
		var direction = to - from;
		var distance  = direction.magnitude;
		direction /= distance;

		rb.isKinematic   = false;
		rb.interpolation = RigidbodyInterpolation.Interpolate;

		collider.enabled = true;

		if (Physics.SphereCast(from, radius, direction, out var hit, distance, Settings.EnvironmentLayerMask)) {
			Debug.Log("[INFO] Avoiding noclip");
			transform.position = from + direction * hit.distance;
		}

		transform.SetParent(null);
	}
}