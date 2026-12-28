namespace PeepingHG2.Camera
{
	public class CameraLoader
	{
		private readonly CameraControlRepository _camControlRepository;

		private readonly ICameraControlProvider _camControlProvider;

		private readonly CinemachineCameraControlRepository _cinemachineCamControlRepository;

		private readonly ICinemachineCameraControlProvider _cinemachineCamControlProvider;

		public CameraLoader(CameraControlRepository camControlRepository, ICameraControlProvider camControlProvider, CinemachineCameraControlRepository cinemachineCamControlRepository, ICinemachineCameraControlProvider cinemachineCamControlProvider)
		{
			_camControlRepository = camControlRepository;
			_camControlProvider = camControlProvider;
			_cinemachineCamControlRepository = cinemachineCamControlRepository;
			_cinemachineCamControlProvider = cinemachineCamControlProvider;
			Load();
		}

		public void Load()
		{
			_camControlRepository.AddRange(_camControlProvider.SceneType, _camControlProvider.GetAll());
			_cinemachineCamControlRepository.AddRange(_cinemachineCamControlProvider.SceneType, _cinemachineCamControlProvider.GetAll());
		}
	}
}
