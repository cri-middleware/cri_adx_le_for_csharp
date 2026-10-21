using System;
using System.Runtime.InteropServices;
using CriWare;

// Register an appropriate log output method for the error callback event
CriBaseCSharp.ErrorCallback.Event += Console.WriteLine;

// If you want to initialize with common code regardless of the platform, use the initialization method dedicated to the C# plugin
CriAtomCSharp.GetDefaultConfig(out var config);
if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
	config.atomEx.enableAtomSoundDisabledMode = true;
CriAtomCSharp.Initialize(config);

// Reserve Dbas and standard voice pool
using var dbas = new CriAtomDbas();
// The macros for getting default configurations are named as Set that following the native API
CriAtomExVoicePool.SetDefaultConfigForStandardVoicePool(out var voicePoolConfig);
using var voicePool = CriAtomExVoicePool.AllocateStandardVoicePool(voicePoolConfig);

// The string arguments are defined as ArgString, but they can be cast from System.String or Span/ReadOnlySpan<byte>
CriAtomEx.RegisterAcfFile(null, "Data/DemoProj.acf");
using var acb = CriAtomExAcb.LoadAcbFile(null, "Data/DemoProj.acb", null, "Data/DemoProj.awb");

// Functions for creating instances are replaced by constructors
using var player = new CriAtomExPlayer();

// There are properties corresponding to each callback function, and you can register callbacks as events
player.PlaybackEventCallback.Event += PrintEvent;

player.SetCueId(acb, 0);
player.Start();

// Wait for 3 seconds to confirm the sound
System.Threading.Thread.Sleep(3000);

// Use the method paired with the one used for initialization to finalize
// At the point of Finalize, the native resources are released and NativeHandle.IsAvailable becomes false
CriAtomCSharp.Finalize();

player.PlaybackEventCallback.Event -= PrintEvent;
CriBaseCSharp.ErrorCallback.Event -= Console.WriteLine;

static void PrintEvent(CriAtomExPlayback.EventCbFunc.Arg arg) =>
	Console.WriteLine(arg.playbackEvent.ToString());
