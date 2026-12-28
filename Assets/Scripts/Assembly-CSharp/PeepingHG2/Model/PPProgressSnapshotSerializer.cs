using System;
using LuXuan.SaveSystem.Newtonsoft;
using PeepingHG2.SaveSystem;

namespace PeepingHG2.Model
{
	public static class PPProgressSnapshotSerializer
	{
		private static readonly SavedDataSerializer_NewtonJson s_PrettySerializer = new SavedDataSerializer_NewtonJson(prettyPrint: true);

		private static readonly SavedDataSerializer_NewtonJson s_Reader = new SavedDataSerializer_NewtonJson();

		public static string ToJson(SavedRecordData_Game data)
		{
			return s_PrettySerializer.Serialize(data);
		}

		public static SavedRecordData_Game FromJson(string json)
		{
			if (string.IsNullOrEmpty(json))
			{
				return null;
			}
			try
			{
				return s_Reader.Deserialize<SavedRecordData_Game>(json);
			}
			catch (Exception ex)
			{
				PPLog.Error("[ProgressSnapshot] JSON 解析失敗：" + ex.Message);
				return null;
			}
		}
	}
}
