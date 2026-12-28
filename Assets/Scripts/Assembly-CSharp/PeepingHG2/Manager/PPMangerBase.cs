using Common.Utilities;
using PeepingHG2.Event;
using PeepingHG2.Messenger;
using PeepingHG2.SaveSystem;

namespace PeepingHG2.Manager
{
	public class PPMangerBase
	{
		protected PPMainApplication m_MainApplication => Singleton<PPMainApplication>.Instance;

		protected PPGameTimeManager m_GameTimeManager => m_MainApplication.GameTimeManager;

		protected PPCharacterSettingManager m_CharacterSettingManager => m_MainApplication.CharacterSettingManager;

		protected PPStoryManager m_StoryManager => m_MainApplication.StoryManager;

		protected PPInteractableManager m_InteractableManager => m_MainApplication.InteractableManager;

		protected PPMessengerManager m_MessengerManager => m_MainApplication.MessengerManager;

		protected PPGameManager m_GameManager => m_MainApplication.GameManager;

		protected PPKeywordManager m_KeywordManager => m_MainApplication.KeywordManager;

		protected PPTaskManager m_TaskManager => m_MainApplication.TaskManager;

		protected PPWebpageManager m_WebpageManager => m_MainApplication.WebpageManager;

		public virtual void Reload(SavedRecordData_Game data = null, PPSimpleEvent finish = null)
		{
			finish?.Invoke();
		}
	}
}
