/****************************************************************************
 *
 * Copyright (c) 2025 CRI Middleware Co., Ltd.
 *
 ****************************************************************************/
using System;
using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;
using System.Collections.Generic;
using System.Threading;
using CriWare.InteropHelpers;

namespace CriWare
{
	/// <summary>ASRラックID. </summary>
	/// <remarks>
	/// <para>
	/// 説明:
	/// ASRラック管理用のID型です。
	/// <see cref="CriAtomExAsrRack.CriAtomExAsrRack"/> 関数でASRラックを作成すると取得できます。
	/// </para>
	/// </remarks>
	/// <seealso cref="CriAtomExAsrRack.CriAtomExAsrRack"/>
	/// <seealso cref="CriAtomExAsrRack.AttachDspBusSetting"/>
	public partial class CriAtomExAsrRack : IDisposable
	{
		/// <summary>デバイスIDの設定 </summary>
		/// <param name="rackId">ASRラックID </param>
		/// <param name="busName">設定対象のバス名 </param>
		/// <param name="deviceId">デバイスID </param>
		/// <param name="deviceType">ハプティクスデバイスタイプ </param>
		/// <remarks>
		/// <para>
		/// 説明:
		/// ASRラックのハプティクスデバイスIDとそのタイプを指定します。
		///  ハプティクスデバイスのIDは IMMDevice::GetId 等で取得する必要があります。
		///  nullを指定するとデバイスの指定が無効になります。
		/// </para>
		/// <nativeinfo declaration="void criAtomExAsrRack_SetHapticDeviceId_WASAPI(CriSint32 rack_id, const CriChar8 *bus_name, LPCWSTR device_id, CriAtomHapticDeviceType_WASAPI device_type)"/>
		/// </remarks>
		public static void SetHapticDeviceIdWASAPI(Int32 rackId, ArgString busName, IntPtr deviceId, CriAtom.HapticDeviceType_WASAPI deviceType)
		{
			NativeMethods.criAtomExAsrRack_SetHapticDeviceId_WASAPI(rackId, busName.GetPointer(stackalloc byte[busName.BufferSize]), deviceId, deviceType);
		}

		/// <summary>デバイスIDの設定 </summary>
		/// <param name="busName">設定対象のバス名 </param>
		/// <param name="deviceId">デバイスID </param>
		/// <remarks>
		/// <para>
		/// 説明:
		/// ASRラックから音声を出力する先のデバイスIDを設定します。 サウンドデバイスのIDは IMMDevice::GetId 等で取得する必要があります。
		///  nullを指定するとデフォルトデバイスから出力されます。
		/// </para>
		/// <nativeinfo declaration="void criAtomExAsrRack_SetDeviceId_WASAPI(CriAtomExAsrRackId rack_id, const CriChar8 *bus_name, LPWSTR device_id)"/>
		/// </remarks>
		public void SetDeviceIdWASAPI(ArgString busName, IntPtr deviceId)
		{
			NativeMethods.criAtomExAsrRack_SetDeviceId_WASAPI(NativeHandle, busName.GetPointer(stackalloc byte[busName.BufferSize]), deviceId);
		}

	}
}