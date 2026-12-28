using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Common.Utilities
{
	public class ReadGoogleSheets
	{
		public enum TableSource
		{
			Remote = 0,
			LocalSnapshot = 1
		}

		public class SnapshotChange
		{
			public string Name;

			public string SheetId;

			public string Gid;

			public string OldCsv;

			public string NewCsv;

			public List<List<string>> OldRows;

			public List<List<string>> NewRows;

			public bool PreviewOnly;

			public int HeaderRows = 2;
		}

		public const char Determiner = ';';

		public const int MaxConsecutiveEmptyRows = 3;

		public const int DefaultHeaderRows = 2;

		public const string SnapshotDirectory = "Assets/Main/Metas/Sheets";

		public static TableSource Source = TableSource.Remote;

		public static bool PreviewOnly = false;

		public static Func<SnapshotChange, bool> SnapshotChangeConfirmer;

		public static readonly char[] MultiSep = new char[2] { ';', ',' };

		public static void FillData<T>(string id, string gridId, Action<List<T>> calBack) where T : new()
		{
			FillData(id, gridId, null, (List<T> lst, List<int> sheetRows) =>
			{
				calBack(lst);
			});
		}

		public static void FillData<T>(string id, string gridId, string snapshotName, Action<List<T>> calBack) where T : new()
		{
			FillData(id, gridId, snapshotName, (List<T> lst, List<int> sheetRows) =>
			{
				calBack(lst);
			});
		}

		public static void FillData<T>(string id, string gridId, Action<List<T>, List<int>> calBack) where T : new()
		{
			FillData(id, gridId, null, calBack);
		}

		public static void FillData<T>(string id, string gridId, string snapshotName, Action<List<T>, List<int>> calBack) where T : new()
		{
			List<Sprite> listSprites = null;
			List<Texture> textures = null;
			List<Material> listMaterials = null;
			List<GameObject> listGameObjects = null;
			List<AudioClip> listAudioClips = null;
			GetTable(id, gridId, snapshotName, (List<List<string>> arr) =>
			{
				Type typeFromHandle = typeof(T);
				List<T> list = new List<T>();
				List<int> dataRowIndices = GetDataRowIndices(arr);
				for (int i = 0; i < dataRowIndices.Count; i++)
				{
					list.Add(new T());
				}
				List<string> list2 = arr[0];
				for (int j = 0; j < list2.Count; j++)
				{
					if (!string.IsNullOrEmpty(list2[j]))
					{
						FieldInfo field = typeFromHandle.GetField(list2[j].Replace("\r", string.Empty), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
						if (field != null)
						{
							for (int k = 0; k < list.Count; k++)
							{
								int index = dataRowIndices[k];
								if (arr[index][j] == null)
								{
									arr[index][j] = string.Empty;
								}
								string value = arr[index][j].Replace("\r", string.Empty);
								Type fieldType = field.FieldType;
								if (!string.IsNullOrEmpty(value))
								{
									if (field.FieldType.IsGenericType || field.FieldType.IsArray)
									{
										string text = ((!fieldType.IsGenericType) ? fieldType.Name.Substring(0, fieldType.Name.Length - 2) : fieldType.GenericTypeArguments[0].Name);
										switch (text)
										{
										case "Int32":
										{
											IEnumerable<int> source = value.Split(';').Select(int.Parse);
											if (fieldType.IsGenericType)
											{
												field.SetValue(list[k], source.ToList());
											}
											else
											{
												field.SetValue(list[k], source.ToArray());
											}
											break;
										}
										case "Float":
										{
											IEnumerable<float> source2 = value.Split(';').Select(ParseFloatInvariant);
											if (fieldType.IsGenericType)
											{
												field.SetValue(list[k], source2.ToList());
											}
											else
											{
												field.SetValue(list[k], source2.ToArray());
											}
											break;
										}
										case "Single":
										{
											IEnumerable<float> source3 = value.Split(';').Select(ParseFloatInvariant);
											if (fieldType.IsGenericType)
											{
												field.SetValue(list[k], source3.ToList());
											}
											else
											{
												field.SetValue(list[k], source3.ToArray());
											}
											break;
										}
										case "String":
										{
											string[] array4 = value.Split(';');
											List<string> list7 = new List<string>();
											string[] array2 = array4;
											foreach (string text2 in array2)
											{
												if (!string.IsNullOrEmpty(text2))
												{
													list7.Add(text2);
												}
											}
											if (fieldType.IsGenericType)
											{
												field.SetValue(list[k], list7.ToList());
											}
											else
											{
												field.SetValue(list[k], list7.ToArray());
											}
											break;
										}
										case "Sprite":
										{
											if (listSprites == null)
											{
												listSprites = GetAllSpriteAssetsAtPath("Assets");
											}
											string[] array3 = value.Split(';');
											List<Sprite> list6 = new List<Sprite>();
											string[] array2 = array3;
											foreach (string spriteName in array2)
											{
												if (!string.IsNullOrEmpty(spriteName))
												{
													Sprite item2 = listSprites.Find((Sprite s) => s.name == spriteName);
													list6.Add(item2);
												}
											}
											if (fieldType.IsGenericType)
											{
												field.SetValue(list[k], list6.ToList());
											}
											else
											{
												field.SetValue(list[k], list6.ToArray());
											}
											break;
										}
										case "Material":
										{
											if (listSprites == null)
											{
												listSprites = GetAllSpriteAssetsAtPath("Assets");
											}
											string[] array = value.Split(';');
											List<Material> list5 = new List<Material>();
											string[] array2 = array;
											foreach (string materialName in array2)
											{
												if (!string.IsNullOrEmpty(materialName))
												{
													Material item = listMaterials.Find((Material s) => s.name == materialName);
													list5.Add(item);
												}
											}
											if (fieldType.IsGenericType)
											{
												field.SetValue(list[k], list5.ToList());
											}
											else
											{
												field.SetValue(list[k], list5.ToArray());
											}
											break;
										}
										case "Texture":
										{
											if (listSprites == null)
											{
												listSprites = GetAllSpriteAssetsAtPath("Assets");
											}
											string[] array5 = value.Split(';');
											List<Texture> list8 = new List<Texture>();
											string[] array2 = array5;
											foreach (string item3 in array2)
											{
												if (!string.IsNullOrEmpty(item3))
												{
													Texture item4 = textures.Find((Texture s) => s.name == item3);
													list8.Add(item4);
												}
											}
											if (fieldType.IsGenericType)
											{
												field.SetValue(list[k], list8.ToList());
											}
											else
											{
												field.SetValue(list[k], list8.ToArray());
											}
											break;
										}
										case "GameObject":
										{
											if (listSprites == null)
											{
												listSprites = GetAllSpriteAssetsAtPath("Assets");
											}
											string[] array6 = value.Split(';');
											List<GameObject> list9 = new List<GameObject>();
											string[] array2 = array6;
											foreach (string materialName2 in array2)
											{
												if (!string.IsNullOrEmpty(materialName2))
												{
													GameObject item5 = listGameObjects.Find((GameObject s) => s.name == materialName2);
													list9.Add(item5);
												}
											}
											if (fieldType.IsGenericType)
											{
												field.SetValue(list[k], list9.ToList());
											}
											else
											{
												field.SetValue(list[k], list9.ToArray());
											}
											break;
										}
										default:
										{
											Type childType = Type.GetType(text);
											if (childType.IsEnum)
											{
												List<object> list3 = (from s in value.Split(';')
													select Convert.ChangeType(Enum.Parse(childType, s), childType)).ToList();
												IList list4;
												if (fieldType.IsGenericType)
												{
													list4 = (IList)Activator.CreateInstance(field.FieldType);
													foreach (object item6 in list3)
													{
														list4.Add(item6);
													}
												}
												else
												{
													list4 = Array.CreateInstance(childType, Enumerable.Count(list3));
													for (int num = 0; num < Enumerable.Count(list3); num++)
													{
														list4[num] = list3[num];
													}
												}
												if (fieldType.IsGenericType)
												{
													field.SetValue(list[k], list4);
												}
												else
												{
													field.SetValue(list[k], list4 as Array);
												}
											}
											break;
										}
										}
									}
									else if (fieldType.IsEnum)
									{
										object value2 = Enum.Parse(field.FieldType, value);
										field.SetValue(list[k], value2);
									}
									else if (fieldType.Name == "Vector3")
									{
										string[] array7 = value.Replace("(", string.Empty).Replace(")", string.Empty).Split(',');
										field.SetValue(value: new Vector3(ParseFloatInvariant(array7[0]), ParseFloatInvariant(array7[1]), ParseFloatInvariant(array7[2])), obj: list[k]);
									}
									else if (fieldType.Name == "Sprite")
									{
										if (listSprites == null)
										{
											listSprites = GetAllSpriteAssetsAtPath("Assets");
										}
										Sprite value3 = listSprites.Find((Sprite s) => s.name == value);
										field.SetValue(list[k], value3);
									}
									else if (fieldType.Name == "Texture")
									{
										if (textures == null)
										{
											textures = GetAllTextureAssetsAtPath("Assets");
										}
										Texture value4 = textures.Find((Texture s) => s.name == value);
										field.SetValue(list[k], value4);
									}
									else if (fieldType.Name == "Material")
									{
										if (listMaterials == null)
										{
											listMaterials = GetAllMaterialAssetsAtPath("Assets");
										}
										Material value5 = listMaterials.Find((Material s) => s.name == value);
										field.SetValue(list[k], value5);
									}
									else if (fieldType.Name == "GameObject")
									{
										if (listGameObjects == null)
										{
											listGameObjects = GetAllGameObjectsAssetsAtPath("Assets");
										}
										GameObject value6 = listGameObjects.Find((GameObject s) => s.name == value);
										field.SetValue(list[k], value6);
									}
									else if (fieldType.Name == "AudioClip")
									{
										if (listAudioClips == null)
										{
											listAudioClips = GetAllAudioClipsAtPath("Assets");
										}
										AudioClip value7 = listAudioClips.Find((AudioClip s) => s.name == value);
										field.SetValue(list[k], value7);
									}
									else if (fieldType.Name == "Color")
									{
										ColorUtility.TryParseHtmlString(value, out var color);
										field.SetValue(list[k], color);
									}
									else
									{
										object value8 = Convert.ChangeType(value, field.FieldType, CultureInfo.InvariantCulture);
										field.SetValue(list[k], value8);
									}
								}
							}
						}
					}
				}
				List<int> list10 = new List<int>();
				foreach (int item7 in dataRowIndices)
				{
					list10.Add(item7 + 1);
				}
				calBack(list, list10);
			});
		}

		public static float ParseFloatInvariant(string s)
		{
			return float.Parse(s, NumberStyles.Float, CultureInfo.InvariantCulture);
		}

		public static List<int> GetDataRowIndices(List<List<string>> arr)
		{
			return GetDataRowIndices(arr, 2);
		}

		public static List<int> GetDataRowIndices(List<List<string>> arr, int headerRows)
		{
			List<int> list = new List<int>();
			int num = 0;
			for (int i = headerRows; i < arr.Count; i++)
			{
				if (arr[i].Count == 0 || string.IsNullOrEmpty(arr[i][0]))
				{
					num++;
					if (num > 3)
					{
						break;
					}
				}
				else
				{
					num = 0;
					list.Add(i);
				}
			}
			return list;
		}

		public static string GetSnapshotPath(string sheetId, string gridId, string snapshotName)
		{
			string text = (string.IsNullOrEmpty(snapshotName) ? (sheetId + "_" + CleanGid(gridId)) : snapshotName);
			char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
			foreach (char oldChar in invalidFileNameChars)
			{
				text = text.Replace(oldChar, '_');
			}
			return "Assets/Main/Metas/Sheets/" + text + ".csv";
		}

		private static string CleanGid(string gridId)
		{
			if (string.IsNullOrEmpty(gridId))
			{
				return "0";
			}
			int num = gridId.IndexOf('#');
			if (num < 0)
			{
				return gridId;
			}
			return gridId.Substring(0, num);
		}

		public static void GetTable(string sheetId, string gridId, Action<List<List<string>>> callBack)
		{
			GetTable(sheetId, gridId, null, callBack);
		}

		public static void GetTable(string sheetId, string gridId, string snapshotName, Action<List<List<string>>> callBack)
		{
			string snapshotPath = GetSnapshotPath(sheetId, gridId, snapshotName);
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(snapshotPath);
			string text;
			if (Source == TableSource.LocalSnapshot)
			{
				if (!File.Exists(snapshotPath))
				{
					Debug.LogError("[Sheet] " + fileNameWithoutExtension + "：找不到本地快照 " + snapshotPath + "，無法離線重建。先用 Google Sheet 同步一次建立快照。");
					return;
				}
				List<List<string>> list = ParseCsv(NormalizeCsvText(File.ReadAllText(snapshotPath)));
				if (IsValidTable(list, fileNameWithoutExtension, snapshotPath))
				{
					Debug.Log("[Sheet] " + fileNameWithoutExtension + "：從本地快照重建（" + snapshotPath + "）。");
					callBack(list);
				}
			}
			else if (TryDownload("https://docs.google.com/spreadsheets/d/" + sheetId + "/export?format=csv&gid=" + CleanGid(gridId), fileNameWithoutExtension, out text))
			{
				ProcessTable(sheetId, gridId, snapshotName, text, 2, updateSnapshot: true, callBack);
			}
		}

		public static void ProcessTable(string sheetId, string gridId, string snapshotName, string csvText, int headerRows, bool updateSnapshot, Action<List<List<string>>> callBack)
		{
			string snapshotPath = GetSnapshotPath(sheetId, gridId, snapshotName);
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(snapshotPath);
			csvText = NormalizeCsvText(csvText);
			List<List<string>> list = ParseCsv(csvText);
			if (list == null || list.Count < headerRows || list[0].TrueForAll(string.IsNullOrEmpty))
			{
				Debug.LogError($"[Sheet] {fileNameWithoutExtension}：表格至少要有 {headerRows} 列表頭，拿到的內容不像資料表，已中止，資料保持原樣。");
				return;
			}
			string text = (File.Exists(snapshotPath) ? NormalizeCsvText(File.ReadAllText(snapshotPath)) : null);
			bool flag = text == null || !string.Equals(text, csvText, StringComparison.Ordinal);
			if (PreviewOnly || (flag && text != null))
			{
				if (SnapshotChangeConfirmer != null)
				{
					SnapshotChange arg = new SnapshotChange
					{
						Name = fileNameWithoutExtension,
						SheetId = sheetId,
						Gid = CleanGid(gridId),
						OldCsv = text,
						NewCsv = csvText,
						OldRows = ((text == null) ? null : ParseCsv(text)),
						NewRows = list,
						PreviewOnly = PreviewOnly,
						HeaderRows = headerRows
					};
					bool flag2 = SnapshotChangeConfirmer(arg);
					if (PreviewOnly)
					{
						return;
					}
					if (!flag2)
					{
						Debug.Log("[Sheet] " + fileNameWithoutExtension + "：已取消同步，資料與快照都未更動。");
						return;
					}
				}
				else if (PreviewOnly)
				{
					Debug.LogWarning("[Sheet] " + fileNameWithoutExtension + "：只比對模式但沒有掛比對器（SnapshotChangeConfirmer），略過。");
					return;
				}
			}
			callBack(list);
			if (flag & updateSnapshot)
			{
				WriteSnapshot(snapshotPath, csvText, fileNameWithoutExtension, text == null);
			}
			else if (flag)
			{
				Debug.Log("[Sheet] " + fileNameWithoutExtension + "：這次只套用部分欄位，快照不更新，下次同步仍會列出全部差異。");
			}
		}

		public static string ToCsv(List<List<string>> rows)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (List<string> row in rows)
			{
				for (int i = 0; i < row.Count; i++)
				{
					if (i > 0)
					{
						stringBuilder.Append(',');
					}
					string text = row[i] ?? string.Empty;
					if (text.IndexOfAny(new char[4] { ',', '"', '\n', '\r' }) >= 0)
					{
						stringBuilder.Append('"').Append(text.Replace("\"", "\"\"")).Append('"');
					}
					else
					{
						stringBuilder.Append(text);
					}
				}
				stringBuilder.Append('\n');
			}
			return stringBuilder.ToString();
		}

		private static bool TryDownload(string url, string displayName, out string text)
		{
			text = null;
			using WWW wWW = new WWW(url);
			while (!wWW.isDone)
			{
			}
			if (!string.IsNullOrEmpty(wWW.error))
			{
				Debug.LogError("[Sheet] " + displayName + "：下載失敗（" + wWW.error + "），已中止同步，Meta 保持原樣。\n" + url);
				return false;
			}
			string text2 = null;
			if (wWW.responseHeaders != null)
			{
				foreach (KeyValuePair<string, string> responseHeader in wWW.responseHeaders)
				{
					if (responseHeader.Key.Equals("CONTENT-TYPE", StringComparison.OrdinalIgnoreCase))
					{
						text2 = responseHeader.Value;
					}
				}
			}
			string text3 = wWW.text ?? string.Empty;
			if ((text2 != null && text2.IndexOf("text/html", StringComparison.OrdinalIgnoreCase) >= 0) || text3.TrimStart().StartsWith("<", StringComparison.Ordinal))
			{
				Debug.LogError("[Sheet] " + displayName + "：Google 回的是網頁不是 CSV，通常是試算表沒設「知道連結的使用者可檢視」，或 Sheet Id／Gid 錯了。已中止同步，Meta 保持原樣。\n" + url);
				return false;
			}
			if (string.IsNullOrWhiteSpace(text3))
			{
				Debug.LogError("[Sheet] " + displayName + "：下載內容是空的，已中止同步，Meta 保持原樣。\n" + url);
				return false;
			}
			text = text3;
			return true;
		}

		private static bool IsValidTable(List<List<string>> rows, string displayName, string source)
		{
			if (rows == null || rows.Count < 2 || rows[0].TrueForAll(string.IsNullOrEmpty))
			{
				Debug.LogError("[Sheet] " + displayName + "：表格至少要有欄名列與型別列，拿到的內容不像資料表，已中止同步，Meta 保持原樣。\n" + source);
				return false;
			}
			return true;
		}

		public static string NormalizeCsvText(string text)
		{
			if (string.IsNullOrEmpty(text))
			{
				return string.Empty;
			}
			if (text[0] == '\ufeff')
			{
				text = text.Substring(1);
			}
			return text.Replace("\r\n", "\n").Replace('\r', '\n');
		}

		private static void WriteSnapshot(string path, string csvText, string displayName, bool isFirst)
		{
		}

		private static List<List<string>> ParseCsv(string text)
		{
			List<List<string>> list = new List<List<string>>();
			List<string> list2 = new List<string>();
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = false;
			for (int i = 0; i < text.Length; i++)
			{
				char c = text[i];
				if (flag)
				{
					if (c == '"')
					{
						if (i + 1 < text.Length && text[i + 1] == '"')
						{
							stringBuilder.Append('"');
							i++;
						}
						else
						{
							flag = false;
						}
					}
					else
					{
						stringBuilder.Append(c);
					}
					continue;
				}
				switch (c)
				{
				case '"':
					flag = true;
					break;
				case ',':
					list2.Add(stringBuilder.ToString());
					stringBuilder.Length = 0;
					break;
				case '\n':
					list2.Add(stringBuilder.ToString());
					stringBuilder.Length = 0;
					list.Add(list2);
					list2 = new List<string>();
					break;
				default:
					stringBuilder.Append(c);
					break;
				case '\r':
					break;
				}
			}
			list2.Add(stringBuilder.ToString());
			list.Add(list2);
			return list;
		}

		public static IEnumerable<string> SplitTokens(string raw)
		{
			if (string.IsNullOrWhiteSpace(raw))
			{
				yield break;
			}
			raw = raw.Trim().Trim('"');
			string[] array = raw.Split(MultiSep, StringSplitOptions.RemoveEmptyEntries);
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i].Replace("\r", "").Replace("\n", "").Replace("\u3000", " ")
					.Replace("\u00a0", " ")
					.Trim();
				if (!string.IsNullOrEmpty(text))
				{
					yield return text;
				}
			}
		}

		private static string[,] SplitCsvGrid(string csvText)
		{
			string[] array = SmartSplit(csvText);
			int num = 0;
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = SplitCsvLine(array[i]);
				num = Mathf.Max(num, array2.Length);
			}
			string[,] array3 = new string[num + 1, array.Length + 1];
			for (int j = 0; j < array.Length; j++)
			{
				string[] array4 = SplitCsvLine(array[j]);
				for (int k = 0; k < array4.Length; k++)
				{
					array3[k, j] = array4[k];
					array3[k, j] = array3[k, j].Replace("\"\"", "\"");
				}
			}
			return array3;
		}

		private static string[] SplitCsvLine(string line)
		{
			return (from Match m in Regex.Matches(line, "(((?<x>(?=[,]+))|\"(?<x>([^\"]|\"\")+)\"|(?<x>[^,]+)),?)", RegexOptions.ExplicitCapture)
				select m.Groups[1].Value).ToArray();
		}

		private static string[] SmartSplit(string csvString)
		{
			bool flag = false;
			string text = "";
			List<string> list = new List<string>();
			for (int i = 0; i < csvString.Length; i++)
			{
				char c = csvString[i];
				if (flag)
				{
					if (c == '"')
					{
						if (i < csvString.Length - 1 && csvString[i + 1] == '"')
						{
							i++;
							text += "\"";
						}
						else
						{
							flag = false;
						}
					}
					else
					{
						text += c;
					}
					continue;
				}
				switch (c)
				{
				case '"':
					flag = true;
					break;
				case '\r':
					list.Add(text.Substring(1, text.Length - 1));
					text = "";
					break;
				default:
					text += c;
					break;
				}
			}
			list.Add(text);
			return list.ToArray();
		}

		public static void OpenUrl(string sheetId, string gridId)
		{
			Application.OpenURL("https://docs.google.com/spreadsheets/d/" + sheetId + "/edit#gid=" + gridId);
		}

		private static List<Material> GetAllMaterialAssetsAtPath(string path)
		{
			return null;
		}

		private static List<GameObject> GetAllGameObjectsAssetsAtPath(string path)
		{
			return null;
		}

		private static List<AudioClip> GetAllAudioClipsAtPath(string path)
		{
			return null;
		}

		private static List<Sprite> GetAllSpriteAssetsAtPath(string path)
		{
			return null;
		}

		private static List<Texture> GetAllTextureAssetsAtPath(string path)
		{
			return null;
		}

		public static void SetDirty(UnityEngine.Object obj)
		{
		}
	}
}
