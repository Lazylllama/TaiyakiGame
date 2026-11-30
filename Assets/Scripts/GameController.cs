using UnityEngine;

public class GameController : MonoBehaviour {
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetLeanTween() => LeanTween.reset();
}