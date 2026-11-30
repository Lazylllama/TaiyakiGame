using System;
using Interfaces;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class InputHandler : MonoBehaviour {
	public static InputHandler Instance { get; private set; }

	[SerializeField] public InputActionReference moveAction;
	[SerializeField] public InputActionReference dropAction;
	[SerializeField] public InputActionReference pauseAction;
	[SerializeField] public InputActionReference sprintAction;
	[SerializeField] public InputActionReference interactAction;

	[Header("Pickup/Drop")]
	[SerializeField] private float pickupDistance = 2f;
	[SerializeField] private LayerMask pickupLayerMask;

	[Header("Crosshair")]
	[SerializeField] private RawImage crosshairRawImage;
	[SerializeField] private Texture2D defaultCrosshair;
	[SerializeField] private Texture2D interactableCrosshair;


	private IPickup heldItem;

	private void Awake() {
		if (Instance != null && Instance != this) {
			Destroy(this);
		} else {
			Instance = this;
		}

		moveAction.action.Enable();
		sprintAction.action.Enable();

		dropAction.action.Enable();
		dropAction.action.performed += OnDrop;

		pauseAction.action.Enable();
		pauseAction.action.performed += OnPause;

		interactAction.action.Enable();
		interactAction.action.performed += OnInteract;
	}

	private void Update() {
		if (GetLookingAtCollider()) {
			crosshairRawImage.texture = interactableCrosshair;
		} else {
			crosshairRawImage.texture = defaultCrosshair;
		}
	}

	private Collider GetLookingAtCollider() {
		if (!Camera.main) return null;

		var ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

		if (!Physics.Raycast(ray, out var hit, pickupDistance, pickupLayerMask)) return null;
		if (!hit.collider) return null;

		return hit.collider;
	}

	private void OnDrop(InputAction.CallbackContext ctx) {
		if (ctx.performed) {
			Debug.Log($"{ctx.action.name} triggered");
		}
	}

	private void OnPause(InputAction.CallbackContext ctx) {
		if (ctx.performed) {
			Debug.Log($"{ctx.action.name} triggered");
		}
	}

	private void OnInteract(InputAction.CallbackContext ctx) {
		if (ctx.performed) {
			Debug.Log($"{ctx.action.name} triggered");
		}

		if (Camera.main == null) {
			Debug.Log("No camera");
			return;
		}

		if (PlayerController.Instance == null || PlayerController.Instance.holdPoint == null) {
			Debug.Log("No player controller/hold point");
			return;
		}

		if (heldItem != null) heldItem.Drop();
		else {
			var collider = GetLookingAtCollider();
			if (collider == null) return;
			if (!collider.TryGetComponent(out IPickup pickup)) return;

			pickup.Pickup();
			heldItem = pickup;
		}
	}
}