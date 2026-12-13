using MudSharp.Effects.Concrete;
using MudSharp.Form.Material;

#nullable enable

namespace MudSharp.GameItems;

public partial class GameItem
{
	private SurfaceLiquidState? _surfaceLiquidState;
	private bool _surfaceLiquidChanged;

	private SurfaceLiquidState NativeSurfaceLiquidState => _surfaceLiquidState ??= new SurfaceLiquidState(Gameworld, SurfaceLiquidChanged, () => EnvironmentalExposureService.SettleExisting(this));
	public ISurfaceLiquidState SurfaceLiquidState => NativeSurfaceLiquidState;

	internal void SettleStackSurface()
	{
		if (_surfaceLiquidState is { IsWet: true }) EnvironmentalExposureService.SettleExisting(this);
	}

	internal bool TransferStackSurfaceTo(GameItem? target, double fraction, bool preview = false)
	{
		if (_surfaceLiquidState is not { IsEmpty: false } || fraction <= 0.0) return false;
		_surfaceLiquidState.TransferStackShare(target?.NativeSurfaceLiquidState, fraction, preview);
		return true;
	}

	public void SurfaceLiquidChanged()
	{
		MarkSurfaceLiquidChanged();
		RefreshSurfaceLiquid();
	}

	private void MarkSurfaceLiquidChanged()
	{
		if (_noSave) return;
		_surfaceLiquidChanged = true;
		Changed = true;
	}

	private void RefreshSurfaceLiquid()
	{
		if (_noSave) return;
		EnsureSurfaceContaminationEffect();
		EnvironmentalExposureService.For(Gameworld).Track(this);
	}

	private void PublishStackSurfaceTransfer(GameItem target)
	{
		MarkSurfaceLiquidChanged();
		target.MarkSurfaceLiquidChanged();
		RefreshSurfaceLiquid();
		target.RefreshSurfaceLiquid();
	}

	private void LoadSurfaceLiquidState(string? xml)
	{
		_surfaceLiquidState = string.IsNullOrWhiteSpace(xml)
			? new SurfaceLiquidState(Gameworld, SurfaceLiquidChanged, () => EnvironmentalExposureService.SettleExisting(this))
			: new SurfaceLiquidState(Gameworld, XElement.Parse(xml), SurfaceLiquidChanged, () => EnvironmentalExposureService.SettleExisting(this));
		var effectsChanged = EffectsChanged;
		var changed = Changed;
		EnsureSurfaceContaminationEffect();
		EffectsChanged = effectsChanged;
		Changed = changed;
		_surfaceLiquidChanged = false;
	}

	internal string? ProjectMaterialStackRemainder(double fraction)
	{
		if (_surfaceLiquidState is not { IsEmpty: false }) return null;
		var remainder = new SurfaceLiquidState(Gameworld, _surfaceLiquidState.SaveToXml(), () => { });
		remainder.TransferStackShare(null, fraction, preview: false);
		return remainder.IsEmpty ? null : remainder.SaveToXml().ToString();
	}

	private string? SaveSurfaceLiquidState()
	{
		return SurfaceLiquidState.IsEmpty ? null : SurfaceLiquidState.SaveToXml().ToString();
	}

	public void ResolveSurfaceLiquidDrying()
	{
		EnvironmentalExposureService.SettleExisting(this);
		if (_surfaceLiquidState is null || _surfaceLiquidState.ContaminatingLiquid.IsEmpty)
		{
			return;
		}

		var duration = TimeSpan.FromSeconds(Math.Max(1.0,
			Gameworld.GetStaticDouble("LiquidContaminationEffectDuration") *
			Math.Max(_surfaceLiquidState.ContaminatingLiquid.RelativeEnthalpy, double.Epsilon)));
		var rate = this.TimeRateMultiplier(ItemTimeRateType.SurfaceLiquidDrying);
		if (rate <= 0.0)
		{
			_surfaceLiquidState.LastResolvedUtc = RuntimeClock.UtcNow;
			SurfaceLiquidChanged();
			return;
		}

		duration = TimeSpan.FromTicks(Math.Max(1L, (long)(duration.Ticks / rate)));
		if (_surfaceLiquidState.ResolveDrying(duration, 0.02 / Gameworld.UnitManager.BaseFluidToLitres, 0.1))
		{
			EnsureSurfaceContaminationEffect();
		}
	}

	private void EnsureSurfaceContaminationEffect()
	{
		if (SurfaceLiquidState.IsEmpty)
		{
			foreach (var effect in EffectsOfType<SurfaceContaminationEffect>().ToList())
			{
				RemoveEffect(effect, true);
			}
			return;
		}

		if (!EffectsOfType<SurfaceContaminationEffect>().Any())
		{
			AddEffect(new SurfaceContaminationEffect(this));
		}
	}
}
