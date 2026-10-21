/****************************************************************************
 *
 * Copyright (c) 2024 CRI Middleware Co., Ltd.
 *
 ****************************************************************************/
using System.Collections.Generic;
using System;
using System.Linq;
using System.Runtime.InteropServices;

#if NET7_0_OR_GREATER
[assembly: System.Runtime.CompilerServices.DisableRuntimeMarshalling]
#endif

#pragma warning disable 0465
namespace CriWare
{
	/// <summary>ADXをC#から利用するための補助機能を持つクラス</summary>
	public static partial class CriAtomCSharp
	{
		/// <exclude/>
		[System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
		public const string libraryName =
#if CRI_BUILD_LE && UNITY_ANDROID
			"cri_atom";
#elif (ENABLE_IL2CPP && !UNITY_STANDALONE) || ios
			"__Internal";
#else
			"cri_atom";
#endif

		/// <exclude/>
		[System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
		public const CallingConvention callingConversion = CallingConvention.Cdecl;

		/// <summary>プラットフォーム共通初期化コンフィグ</summary>
		[System.Serializable]
		public struct Config
		{
			/// <summary>AtomExコンフィグ</summary>
			public CriAtomEx.Config atomEx;
			/// <summary>ASRコンフィグ</summary>
			public CriAtomExAsr.Config asr;
			/// <summary>HCA-MXコンフィグ</summary>
			public CriAtomExHcaMx.Config hcaMx;
		}

		/// <summary>初期化コンフィグのデフォルト値取得</summary>
		public static void GetDefaultConfig(out Config config)
		{
			CriAtomEx.SetDefaultConfig(out config.atomEx);
			config.atomEx.threadModel = CriAtomEx.ThreadModel.MultiWithSonicsync;
			CriAtomExAsr.SetDefaultConfig(out config.asr);
			CriAtomExHcaMx.SetDefaultConfig(out config.hcaMx);
		}

		/// <summary>C#での利用向けのアロケータ登録</summary>
		/// <remarks>
		/// 本プラグインは専用のアロケータ関数を登録する利用方法を想定しています。
		/// 各プラットフォームごとの初期化関数などを利用する場合は本メソッドを利用してアロケータ登録を行ってください。
		/// <see cref="CriAtomCSharp.Initialize(Config)"/>を利用する場合は初期化処理内でアロケータ登録が行われるため、本メソッドの呼び出しは不要です。
		/// </remarks>
		public unsafe static void SetupDefaultAllocator()
		{
			CriAtomEx.SetDefaultConfig(out var config);
			if (config.versionExString.ToStringCached().Substring(0, 5) != CriAtom.CRIATOMVERNUM.Substring(0, 5))
				throw new InvalidOperationException("[CRI ADX] The library version does not match the expected value.");

			CriAtom.SetUserMallocFunction(default, IntPtr.Zero);
			CriAtom.SetUserFreeFunction(default, IntPtr.Zero);
			CriAtom.SetUserMallocFunction(NativeAllocator.GetAllocateFunc(), NativeMethods.criAtomNativeAllocator_GetContext());
			CriAtom.SetUserFreeFunction(NativeAllocator.GetFreeFunc(), NativeMethods.criAtomNativeAllocator_GetContext());

#if !CRI_BUILD_LE
			CriAtomAux.SetUserAllocator(default, default, default);
			CriAtomAux.SetUserAllocator(NativeAllocator.GetAllocateFunc(), NativeAllocator.GetFreeFunc(), NativeMethods.criAtomNativeAllocator_GetContext());
#endif
		}

		/// <summary>
		/// プラットフォーム共通初期化メソッド
		/// </summary>
		/// <param name="config">初期化コンフィグ</param>
		/// <remarks>
		/// ADXライブラリの初期化を行います。
		/// ADXの初期化処理はプラットフォーム毎に別々のメソッドが提供されていますが、共通のメソッドで処理を行いたい場合は本メソッドを利用できます。
		/// 本メソッドを利用してADXを初期化した場合、ライブラリ終了には<see cref="CriAtomCSharp.Finalize"/>を利用してください。
		/// </remarks>
		public static void Initialize(Config config)
		{
			SetupDefaultAllocator();

			CriAtomEx.SetDefaultConfig(out var defaultConfig);
			config.atomEx.versionString = defaultConfig.versionString;
			config.atomEx.version = defaultConfig.version;
			config.atomEx.versionExString = defaultConfig.versionExString;
			config.atomEx.versionEx = defaultConfig.versionEx;

			InitializePlatform(config);
		}

		/// <summary>
		/// プラットフォーム共通終了メソッド
		/// </summary>
		/// <remarks>
		/// ADXライブラリの終了を行います。
		/// <see cref="CriAtomCSharp.Initialize(Config)"/>を利用して初期化した場合、本メソッドでライブラリを終了してください。 
		/// </remarks>
		public static void Finalize() =>
			FinalizePlatform();

		/// <summary>ライブラリの使用メモリサイズ取得</summary>
		public static unsafe ulong GetAllocatedMemorySize() =>
			*(ulong*)NativeMethods.criAtomNativeAllocator_GetContext();

		static partial void InitializePlatform(in Config config);
		static partial void FinalizePlatform();

		internal static class NativeMethods
		{
#if !CRI_ENABLE_HEADLESS_MODE
			[DllImport(CriAtomCSharp.libraryName, CallingConvention = CriAtomCSharp.callingConversion)]
			internal static extern IntPtr criAtomNativeAllocator_GetContext();
#else
			internal static IntPtr criAtomNativeAllocator_GetContext() => default;
#endif
		}
	}

	/// <exclude/>
	[System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
	[Serializable]
	public class CriAtomCSharpLibrary : Interfaces.LibraryBase
	{
		public CriAtomEx.Config atomEx;
		public CriAtomExAsr.Config asr;
		public CriAtomExHcaMx.Config hcaMx;
		public override Type[] DependentLibraries { get; } = new Type[] { 
#if !CRI_BUILD_LE
				typeof(CriFsCSharpLibrary)
#endif
			};
		public override bool IsInitialized => CriAtomEx.IsInitialized();
		public override IntPtr MemorySizeAddress => CriAtomCSharp.NativeMethods.criAtomNativeAllocator_GetContext();
		public override void FinalizeLibrary()
		{
			if(GetEnableIngamePreview())
				CriAtomExMonitor.Finalize();
			CriAtomCSharp.Finalize();
		}
		public override void InitializeLibrary()
		{
			var config = new CriAtomCSharp.Config()
			{
				atomEx = atomEx,
				asr = asr,
				hcaMx = hcaMx,
			};
			CriAtomCSharp.Initialize(config);
		}
		public CriAtomCSharpLibrary()
		{
#if !CRI_BUILD_LE
			CriErr.GetErrorCount(default);
			CriFs.SetDefaultConfig(out var _);
#endif
			CriAtomCSharp.GetDefaultConfig(out var config);
			atomEx = config.atomEx;
			asr = config.asr;
			hcaMx = config.hcaMx;
		}

		public static bool GetEnableIngamePreview() => NativeMethods.criAtomMonitor_GetEnableIngamePreview() != 0;

		static class NativeMethods
		{
#if !CRI_ENABLE_HEADLESS_MODE
			[System.Runtime.InteropServices.DllImport(CriAtomCSharp.libraryName, CallingConvention = CriAtomCSharp.callingConversion)]
			internal static extern int criAtomMonitor_GetEnableIngamePreview();
#else
			internal static int criAtomMonitor_GetEnableIngamePreview() => false;
#endif
		}
	}
}