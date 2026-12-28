using TMPro;
using UnityEngine;

namespace LuXuan.UI
{
	public class GameVersionText : MonoBehaviour
	{
		[Tooltip("顯示遊戲版本的文字。")]
		[SerializeField]
		private TMP_Text _text;

		[Tooltip("前綴詞。")]
		public string Prefix = "v";

		[Tooltip("後綴詞。")]
		public string Suffix = "";

		public void Start()
		{
			SetText(Application.version);
		}

		public void SetText(string version)
		{
			_text.text = Prefix + version + Suffix;
		}
	}
}
