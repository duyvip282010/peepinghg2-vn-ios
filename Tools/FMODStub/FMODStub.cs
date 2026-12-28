// FMOD silent stub for iOS (Stage C+D).
// Real FMOD for Unity 2.03 iOS native libs are account-gated (fmod.com /
// Asset Store) and were not available. This stub keeps the same assembly
// name (FMODUnity) and public API surface the game uses, so the IPA runs
// silent instead of crashing on DllNotFound. To restore sound: replace
// Assets/Plugins/FMODUnity.dll with the real 2.03.x DLL and add the iOS
// native libs (libfmod_iphoneos.a, libfmodstudio_iphoneos.a) as plugins.
// Banks stay in StreamingAssets (Voice_ja kept, Voice_zh-TW dropped).
using System;
using UnityEngine;

namespace FMOD
{
    public enum RESULT { OK = 0, ERR_INVALID_HANDLE = 30, ERR_EVENT_NOTFOUND = 74 }
    [Flags]
    public enum MODE
    {
        DEFAULT = 0, LOOP_OFF = 1, LOOP_NORMAL = 2, CREATESTREAM = 0x80,
        NONBLOCKING = 0x10000, ACCURATETIME = 0x40000
    }
    public struct CREATESOUNDEXINFO
    {
        public int cbsize; public uint length; public uint fileoffset;
        public int numchannels; public int defaultfrequency;
    }
    public struct Sound
    {
        public IntPtr handle;
        public bool hasHandle() => handle != IntPtr.Zero;
        public RESULT release() => RESULT.OK;
        public RESULT getLength(out uint length, TIMEUNIT lengthtype) { length = 0; return RESULT.OK; }
        public RESULT getNumSubSounds(out int numsubsounds) { numsubsounds = 0; return RESULT.OK; }
        public RESULT getSubSound(int index, out Sound subsound) { subsound = default; return RESULT.OK; }
    }
    public enum TIMEUNIT { MS = 1, PCM = 2 }
    public struct Channel
    {
        public IntPtr handle;
        public bool hasHandle() => handle != IntPtr.Zero;
    }
    public struct System
    {
        public IntPtr handle;
        public bool hasHandle() => handle != IntPtr.Zero;
        public RESULT createSound(string name_or_data, MODE mode, ref CREATESOUNDEXINFO exinfo, out Sound sound)
        { sound = default; return RESULT.ERR_EVENT_NOTFOUND; }
        public RESULT getDSPBufferSize(out uint bufferlength, out int numbuffers)
        { bufferlength = 1024; numbuffers = 4; return RESULT.OK; }
        public RESULT getSoftwareFormat(out int samplerate, out SPEAKERMODE speakermode, out int numrawspeakers)
        { samplerate = 48000; speakermode = SPEAKERMODE.STEREO; numrawspeakers = 2; return RESULT.OK; }
        public RESULT getDriverInfo(int id, global::System.Text.StringBuilder name, int namelen,
            out Guid guid, out int systemrate, out SPEAKERMODE speakermode, out int speakermodechannels)
        { guid = Guid.Empty; systemrate = 48000; speakermode = SPEAKERMODE.STEREO; speakermodechannels = 2; return RESULT.OK; }
    }
    public enum SPEAKERMODE { DEFAULT, RAW, MONO, STEREO, QUAD, SURROUND, FIVEPOINTONE, SEVENPOINTONE }
    public struct ChannelGroup
    {
        public IntPtr handle;
        public bool hasHandle() => handle != IntPtr.Zero;
        public RESULT getDSP(int index, out DSP dsp) { dsp = default; return RESULT.OK; }
        public RESULT getNumDSPs(out int numdsps) { numdsps = 0; return RESULT.OK; }
        public RESULT isPlaying(out bool isplaying) { isplaying = false; return RESULT.OK; }
    }
    public struct DSP
    {
        public IntPtr handle;
        public bool hasHandle() => handle != IntPtr.Zero;
        public RESULT setBypass(bool bypass) => RESULT.OK;
        public RESULT getBypass(out bool bypass) { bypass = false; return RESULT.OK; }
    }
    public struct VECTOR { public float x, y, z; }
    public struct ATTRIBUTES_3D { public VECTOR position, velocity, forward, up; }

    namespace Studio
    {
        public enum STOP_MODE { ALLOWFADEOUT, IMMEDIATE }
        public enum PLAYBACK_STATE { PLAYING, SUSTAINING, STOPPED, STARTING, STOPPING }
        [Flags]
        public enum EVENT_CALLBACK_TYPE
        {
            CREATED = 1, DESTROYED = 2, STARTING = 4, STARTED = 8, RESTARTED = 16,
            STOPPED = 32, START_FAILED = 64, CREATE_PROGRAMMER_SOUND = 128,
            DESTROY_PROGRAMMER_SOUND = 256, PLUGIN_CREATED = 512, PLUGIN_DESTROYED = 1024,
            TIMELINE_MARKER = 2048, TIMELINE_BEAT = 4096, SOUND_PLAYED = 8192,
            SOUND_STOPPED = 16384, REAL_TO_VIRTUAL = 32768, VIRTUAL_TO_REAL = 65536,
            START_EVENT_COMMAND = 131072, NESTED_TIMELINE_BEAT = 262144, ALL = -1
        }
        public delegate RESULT EVENT_CALLBACK(EVENT_CALLBACK_TYPE type, IntPtr instance, IntPtr parameter);
        public struct PROGRAMMER_SOUND_PROPERTIES
        {
            public IntPtr name; public IntPtr sound; public int subsoundIndex;
        }
        public struct SOUND_INFO
        {
            public string name_or_data; public MODE mode;
            public CREATESOUNDEXINFO exinfo; public int subsoundindex;
        }
        public struct EventInstance
        {
            public IntPtr handle;
            public EventInstance(IntPtr h) { handle = h; }
            public bool isValid() => handle != IntPtr.Zero;
            public RESULT start() => RESULT.OK;
            public RESULT stop(STOP_MODE mode) => RESULT.OK;
            public RESULT release() => RESULT.OK;
            public RESULT setVolume(float v) => RESULT.OK;
            public RESULT getVolume(out float v) { v = 1f; return RESULT.OK; }
            public RESULT setPaused(bool paused) => RESULT.OK;
            public RESULT getPaused(out bool p) { p = false; return RESULT.OK; }
            public RESULT getPlaybackState(out PLAYBACK_STATE s) { s = PLAYBACK_STATE.STOPPED; return RESULT.OK; }
            public RESULT setTimelinePosition(int pos) => RESULT.OK;
            public RESULT getTimelinePosition(out int pos) { pos = 0; return RESULT.OK; }
            public RESULT set3DAttributes(ATTRIBUTES_3D a) => RESULT.OK;
            public RESULT setParameterByName(string name, float value, bool ignoreseekspeed = false) => RESULT.OK;
            public RESULT getParameterByName(string name, out float value, out float finalvalue)
            { value = 0; finalvalue = 0; return RESULT.OK; }
            public RESULT setUserData(IntPtr d) => RESULT.OK;
            public RESULT getUserData(out IntPtr d) { d = IntPtr.Zero; return RESULT.OK; }
            public RESULT setCallback(EVENT_CALLBACK cb, EVENT_CALLBACK_TYPE mask = EVENT_CALLBACK_TYPE.ALL) => RESULT.OK;
            public RESULT setPitch(float p) => RESULT.OK;
            public RESULT getPitch(out float p) { p = 1f; return RESULT.OK; }
            public RESULT setProperty(EVENT_PROPERTY prop, float v) => RESULT.OK;
            public void clearHandle() { handle = IntPtr.Zero; }
            public RESULT getDescription(out EventDescription desc) { desc = default; return RESULT.OK; }
            public RESULT getChannelGroup(out ChannelGroup group) { group = default; return RESULT.OK; }
        }
        public enum EVENT_PROPERTY
        {
            CHANNELPRIORITY, SCHEDULE_DELAY, SCHEDULE_LOOKAHEAD,
            MINIMUM_DISTANCE, MAXIMUM_DISTANCE, COOLDOWN
        }
        public struct EventDescription
        {
            public IntPtr handle;
            public bool isValid() => handle != IntPtr.Zero;
            public RESULT createInstance(out EventInstance instance)
            { instance = default; return RESULT.ERR_EVENT_NOTFOUND; }
            public RESULT getLength(out int length) { length = 0; return RESULT.OK; }
        }
        public struct Bus
        {
            public IntPtr handle;
            public bool isValid() => handle != IntPtr.Zero;
            public RESULT setVolume(float v) => RESULT.OK;
            public RESULT getVolume(out float v) { v = 1f; return RESULT.OK; }
            public RESULT setMute(bool m) => RESULT.OK;
            public RESULT stopAllEvents(STOP_MODE mode) => RESULT.OK;
            public RESULT getChannelGroup(out ChannelGroup group) { group = default; return RESULT.OK; }
        }
        public struct VCA
        {
            public IntPtr handle;
            public bool isValid() => handle != IntPtr.Zero;
            public RESULT setVolume(float v) => RESULT.OK;
            public RESULT getVolume(out float v) { v = 1f; return RESULT.OK; }
        }
        public struct Bank
        {
            public IntPtr handle;
            public bool isValid() => handle != IntPtr.Zero;
            public RESULT unload() => RESULT.OK;
            public RESULT loadSampleData() => RESULT.OK;
            public RESULT getLoadingState(out LOADING_STATE s) { s = LOADING_STATE.LOADED; return RESULT.OK; }
        }
        public enum LOADING_STATE { UNLOADING, UNLOADED, LOADING, LOADED, ERROR }
        [Flags]
        public enum LOAD_BANK_FLAGS { NORMAL = 0, NONBLOCKING = 1, DECOMPRESS_SAMPLES = 2, UNENCRYPTED = 4 }
        public struct System
        {
            public IntPtr handle;
            public bool isValid() => handle != IntPtr.Zero;
            public RESULT getSoundInfo(string key, out SOUND_INFO info)
            { info = default; return RESULT.ERR_EVENT_NOTFOUND; }
            public RESULT getBus(string path, out Bus bus) { bus = default; return RESULT.OK; }
            public RESULT getVCA(string path, out VCA vca) { vca = default; return RESULT.OK; }
            public RESULT getEvent(string path, out EventDescription desc)
            { desc = default; return RESULT.ERR_EVENT_NOTFOUND; }
            public RESULT loadBankFile(string name, LOAD_BANK_FLAGS flags, out Bank bank)
            { bank = default; return RESULT.OK; }
            public RESULT getBank(string path, out Bank bank) { bank = default; return RESULT.OK; }
            public RESULT update() => RESULT.OK;
            public RESULT flushCommands() => RESULT.OK;
            public RESULT getCoreSystem(out FMOD.System core) { core = default; return RESULT.OK; }
            public RESULT getEventByID(GUID id, out EventDescription desc) { desc = default; return RESULT.ERR_EVENT_NOTFOUND; }
        }
    }
}

namespace FMODUnity
{
    [Serializable]
    public struct EventReference
    {
        public string Path;
        public FMOD.GUID Guid;
        public bool IsNull => string.IsNullOrEmpty(Path) && Guid.IsNull;
        public override string ToString() => Path ?? string.Empty;
    }

    public class BankLoadException : Exception
    {
        public BankLoadException(string bankName) : base("FMOD bank load failed (stub): " + bankName) { }
    }
    public static class UnityExtensions
    {
        public static FMOD.ATTRIBUTES_3D To3DAttributes(this Vector3 position, Vector3 velocity = default)
            => RuntimeManager.To3DAttributes(position, velocity);
    }
    public class EventNotFoundException : Exception
    {
        public EventNotFoundException(string path) : base("FMOD event not found (stub): " + path) { }
    }

    public static class RuntimeManager
    {
        public static bool IsInitialized => true;
        public static FMOD.Studio.System StudioSystem => default;
        public static FMOD.System CoreSystem => default;
        public static void PlayOneShot(EventReference eventReference, Vector3 position = default) { }
        public static void PlayOneShot(string path, Vector3 position = default) { }
        public static FMOD.Studio.EventInstance CreateInstance(EventReference eventReference) => default;
        public static FMOD.Studio.EventInstance CreateInstance(string path) => default;
        public static EventReference PathToEventReference(string path) => new EventReference { Path = path };
        public static string EventReferenceToPath(EventReference eventReference) => eventReference.Path;
        public static void LoadBank(string bankName, bool loadSamples = false) { }
        public static void UnloadBank(string bankName) { }
        public static bool HasBankLoaded(string bankName) => true;
        public static bool AnyBankLoading() => false;
        public static void AttachInstanceToGameObject(FMOD.Studio.EventInstance instance, Transform transform, Rigidbody rigidBody = null) { }
        public static void DetachInstanceFromGameObject(FMOD.Studio.EventInstance instance) { }
        public static FMOD.ATTRIBUTES_3D To3DAttributes(Vector3 position, Vector3 velocity = default) => default;
        public static FMOD.ATTRIBUTES_3D To3DAttributes(GameObject go, Rigidbody rigidBody = null) => default;
    }

    // Serialized settings assets (Resources/FMODStudioSettings*.asset) keep
    // linking to these class names; fields are ignored by the stub.
    public class Settings : ScriptableObject { }
    public class Platform : ScriptableObject { }
    public class PlatformDefault : Platform { }
    public class PlatformPlayInEditor : Platform { }
    public class PlatformWindows : Platform { }
    public class PlatformMac : Platform { }
    public class PlatformLinux : Platform { }
    public class PlatformAndroid : Platform { }
    public class PlatformIOS : Platform { }
    public class PlatformAppleTV : Platform { }
    public class PlatformVisionOS : Platform { }
    public class PlatformWebGL : Platform { }
    public class PlatformMobileHigh : Platform { }
    public class PlatformMobileLow : Platform { }
    public class StudioEventEmitter : MonoBehaviour
    {
        public EventReference EventReference;
        public void Play() { }
        public void Stop() { }
    }
}

namespace FMOD
{
    [Serializable]
    public struct GUID : IEquatable<GUID>
    {
        public int Data1; public int Data2; public int Data3; public int Data4;
        public bool IsNull => Data1 == 0 && Data2 == 0 && Data3 == 0 && Data4 == 0;
        public bool Equals(GUID other) => Data1 == other.Data1 && Data2 == other.Data2
            && Data3 == other.Data3 && Data4 == other.Data4;
        public override bool Equals(object obj) => obj is GUID g && Equals(g);
        public override int GetHashCode() => Data1 ^ Data2 ^ Data3 ^ Data4;
        public static bool operator ==(GUID a, GUID b) => a.Equals(b);
        public static bool operator !=(GUID a, GUID b) => !a.Equals(b);
        public static GUID Parse(string s) => default;
    }
}
