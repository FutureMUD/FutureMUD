#nullable enable

using MudSharp.GameItems;

namespace DatabaseSeeder.Seeders;

public partial class ItemSeeder
{
	private void SeedMedievalMedicalAndApothecaryItems()
	{
		// Antiquity writing and food can have allocated components since the shared food batch.
		_nextPreIndustrialFoodComponentId = NextComponentId();
		// 3.1 Raw stock and refills
		InstallCatalogueItem(Historical05Stock.MedievalMedicalCleanLinenDressingStock());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalWoolWoundPackingStock());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalCottonDressingStack());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalHoneyedPoulticeClothStock());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalVinegarCleaningClothBundle());

		InstallCatalogueItem(Historical05Stock.MedievalDrugWillowBarkBundle());

		InstallCatalogueItem(Historical05Stock.MedievalDrugYarrowStypticBundle());

		InstallCatalogueItem(Historical05Stock.MedievalDrugMandrakeRootPacket());

		InstallCatalogueItem(Historical05Stock.MedievalDrugHenbaneLeafPacket());

		InstallCatalogueItem(Historical05Stock.MedievalDrugEphedraTwigPacket());

		InstallCatalogueItem(Historical05Stock.MedievalDrugFoxgloveLeafPacket());

		InstallCatalogueItem(Historical05Stock.MedievalDrugAlumStypticPowderPacket());

		InstallCatalogueItem(Historical05Stock.MedievalDrugPoppyLatexResinCake());

		InstallCatalogueItem(Historical05Stock.MedievalDrugGarlicSalveHerbPacket());

		InstallCatalogueItem(Historical05Stock.MedievalDrugMintGingerDecoctionPacket());

		InstallCatalogueItem(Historical05Stock.MedievalDrugTheriacSpiceElectuaryStock());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalGutSutureHank());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalWillowSplintBlankBundle());


		// 3.2 Single-use wound consumables
		InstallCatalogueItem(Historical05Stock.MedievalMedicalRoughLinenBandage());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalCleanLinenBandage());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalNarrowLinenBandageRoll());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalWoolPressureCompress());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalCottonWoundCompress());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalSilkWoundDressing());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalHoneyedLinenDressing());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalVinegarWoundCloth());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalWineRinsedWoundCloth());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalYarrowStypticPad());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalAlumStypticPad());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalAloeBurnDressing());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalHerbalBurnDressing());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalGarlicSalveCloth());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalWoundPackingWad());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalFieldBandagePacket());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalMonasticDressingPacket());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalApothecaryFoldedDressing());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalHorseWoundBandage());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalPlasteredPoulticePad());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalLinenSuturePacket());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalSilkSutureCard());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalGutSutureSpool());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalBronzeSutureNeedle());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalBoneSutureNeedle());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalCauteryDressingPad());


		// 3.3 Treatment kits and cases
		InstallCatalogueItem(Historical05Stock.MedievalMedicalWoundCleaningKit());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalVinegarWashKit());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalHoneyVinegarAntisepticKit());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalPlainTendingRoll());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalTravelTendingRoll());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalSuturingKit());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalFineSuturingCase());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalFieldSurgeonRoll());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalBattlefieldMedkit());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalInfirmaryChest());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalMonasticInfirmaryChest());

		InstallCatalogueItem(Historical05Stock.MedievalDrugApothecaryRemedyCase());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalCaravanMedicineRoll());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalShipboardWoundChest());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalHorsePhysickKit());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalBurnCareBox());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalStypticBox());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalFractureCareBundle());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalCuppingKit());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalCauteryKit());


		// 3.4 Durable medical tools
		InstallCatalogueItem(Historical05Stock.MedievalMedicalLinenMedicineStrainer());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalStoneMortarAndPestle());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalCeramicApothecaryMortar());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalBronzeOintmentSpatula());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalBoneOintmentSpatula());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalHornDosingSpoon());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalGlassCuppingVessel());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalClayCuppingCup());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalLeechJar());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalBronzeScalpel());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalWroughtIronSurgicalKnife());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalBronzeForceps());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalBronzeSurgicalProbe());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalBronzeArterialClamp());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalSmallBonesaw());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalBronzeCauteryIron());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalWroughtIronCauteryBrazier());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalApothecaryBalanceScale());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalSurgicalNeedleCase());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalApothecarySortingTray());


		// 3.5 Drug-bearing medicines, vessels, smoke, and fumigation
		InstallCatalogueItem(Historical05Stock.MedievalDrugHoneyPoulticePot());

		InstallCatalogueItem(Historical05Stock.MedievalDrugGarlicSalvePot());

		InstallCatalogueItem(Historical05Stock.MedievalDrugAloeBurnSalveJar());

		InstallCatalogueItem(Historical05Stock.MedievalDrugHerbalBurnSalvePot());

		InstallCatalogueItem(Historical05Stock.MedievalDrugYarrowStypticCake());

		InstallCatalogueItem(Historical05Stock.MedievalDrugAlumStypticCone());

		InstallCatalogueItem(Historical05Stock.MedievalDrugYarrowLinenStypticRoll());

		InstallCatalogueItem(Historical05Stock.MedievalDrugAlumWoolPressurePad());

		InstallCatalogueItem(Historical05Stock.MedievalDrugHoneyAloeBurnDressing());

		InstallCatalogueItem(Historical05Stock.MedievalDrugGarlicHoneyPoulticePacket());

		InstallCatalogueItem(Historical05Stock.MedievalDrugWillowBarkLozengePacket());

		InstallCatalogueItem(Historical05Stock.MedievalDrugMandrakeSleepPellets());

		InstallCatalogueItem(Historical05Stock.MedievalDrugMintLozengePacket());

		InstallCatalogueItem(Historical05Stock.MedievalDrugEphedraHoneyCakes());

		InstallCatalogueItem(Historical05Stock.MedievalDrugFoxgloveWarningBeads());

		InstallCatalogueItem(Historical05Stock.MedievalDrugPoppyLatexBolus());

		InstallCatalogueItem(Historical05Stock.MedievalDrugMintGingerPastilles());

		InstallCatalogueItem(Historical05Stock.MedievalDrugTheriacElectuaryBall());

		InstallCatalogueItem(Historical05Stock.MedievalDrugTheriacTravelPacket());

		InstallCatalogueItem(Historical05Stock.MedievalDrugPoppyHoneySleepBolus());

		InstallCatalogueItem(Historical05Stock.MedievalDrugEmptyGlassMedicineVial());

		InstallCatalogueItem(Historical05Stock.MedievalDrugEmptyCeramicMedicineBottle());

		InstallCatalogueItem(Historical05Stock.MedievalDrugEmptyLeatherMedicineFlask());

		InstallCatalogueItem(Historical05Stock.MedievalDrugHornMedicineVial());

		InstallCatalogueItem(Historical05Stock.MedievalDrugWillowBarkTeaFlask());

		InstallCatalogueItem(Historical05Stock.MedievalDrugMandrakeDraughtBottle());

		InstallCatalogueItem(Historical05Stock.MedievalDrugMintInfusionFlask());

		InstallCatalogueItem(Historical05Stock.MedievalDrugEphedraBrewFlask());

		InstallCatalogueItem(Historical05Stock.MedievalDrugFoxgloveTinctureVial());

		InstallCatalogueItem(Historical05Stock.MedievalDrugPoppyLatexDraughtBottle());

		InstallCatalogueItem(Historical05Stock.MedievalDrugMintGingerTonicFlask());

		InstallCatalogueItem(Historical05Stock.MedievalDrugTheriacSyrupBottle());

		InstallCatalogueItem(Historical05Stock.MedievalDrugPlainMedicineBottleSet());

		InstallCatalogueItem(Historical05Stock.MedievalDrugMandrakeSmokeCone());

		InstallCatalogueItem(Historical05Stock.MedievalDrugHenbaneSmokeRoll());

		InstallCatalogueItem(Historical05Stock.MedievalDrugBronchialSmokePellets());

		InstallCatalogueItem(Historical05Stock.MedievalDrugSoporificSmokeCone());

		InstallCatalogueItem(Historical05Stock.MedievalDrugPlainFumigationPastilles());

		InstallCatalogueItem(Historical05Stock.MedievalDrugResinHerbFumigationPacket());

		InstallCatalogueItem(Historical05Stock.MedievalDrugMandrakeFumigationCenser());

		InstallCatalogueItem(Historical05Stock.MedievalDrugHenbaneFumigationBowl());

		InstallCatalogueItem(Historical05Stock.MedievalDrugBronchialFumigationCenser());

		InstallCatalogueItem(Historical05Stock.MedievalDrugSoporificSickroomBrazier());

		InstallCatalogueItem(Historical05Stock.MedievalDrugPortableFumigationCasket());


		// 3.6 Mobility, casualty transport, and prosthetics
		InstallCatalogueItem(Historical05Stock.MedievalMedicalPaddedWillowSplints());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalReedFingerSplints());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalPaddedLegSplints());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalLinenArmSling());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalLeatherShoulderSling());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalBambooTravelSplints());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalForkedOakCrutch());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalPaddedWillowCrutch());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalStaffCrutch());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalCanvasFieldStretcher());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalWoodenLitter());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalDragSling());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalWoodenTravois());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalWinterCasualtySled());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalWoundedHarness());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalWoodenPegFoot());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalLeftLowerLegProsthesis());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalRightLowerLegProsthesis());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalLeftPlainHandProsthesis());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalRightHookHand());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalLeftGlassEye());

		InstallCatalogueItem(Historical05Stock.MedievalMedicalRightOrnamentalFoot());
	}
}
