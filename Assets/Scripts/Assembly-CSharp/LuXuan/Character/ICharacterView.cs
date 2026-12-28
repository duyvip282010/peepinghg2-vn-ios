namespace LuXuan.Character
{
	public interface ICharacterView
	{
		void SetModel(ICharacter model);

		void ResetModel();

		ICharacter GetModel();
	}
}
