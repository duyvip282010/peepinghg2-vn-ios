using UnityEngine;

namespace PeepingHG2.SceneManagement
{
	public static class SceneLoadingBoost
	{
		private const int k_UploadTimeSliceMs = 16;

		private const int k_UploadBufferSizeMB = 128;

		private static bool s_Active;

		private static ThreadPriority s_PrevPriority;

		private static int s_PrevTimeSlice;

		private static int s_PrevBufferSize;

		public static void Begin()
		{
			if (!s_Active)
			{
				s_Active = true;
				s_PrevPriority = Application.backgroundLoadingPriority;
				s_PrevTimeSlice = QualitySettings.asyncUploadTimeSlice;
				s_PrevBufferSize = QualitySettings.asyncUploadBufferSize;
				Application.backgroundLoadingPriority = ThreadPriority.High;
				QualitySettings.asyncUploadTimeSlice = Mathf.Max(s_PrevTimeSlice, 16);
				QualitySettings.asyncUploadBufferSize = Mathf.Max(s_PrevBufferSize, 128);
			}
		}

		public static void End()
		{
			if (s_Active)
			{
				s_Active = false;
				Application.backgroundLoadingPriority = s_PrevPriority;
				QualitySettings.asyncUploadTimeSlice = s_PrevTimeSlice;
				QualitySettings.asyncUploadBufferSize = s_PrevBufferSize;
			}
		}
	}
}
