#nullable enable

using MudSharp.GameItems;

namespace MudSharp.Form.Material;

internal static class SurfaceLiquidCapacity
{
	public static double FilmVolume(IFuturemud gameworld, SizeCategory size, string referenceAreaSetting)
	{
		var area = gameworld.GetStaticDouble(referenceAreaSetting);
		var thickness = gameworld.GetStaticDouble("SurfaceLiquidFilmThicknessMillimetres");
		var linearScale = gameworld.GetStaticDouble("SurfaceLiquidAdjacentSizeLinearScale");
		var litresPerUnit = gameworld.UnitManager.BaseFluidToLitres;
		if (area <= 0.0 || thickness <= 0.0 || litresPerUnit <= 0.0)
		{
			return 0.0;
		}

		// Area scales with length squared. One square metre under one millimetre of liquid holds one litre.
		var sizeSteps = (int)size - (int)SizeCategory.Normal;
		var areaScale = Math.Pow(Math.Max(1.0, linearScale), 2 * sizeSteps);
		var volume = area * areaScale * thickness / litresPerUnit;
		return double.IsFinite(volume) ? volume : 0.0;
	}
}
