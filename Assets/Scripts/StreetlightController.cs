using System;
using UnityEngine;

public class StreetlightController : MonoBehaviour {
	[Serializable]
	public class StreetlightConfig {
		public Light lightSource;
		public bool  shouldFlicker;
		public float flickerSpeed = 1f;
	}

	[SerializeField] private float               flickerInterval = 1f;
	[SerializeField] private StreetlightConfig[] streetlights;

	private float timer;

	private void Update() {
		timer += Time.deltaTime;

		if (timer < flickerInterval) return;
		var random = UnityEngine.Random.Range(0, streetlights.Length);
		FlickerLight(streetlights[random]);

		timer = 0;
	}

	private void FlickerLight(StreetlightConfig data) {
		if (!data.shouldFlicker) return;

		LeanTween.value(data.lightSource.gameObject, 0f, 1f, data.flickerSpeed)
		         .setEaseInOutElastic()
		         .setOnUpdate((val) => { data.lightSource.enabled = val is >= 0.95f or < 0.8f; });
	}
}