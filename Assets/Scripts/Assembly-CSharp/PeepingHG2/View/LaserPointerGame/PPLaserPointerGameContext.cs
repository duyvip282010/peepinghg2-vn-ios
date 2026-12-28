using System.Collections.Generic;
using Common.Utilities;
using PeepingHG2.Manager;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

namespace PeepingHG2.View.LaserPointerGame
{
	public class PPLaserPointerGameContext : MonoBehaviour
	{
		[Header("3D Scene References")]
		public UnityEngine.Camera Laser3DCamera;

		public GameObject LaserBeam3D;

		public Transform LaserSource;

		public Animator LaserCatAnimator;

		public PlayableDirector LaserPlayableDirector;

		public LayerMask LaserBlockingLayer;

		public PPLaserCatLookAt LookAtComponent;

		public Transform LookAtTarget;

		public Vector3 LaserRotationOffset;

		public Vector3 LookAtOffset;

		public Vector3 DefaultLookAtPos;

		public float MinLookAtDistance = 0.5f;

		[Header("Game Assets")]
		public PlayableAsset LaserSuccessTimeline;

		public List<PPLaserButton> LaserButtons;

		[Header("Scene Control")]
		[Tooltip("開關時連同同場景的其他根物件（燈光、Volume、反射探針…）一起開關。只在本物件所在場景不是 Active Scene 時生效，避免誤放在 1F_Hall 時把整個場景關掉。")]
		public bool ControlWholeScene = true;

		[Tooltip("開啟時套用、關閉時還原的 3D 場景 RenderSettings（霧、環境光、天空盒）。留空則不動 RenderSettings。")]
		public PPLaserSceneRenderSettings SceneRenderSettings;

		public static PPLaserPointerGameContext Current { get; private set; }

		public bool IsReady { get; private set; }

		private void Awake()
		{
			Current = this;
			RegisterToSceneFinder();
		}

		private void Start()
		{
			if (IsAdditiveSubScene())
			{
				SetActive(isActive: false);
			}
			IsReady = true;
		}

		private void OnDestroy()
		{
			if (Current == this)
			{
				Current = null;
			}
			PPSceneFinder instance = Singleton<PPSceneFinder>.Instance;
			if (instance != null && instance.LaserGameContext == this)
			{
				instance.LaserGameContext = null;
			}
		}

		private void RegisterToSceneFinder()
		{
			PPSceneFinder instance = Singleton<PPSceneFinder>.Instance;
			if (instance != null)
			{
				instance.LaserGameContext = this;
			}
		}

		public void SetActive(bool isActive)
		{
			if (isActive)
			{
				RegisterToSceneFinder();
				if (SceneRenderSettings != null)
				{
					SceneRenderSettings.Apply();
				}
			}
			if (ControlWholeScene && IsAdditiveSubScene())
			{
				GameObject[] rootGameObjects = base.gameObject.scene.GetRootGameObjects();
				foreach (GameObject gameObject in rootGameObjects)
				{
					if (!(gameObject == base.gameObject))
					{
						gameObject.SetActive(isActive);
					}
				}
			}
			base.gameObject.SetActive(isActive);
			if (!isActive && SceneRenderSettings != null)
			{
				SceneRenderSettings.Restore();
			}
		}

		private bool IsAdditiveSubScene()
		{
			Scene scene = gameObject.scene;
			if (scene.IsValid() && scene.isLoaded)
			{
				return scene != SceneManager.GetActiveScene();
			}
			return false;
		}
	}
}
