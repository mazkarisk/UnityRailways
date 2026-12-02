using UnityEngine;
using UnityEngine.UIElements;

public class instantiator : MonoBehaviour {
	/// <summary>
	/// 電車のプレハブ
	/// </summary>
	[SerializeField, TooltipAttribute("電車のプレハブ")]
	private GameObject trainPrefab = null;

	void Start() {
		GameObject trainObject = Instantiate(trainPrefab, transform);
		trainObject.name = "Train";
		trainObject.transform.localPosition = new Vector3(0, 0.4f, 0);
		trainObject.transform.localRotation = Quaternion.identity;
		trainObject.transform.localScale = Vector3.one;
	}

	void Update() {

	}
}
