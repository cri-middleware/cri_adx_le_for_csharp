using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using CriWare;
using System.IO;
using Microsoft.Win32;
using System.Windows.Media;
using System.Linq;
using System.Collections.Generic;
using System.Reactive.Disposables;

namespace WpfSampleApp
{
	// Types for binding
	struct AcfInfo
	{
		public string Name { get; init; }
		public string[] Categories { get; init; }
		public string[] AisacControls { get; init; }
		public string[] Selectors { get; init; }
	}
	struct CueInfo
	{
		public string Name { get; init; }
		public Int32 Id { get; init; }
		public CriAtomExAcb.CueType Type { get; init; }
		public Int64 Length { get; init; }
		public Byte Priority { get; init; }
		public CriAtomEx.PanType PanType { get; init; }
		public Single Volume { get; init; }
		public ushort[] Categories { get; init; }
	}

	internal class MainViewModel : INotifyPropertyChanged, IDisposable
	{
		CompositeDisposable disposables = new CompositeDisposable();
		CriAtomExPlayer player;
		CriAtomExAcb acb;

		// Properties for binding
		public event PropertyChangedEventHandler PropertyChanged;
		PointCollection _points = new PointCollection();
		public PointCollection Points
		{
			get => _points;
			set
			{
				_points = value;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Points)));
			}
		}
		public ICommand PickFileCommand { get; }
		AcfInfo _acf;
		public AcfInfo Acf
		{
			get => _acf;
			set
			{
				_acf = value;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Acf)));
			}
		}
		public ObservableCollection<CueInfo> Data { get; } = new ObservableCollection<CueInfo>() { };
		public CueInfo SelectedData { set {
				player.Stop();
				player.SetCueId(acb, value.Id);
				player.Start();
		} }

		// Application Startup Process
		public MainViewModel()
		{
			// Register error callback
			disposables.Add(CriBaseCSharp.ErrorCallback.RegisterListener(msg =>
			{
				System.Diagnostics.Debug.WriteLine(msg);
				System.Diagnostics.Debug.WriteLine(new System.Diagnostics.StackTrace().ToString());
			}, false));

			CriAtomCSharp.GetDefaultConfig(out var config);
			CriAtomCSharp.Initialize(config);

			disposables.Add(new CriAtomDbas());
			CriAtomExVoicePool.SetDefaultConfigForStandardVoicePool(out var poolConfig);
			poolConfig.playerConfig.streamingFlag = true;
			disposables.Add(CriAtomExVoicePool.AllocateStandardVoicePool(poolConfig));
			player = new CriAtomExPlayer();
			player.SetPanType(CriAtomEx.PanType.Pan3d);

			// Set file loading command
			PickFileCommand = new SimpleCommand(() =>
			{
				var dialog = new OpenFileDialog();
				if (!dialog.ShowDialog().Value) return;
				var paths = dialog.FileNames;

				foreach (var path in paths)
				{
					if (Path.GetExtension(path) == ".acb")
						LoadAcb(path);
					if (Path.GetExtension(path) == ".acf")
						LoadAcf(path);
				}
			});

			// Register Filter Callback
			disposables.Add(player.FilterCallback.WithCopiedPcm().RegisterListener(data =>
			{
				var offset = Points.LastOrDefault().X + 1;
				Points = new PointCollection(Points.Concat(data[0].Where((val, index) => index % 100 == 0).Select((val, index) => new System.Windows.Point(offset + index, val))).TakeLast(1000));
			}));
		}

		void LoadAcb(string path)
		{
			acb?.Dispose();
			var awbPath = Path.ChangeExtension(path, ".awb");
			acb = CriAtomExAcb.LoadAcbFile(null, path, null, File.Exists(awbPath) ? awbPath : null);
			Data.Clear();
			for(int i = 0; i < acb.GetNumCues(); i++)
			{
				acb.GetCueInfoByIndex(i, out var info);
				Data.Add(new()
				{
					Id = info.id,
					Name = info.name,
					Type = info.type,
					Length = info.length,
					Priority = info.priority,
					PanType = info.panType,
					Volume = info.volume,
					Categories = ((Span<ushort>)info.categories).ToArray(),
				});
			}
		}

		void LoadAcf(string path)
		{
			CriAtomEx.RegisterAcfFile(null, path);
			CriAtomExAcf.GetAcfInfo(out var info);
			Acf = new()
			{
				Name = $"{info.name} : {info.size} bytes",
				Categories = EnumerateInfo<CriAtomExCategory.Info>(CriAtomExAcf.GetCategoryInfo, info.numCategories).Select(info => $"{info.id} : {info.name}").ToArray(),
				AisacControls = EnumerateInfo<CriAtomEx.AisacControlInfo>(CriAtomExAcf.GetAisacControlInfo, info.numAisacControls).Select(info => $"{info.id} : {info.name}").ToArray(),
				Selectors = EnumerateInfo<CriAtomEx.SelectorInfo>(CriAtomExAcf.GetSelectorInfoByIndex, CriAtomExAcf.GetNumSelectors()).Select(info => $"{info.index} : {info.name}").ToArray(),
			};
		}

		delegate bool TryGetDelegate<T>(ushort index, out T info);
		IEnumerable<T> EnumerateInfo<T>(TryGetDelegate<T> getMethod, int count)
		{
			for (ushort i = 0; i < count; i++)
				if (getMethod(i, out var info))
					yield return info;
		}

		public void Dispose()
		{
			player?.Dispose();
			disposables.Dispose();
		}
	}

	class SimpleCommand : ICommand
	{
		Action action;
		public SimpleCommand(Action action) => this.action = action;
		public event EventHandler CanExecuteChanged;
		public bool CanExecute(object parameter) => true;
		public void Execute(object parameter) => action?.Invoke();
	}
}
