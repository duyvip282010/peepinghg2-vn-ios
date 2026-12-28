using System.Collections.Generic;
using UnityEngine;

namespace PeepingHG2.Model
{
	public class SocialMediaPhotoDataModel
	{
		private Dictionary<string, Sprite> _photoDictionary;

		private Dictionary<string, string> _keywordDictionary;

		public static SocialMediaPhotoDataModel Create(SocialMediaPhotoDataMeta library)
		{
			return new SocialMediaPhotoDataModel(library);
		}

		private SocialMediaPhotoDataModel(SocialMediaPhotoDataMeta library)
		{
			_photoDictionary = new Dictionary<string, Sprite>();
			_keywordDictionary = new Dictionary<string, string>();
			if (!(library != null) || library.Entries == null)
			{
				return;
			}
			foreach (SocialMediaPhotoMeta entry in library.Entries)
			{
				if (!string.IsNullOrEmpty(entry.Id))
				{
					if (entry.Photo != null && !_photoDictionary.ContainsKey(entry.Id))
					{
						_photoDictionary.Add(entry.Id, entry.Photo);
					}
					if (!string.IsNullOrEmpty(entry.KeywordId) && !_keywordDictionary.ContainsKey(entry.Id))
					{
						_keywordDictionary.Add(entry.Id, entry.KeywordId);
					}
				}
			}
		}

		public Sprite GetPhoto(string id)
		{
			if (string.IsNullOrEmpty(id))
			{
				return null;
			}
			if (_photoDictionary.TryGetValue(id, out var value))
			{
				return value;
			}
			return null;
		}

		public string GetKeywordId(string id)
		{
			if (string.IsNullOrEmpty(id))
			{
				return null;
			}
			if (_keywordDictionary.TryGetValue(id, out var value))
			{
				return value;
			}
			return null;
		}
	}
}
