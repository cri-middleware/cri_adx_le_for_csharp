/****************************************************************************
 *
 * Copyright (c) 2024 CRI Middleware Co., Ltd.
 *
 ****************************************************************************/
using System;
using System.Collections.Generic;

namespace CriWare.InteropHelpers
{
	/// <summary>コールバックオブジェクト基底クラス</summary>
	/// <remarks>
	/// CRIWAREが呼び出すコールバックを扱うオブジェクトの基底クラスです。
	/// 本クラスの<see cref="Event"/>に対してイベントリスナーを追加できます。
	/// </remarks>
	public abstract class NativeCallbackBase<TArgs> : CriWare.Interfaces.ICallback<TArgs>
		where TArgs : unmanaged
	{
#pragma warning disable 1591
		[System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
		static protected Dictionary<nint, NativeCallbackBase<TArgs>> instances = new Dictionary<nint, NativeCallbackBase<TArgs>>();
		[System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
		protected static void InvokeCallbackInternal(IntPtr obj, TArgs args) =>
			instances[obj]._event?.Invoke(args);
#pragma warning restore 1591

		event Action<TArgs> _event;
		/// <inheritdoc/>
		public event Action<TArgs> Event
		{
			add
			{
				setCallback();
				_event += value;
			}
			remove => _event -= value;
		}

		Action setCallback;
		Action clearCallback;
		/// <exclude/>
		protected NativeCallbackBase(Action<IntPtr, IntPtr> setFunction, IntPtr nativeCallback)
		{
			nint key = Guid.NewGuid().GetHashCode();
			instances.Add(key, this);
			setCallback = () => setFunction(nativeCallback, key);
			clearCallback = () => setFunction(default, default);
		}
		/// <exclude/>
		protected NativeCallbackBase(Action<IntPtr> setFunction, IntPtr nativeCallback)
		{
			instances.Add(default, this);
			setCallback = () => setFunction(nativeCallback);
			clearCallback = () => setFunction(default);
		}
		/// <exclude/>
		~NativeCallbackBase() => clearCallback?.Invoke();
	}

	/// <inheritdoc cref="NativeCallbackBase{TArgs}"/>
	public abstract class NativeCallbackBase<TArgs, TReturn> : CriWare.Interfaces.ICallback<TArgs, TReturn>
		where TArgs : unmanaged
		where TReturn : unmanaged
	{
#pragma warning disable 1591
		[System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
		static protected Dictionary<nint, NativeCallbackBase<TArgs, TReturn>> instances = new Dictionary<nint, NativeCallbackBase<TArgs, TReturn>>();
		[System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
		protected static TReturn InvokeCallbackInternal(IntPtr obj, TArgs args) =>
			instances[obj]._event?.Invoke(args) ?? default;
#pragma warning restore 1591

		event Func<TArgs, TReturn> _event;
		/// <inheritdoc/>
		public event Func<TArgs, TReturn> Event
		{
			add
			{
				setCallback();
				_event += value;
			}
			remove => _event -= value;
		}

		Action clearCallback;
		Action setCallback;
		/// <exclude/>
		protected NativeCallbackBase(Action<IntPtr, IntPtr> setFunction, IntPtr nativeCallback)
		{
			nint key = Guid.NewGuid().GetHashCode();
			instances.Add(key, this);
			setCallback = () => setFunction(nativeCallback, key);
			clearCallback = () => setFunction(default, default);
		}
		/// <exclude/>
		protected NativeCallbackBase(Action<IntPtr> setFunction, IntPtr nativeCallback)
		{
			instances.Add(default, this);
			setCallback = () => setFunction(nativeCallback);
			clearCallback = () => setFunction(default);
		}
		/// <exclude/>
		~NativeCallbackBase() => clearCallback?.Invoke();
	}
}
