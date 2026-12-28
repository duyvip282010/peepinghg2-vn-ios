using System.Collections.Generic;
using PeepingHG2.Event;
using PeepingHG2.Model;
using PeepingHG2.SaveSystem;
using UnityEngine;

namespace PeepingHG2.Manager
{
	public class PPMagneticManager : PPMangerBase
	{
		private Dictionary<string, PPMagneticModel> m_MagneticModels = new Dictionary<string, PPMagneticModel>();

		public event PPSimpleEvent OnMagneticDataChanged;

		public static PPMagneticManager Create()
		{
			return new PPMagneticManager();
		}

		public PPMagneticManager()
		{
			m_MagneticModels = new Dictionary<string, PPMagneticModel>();
		}

		public override void Reload(SavedRecordData_Game data = null, PPSimpleEvent finish = null)
		{
			m_MagneticModels.Clear();
			if (data != null && data.Magnetics != null)
			{
				foreach (SavedMagneticData magnetic in data.Magnetics)
				{
					PPMagneticModel pPMagneticModel = PPMagneticModel.Create(magnetic.Id, (PPWeekday)magnetic.WeekDay, (PPTimeOfDay)magnetic.TimeOfDay, new Vector3(magnetic.PositionX, magnetic.PositionY, magnetic.PositionZ), magnetic.IsOutOfTimeslot, magnetic.HasTriggeredDialogue);
					if (magnetic.HasHomePosition)
					{
						pPMagneticModel.SetHomePosition(new Vector3(magnetic.HomeX, magnetic.HomeY, 0f));
					}
					pPMagneticModel.OnDataChanged += HandleModelChanged;
					m_MagneticModels.Add(magnetic.Id, pPMagneticModel);
				}
			}
			base.Reload(data, finish);
		}

		private void HandleModelChanged()
		{
			OnMagneticDataChanged?.Invoke();
		}

		public PPMagneticModel GetMagnetic(string id)
		{
			if (m_MagneticModels.TryGetValue(id, out var value))
			{
				return value;
			}
			return null;
		}

		public List<PPMagneticModel> GetAllMagnets()
		{
			return new List<PPMagneticModel>(m_MagneticModels.Values);
		}

		public void AddMagnetic(string id, PPWeekday weekDay, PPTimeOfDay timeOfDay, Vector3 position, bool isOutOfTimeslot, bool hasTriggeredDialogue)
		{
			if (!m_MagneticModels.ContainsKey(id))
			{
				PPMagneticModel pPMagneticModel = PPMagneticModel.Create(id, weekDay, timeOfDay, position, isOutOfTimeslot, hasTriggeredDialogue);
				pPMagneticModel.SetHomePosition(position);
				pPMagneticModel.OnDataChanged += HandleModelChanged;
				m_MagneticModels.Add(id, pPMagneticModel);
				HandleModelChanged();
			}
		}

		public bool ResetToHome(string id)
		{
			if (!m_MagneticModels.TryGetValue(id, out var value))
			{
				return true;
			}
			return value.ResetToHome();
		}

		public void RemoveMagnetic(string id)
		{
			if (m_MagneticModels.TryGetValue(id, out var value))
			{
				value.OnDataChanged -= HandleModelChanged;
				m_MagneticModels.Remove(id);
				HandleModelChanged();
			}
		}

		public void UpdateMagnetic(string id, PPWeekday weekDay, PPTimeOfDay timeOfDay, Vector3 position, bool isOutOfTimeslot, bool hasTriggeredDialogue)
		{
			if (m_MagneticModels.TryGetValue(id, out var value))
			{
				value.UpdateData(weekDay, timeOfDay, position, isOutOfTimeslot, hasTriggeredDialogue);
			}
		}

		public void SetDialogueTriggered(string id)
		{
			if (m_MagneticModels.TryGetValue(id, out var value))
			{
				value.SetDialogueTriggered();
			}
		}
	}
}
