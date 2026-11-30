using UnityEngine;

public static class Settings {
	public static readonly LayerMask EnvironmentLayerMask =
		LayerMask.GetMask("Environment", "Default", "Interactable");

	public static readonly LayerMask InteractableLayerMask =
		LayerMask.GetMask("Interactable", "Pickup");
}