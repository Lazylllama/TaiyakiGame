using System;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour {
	[SerializeField] private Transform playerCamera;
	[SerializeField] public  Transform holdPoint;
	[SerializeField] private float     speed;
	[SerializeField] private float     sprintSpeed;

	public static PlayerController Instance { get; private set; }

	private InputActionReference           move;
	private InputActionReference           sprint;
	private CharacterController            characterController;
	private CinemachineInputAxisController axisController;
	private float                          yVelocity;

	private void Awake() {
		if (Instance != null && Instance != this) {
			Destroy(this);
		} else {
			Instance = this;
		}

		axisController      = GetComponentInChildren<CinemachineInputAxisController>();
		characterController = GetComponent<CharacterController>();
		Cursor.lockState    = CursorLockMode.Locked;
	}

	private void Start() {
		move   = InputHandler.Instance.moveAction;
		sprint = InputHandler.Instance.sprintAction;
	}

	private void Update() {
		axisController.Controllers[0].Input.Gain = Application.isFocused ? Preferences.LookSensitivity : 0;
		axisController.Controllers[1].Input.Gain = Application.isFocused ? -Preferences.LookSensitivity : 0;

		var input       = move.action.ReadValue<Vector2>();
		var isSprinting = sprint.action.IsPressed();

		var forward = playerCamera.forward;
		forward.y = 0;
		forward.Normalize();

		var right = playerCamera.right;
		right.y = 0;
		right.Normalize();

		var currentSpeed = isSprinting ? sprintSpeed : speed;

		yVelocity = characterController.isGrounded ? -1f : yVelocity + Physics.gravity.y * Time.deltaTime;
		characterController.Move(((forward * input.y + right * input.x) * currentSpeed + Vector3.up * yVelocity) *
		                         Time.deltaTime);
	}
}