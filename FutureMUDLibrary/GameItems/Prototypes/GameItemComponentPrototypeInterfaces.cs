using System.Collections.Generic;
using MudSharp.Economy;
using MudSharp.Economy.Currency;
using MudSharp.Computers;
using MudSharp.GameItems.Interfaces;

#nullable enable

namespace MudSharp.GameItems.Prototypes;

public interface IGameItemComponentPrototype<TComponent> : IGameItemComponentProto
	where TComponent : IGameItemComponent
{
}

public interface IExclusiveGameItemComponentPrototype<TComponent> : IGameItemComponentPrototype<TComponent>
	where TComponent : IGameItemComponent
{
}

public interface IAggregateGameItemComponentPrototype<TComponent> : IGameItemComponentPrototype<TComponent>
	where TComponent : IGameItemComponent
{
}

public interface IClimbingAidPrototype : IExclusiveGameItemComponentPrototype<IClimbingAid>
{
}

public interface IEquippedItemBonusProviderPrototype : IAggregateGameItemComponentPrototype<IEquippedItemBonusProvider>
{
}

public interface IItemInteractionPermissionsPrototype : IAggregateGameItemComponentPrototype<IItemInteractionPermissions>
{
}

public interface ICurseRemovableItemPrototype : IAggregateGameItemComponentPrototype<ICurseRemovableItem>
{
}

public interface ITransientItemPolicyPrototype : IAggregateGameItemComponentPrototype<ITransientItemPolicy>
{
}

public interface IActiveCraftGameItemComponentPrototype : IExclusiveGameItemComponentPrototype<IActiveCraftGameItemComponent>
{
}

public interface ISpellbookPrototype : IExclusiveGameItemComponentPrototype<ISpellbook> { }
public interface ISpellScrollPrototype : IExclusiveGameItemComponentPrototype<ISpellScroll> { }

public interface IAffectQualityPrototype : IAggregateGameItemComponentPrototype<IAffectQuality>
{
}

public interface IAmmoPrototype : IExclusiveGameItemComponentPrototype<IAmmo>
{
}

public interface IArtilleryPiecePrototype : IExclusiveGameItemComponentPrototype<IArtilleryPiece>, IRangedWeaponPlatformPrototype
{
}

public interface IArtilleryAmmunitionPrototype : IExclusiveGameItemComponentPrototype<IArtilleryAmmunition>, IAmmoPrototype
{
}

public interface IArtilleryChamberPrototype : IExclusiveGameItemComponentPrototype<IArtilleryChamber>
{
}

public interface IArtilleryMountPrototype : IExclusiveGameItemComponentPrototype<IArtilleryMount>
{
}

public interface IItemTimeRateModifierPrototype : IAggregateGameItemComponentPrototype<IItemTimeRateModifier>
{
}

public interface IItemTimeRateSensitivePrototype : IAggregateGameItemComponentPrototype<IItemTimeRateSensitive>
{
}

public interface IPackageFreshnessModifierPrototype : IExclusiveGameItemComponentPrototype<IPackageFreshnessModifier>,
	IItemTimeRateModifierPrototype
{
}

public interface IWeaponCarrierAttachmentPrototype : IExclusiveGameItemComponentPrototype<IWeaponCarrierAttachment>
{
}

public interface IAmmoClipPrototype : IExclusiveGameItemComponentPrototype<IAmmoClip>, IContainerPrototype
{
}

public interface IAnsweringMachinePrototype : IExclusiveGameItemComponentPrototype<IAnsweringMachine>, ITelephonePrototype
{
}

public interface IApplyPrototype : IExclusiveGameItemComponentPrototype<IApply>
{
}

public interface IArmageddonEmberSeedComponentPrototype : IExclusiveGameItemComponentPrototype<IArmageddonEmberSeedComponent>, IApplyPrototype
{
}

public interface IArmageddonTopicalDoseComponentPrototype : IExclusiveGameItemComponentPrototype<IArmageddonTopicalDoseComponent>, IApplyPrototype
{
}

public interface IArmourPrototype : IExclusiveGameItemComponentPrototype<IArmour>
{
}

/// <summary>
/// Marker for an item component that exposes one or more compatible media endpoints. Endpoints themselves are
/// aggregate capabilities so a composite item can combine a display, a deck and a computer gateway.
/// </summary>
public interface IMediaEndpointPrototype : IAggregateGameItemComponentPrototype<IMediaEndpoint>
{
}

public interface IMediaSourcePrototype : IAggregateGameItemComponentPrototype<IMediaSource>, IMediaEndpointPrototype
{
}

public interface IMediaCaptureSourcePrototype : IExclusiveGameItemComponentPrototype<IMediaCaptureSource>,
	IMediaSourcePrototype
{
}

public interface IMediaSinkPrototype : IAggregateGameItemComponentPrototype<IMediaSink>, IMediaEndpointPrototype
{
}

public interface IMediaBoundSinkPrototype : IAggregateGameItemComponentPrototype<IMediaBoundSink>,
	IMediaSinkPrototype
{
}

public interface IMediaAudioSinkPrototype : IAggregateGameItemComponentPrototype<IMediaAudioSink>,
	IMediaBoundSinkPrototype
{
}

public interface IMediaCameraPrototype : IMediaCaptureSourcePrototype, IConnectablePrototype
{
}

public interface IPushToTalkMicrophonePrototype : IMediaSourcePrototype, ITransmitPrototype,
	IConnectablePrototype
{
}

public interface IMediaMonitorPrototype : IExclusiveGameItemComponentPrototype<IMediaMonitor>, IMediaAudioSinkPrototype,
	IConnectablePrototype
{
}

public interface IMediaSpeakerPrototype : IMediaAudioSinkPrototype, IConnectablePrototype
{
}

public interface IComputerMediaInterfacePrototype : IAggregateGameItemComponentPrototype<IComputerMediaInterface>,
	IMediaBoundSinkPrototype, IMediaSourcePrototype, IConnectablePrototype
{
}

public interface IMediaDeckPrototype : IExclusiveGameItemComponentPrototype<IMediaDeck>, IMediaBoundSinkPrototype,
	IMediaSourcePrototype, IConnectablePrototype
{
}

public interface IDigitalMediaRecorderPrototype : IExclusiveGameItemComponentPrototype<IDigitalMediaRecorder>,
	IMediaDeckPrototype
{
}

public interface IMediaStorageMediumPrototype : IExclusiveGameItemComponentPrototype<IMediaStorageMedium>
{
}

public interface IMediaCablePrototype : IMediaBoundSinkPrototype, IMediaSourcePrototype, IConnectablePrototype
{
}

public interface IMediaSplitterPrototype : IMediaBoundSinkPrototype, IMediaSourcePrototype, IConnectablePrototype
{
}

public interface IAutomationHousingPrototype : IExclusiveGameItemComponentPrototype<IAutomationHousing>
{
}

public interface IAutomationMountablePrototype : IExclusiveGameItemComponentPrototype<IAutomationMountable>
{
}

public interface IAutomationMountHostPrototype : IExclusiveGameItemComponentPrototype<IAutomationMountHost>
{
}

public interface IAccessControlReaderPrototype : IExclusiveGameItemComponentPrototype<IAccessControlReader>,
	ISignalSourceComponentPrototype, IAutomationMountablePrototype, IConnectablePrototype
{
}

public interface IKeypadPrototype : IExclusiveGameItemComponentPrototype<IKeypad>, IAccessControlReaderPrototype,
	ISelectablePrototype
{
}

public interface IBiometricScannerPrototype : IExclusiveGameItemComponentPrototype<IBiometricScanner>,
	IAccessControlReaderPrototype
{
}

public interface IKeycardPrototype : IExclusiveGameItemComponentPrototype<IKeycard>
{
}

public interface IKeycardScannerPrototype : IExclusiveGameItemComponentPrototype<IKeycardScanner>,
	IAccessControlReaderPrototype
{
}

public interface IKeycardWriterPrototype : IExclusiveGameItemComponentPrototype<IKeycardWriter>, IConsumePowerPrototype,
	ISwitchablePrototype, IOnOffPrototype, IAutomationMountablePrototype, IConnectablePrototype
{
}

public interface IBankPaymentItemPrototype : IExclusiveGameItemComponentPrototype<IBankPaymentItem>
{
}

public interface IBatteryPrototype : IExclusiveGameItemComponentPrototype<IBattery>
{
}

public interface IBeltPrototype : IExclusiveGameItemComponentPrototype<IBelt>
{
}

public interface IBeltablePrototype : IExclusiveGameItemComponentPrototype<IBeltable>
{
}

public interface IBlindfoldPrototype : IExclusiveGameItemComponentPrototype<IBlindfold>
{
}

public interface IBoardItemPrototype : IExclusiveGameItemComponentPrototype<IBoardItem>
{
}

public interface IBodyRemainsPrototype : IExclusiveGameItemComponentPrototype<IBodyRemains>, IButcherablePrototype
{
}

public interface IButcherablePrototype : IExclusiveGameItemComponentPrototype<IButcherable>
{
}

public interface ICanConnectToElectricalGridPrototype : IAggregateGameItemComponentPrototype<ICanConnectToElectricalGrid>, ICanConnectToGridPrototype
{
}

public interface ICanConnectToGridPrototype : IAggregateGameItemComponentPrototype<ICanConnectToGrid>
{
}

public interface ICanConnectToLiquidGridPrototype : IAggregateGameItemComponentPrototype<ICanConnectToLiquidGrid>, ICanConnectToGridPrototype
{
}

public interface ICanConnectToTelecommunicationsGridPrototype : IAggregateGameItemComponentPrototype<ICanConnectToTelecommunicationsGrid>, ICanConnectToGridPrototype
{
}

public interface ICannulaPrototype : IExclusiveGameItemComponentPrototype<ICannula>, IConnectablePrototype, IImplantPrototype
{
}

public interface ICellPhoneTowerPrototype : IExclusiveGameItemComponentPrototype<ICellPhoneTower>, IConsumePowerPrototype, IOnOffPrototype
{
}

public interface IChairPrototype : IExclusiveGameItemComponentPrototype<IChair>
{
}

public interface IChangeCharacteristicsPrototype : IExclusiveGameItemComponentPrototype<IChangeCharacteristics>
{
}

public interface IChangeTraitsInInventoryPrototype : IAggregateGameItemComponentPrototype<IChangeTraitsInInventory>
{
}

public interface ICommodityPrototype : IExclusiveGameItemComponentPrototype<ICommodity>
{
}

public interface IConditionDegradingComponentPrototype : IAggregateGameItemComponentPrototype<IConditionDegradingComponent>, IAffectQualityPrototype
{
}

public interface IConnectablePrototype : IAggregateGameItemComponentPrototype<IConnectable>
{
}

public interface IConsumePowerPrototype : IAggregateGameItemComponentPrototype<IConsumePower>
{
}

public interface IContainerPrototype : IExclusiveGameItemComponentPrototype<IContainer>
{
}

public interface ISpellPocketPrototype : IExclusiveGameItemComponentPrototype<ISpellPocket>, IContainerPrototype
{
}

public interface ICorpsePrototype : IExclusiveGameItemComponentPrototype<ICorpse>, IBodyRemainsPrototype
{
}

public interface ICorrectMyopiaPrototype : IExclusiveGameItemComponentPrototype<ICorrectMyopia>
{
}

public interface ICrutchPrototype : IExclusiveGameItemComponentPrototype<ICrutch>
{
}

public interface ICurrencyPilePrototype : IExclusiveGameItemComponentPrototype<ICurrencyPile>
{
}

public interface IDefibrillatorPrototype : IExclusiveGameItemComponentPrototype<IDefibrillator>, IConsumePowerPrototype
{
}

public interface IDestroyablePrototype : IExclusiveGameItemComponentPrototype<IDestroyable>
{
}

public interface IDetonatablePrototype : IExclusiveGameItemComponentPrototype<IDetonatable>
{
}

public interface IImpactDetonatorPrototype : IExclusiveGameItemComponentPrototype<IImpactDetonator>
{
}

public interface IArmableExplosiveTriggerPrototype : IExclusiveGameItemComponentPrototype<IArmableExplosiveTrigger>
{
}

public interface IPinPullExplosiveTriggerPrototype : IExclusiveGameItemComponentPrototype<IPinPullExplosiveTrigger>
{
}

public interface IDicePrototype : IExclusiveGameItemComponentPrototype<IDice>
{
}

public interface IDoorPrototype : IExclusiveGameItemComponentPrototype<IDoor>, IOpenablePrototype, ILockablePrototype
{
}

public interface IDragAidPrototype : IExclusiveGameItemComponentPrototype<IDragAid>
{
}

public interface IHitchGearPrototype : IExclusiveGameItemComponentPrototype<IHitchGear>, IDragAidPrototype
{
}

public interface IRidingGearPrototype : IExclusiveGameItemComponentPrototype<IRidingGear>
{
}

public interface IDripPrototype : IExclusiveGameItemComponentPrototype<IDrip>, IConnectablePrototype
{
}

public interface IEdiblePrototype : IExclusiveGameItemComponentPrototype<IEdible>
{
}

public interface IExternalBloodOxygenatorPrototype : IExclusiveGameItemComponentPrototype<IExternalBloodOxygenator>, IConnectablePrototype
{
}

public interface IExternalOrganFunctionPrototype : IExclusiveGameItemComponentPrototype<IExternalOrganFunction>, IConnectablePrototype
{
}

public interface IFaxMachinePrototype : IExclusiveGameItemComponentPrototype<IFaxMachine>, ITelephonePrototype
{
}

public interface IFileSignalGeneratorPrototype : IExclusiveGameItemComponentPrototype<IFileSignalGenerator>, ISignalSourceComponentPrototype
{
}

public interface IFlipPrototype : IExclusiveGameItemComponentPrototype<IFlip>
{
}

public interface IGagPrototype : IExclusiveGameItemComponentPrototype<IGag>
{
}

public interface IGasContainerPrototype : IExclusiveGameItemComponentPrototype<IGasContainer>
{
}

public interface IGasSupplyPrototype : IExclusiveGameItemComponentPrototype<IGasSupply>, IConnectablePrototype
{
}

public interface IHoldablePrototype : IExclusiveGameItemComponentPrototype<IHoldable>
{
}

/// <summary>
/// Marks projection components whose parent inherits its effective world position from another
/// item. Multiple projection components may coexist on one prototype, so this capability is
/// aggregate rather than exclusive.
/// </summary>
public interface IProvideItemSpatialHostPrototype : IAggregateGameItemComponentPrototype<IProvideItemSpatialHost>
{
}

public interface IImmobilisePrototype : IExclusiveGameItemComponentPrototype<IImmobilise>
{
}

public interface IImplantPrototype : IExclusiveGameItemComponentPrototype<IImplant>, IConsumePowerPrototype
{
}

public interface IImplantMeleeWeaponPrototype : IExclusiveGameItemComponentPrototype<IImplantMeleeWeapon>, IImplantPrototype, IMeleeWeaponPrototype
{
}

public interface IImplantNeuralLinkPrototype : IExclusiveGameItemComponentPrototype<IImplantNeuralLink>, IImplantPrototype
{
}

public interface IImplantPowerPlantPrototype : IExclusiveGameItemComponentPrototype<IImplantPowerPlant>, IImplantPrototype
{
}

public interface IImplantPowerSupplyPrototype : IExclusiveGameItemComponentPrototype<IImplantPowerSupply>, IProducePowerPrototype
{
}

public interface IImplantReportStatusPrototype : IExclusiveGameItemComponentPrototype<IImplantReportStatus>, IImplantPrototype
{
}

public interface IImplantRespondToCommandsPrototype : IExclusiveGameItemComponentPrototype<IImplantRespondToCommands>, IImplantPrototype
{
}

public interface IImplantComputerHostPrototype : IExclusiveGameItemComponentPrototype<IImplantComputerHost>,
	IImplantRespondToCommandsPrototype
{
}

public interface IImplantComputerPeripheralPrototype : IExclusiveGameItemComponentPrototype<IImplantComputerPeripheral>,
	IImplantRespondToCommandsPrototype
{
}

public interface IImplantComputerStoragePrototype : IExclusiveGameItemComponentPrototype<IImplantComputerStorage>,
	IImplantComputerPeripheralPrototype
{
}

public interface IImplantComputerTerminalPrototype : IExclusiveGameItemComponentPrototype<IImplantComputerTerminal>,
	IImplantComputerPeripheralPrototype
{
}

public interface IImplantAVRecorderPrototype : IExclusiveGameItemComponentPrototype<IImplantAVRecorder>,
	IImplantComputerPeripheralPrototype, IDigitalMediaRecorderPrototype
{
}

public interface IImplantTraitChangePrototype : IExclusiveGameItemComponentPrototype<IImplantTraitChange>, IImplantPrototype
{
}

public interface IInjectPrototype : IExclusiveGameItemComponentPrototype<IInject>
{
}

public interface IIncenseBurnerPrototype : IExclusiveGameItemComponentPrototype<IIncenseBurner>, ILightablePrototype, IContainerPrototype
{
}

public interface IInstrumentPrototype : IExclusiveGameItemComponentPrototype<IInstrument>
{
}

public interface ISignalInstrumentPrototype : IExclusiveGameItemComponentPrototype<ISignalInstrument>,
	IInstrumentPrototype
{
}

public interface IMilitaryStandardPrototype : IExclusiveGameItemComponentPrototype<IMilitaryStandard>
{
}

public interface IInsertablePrototype : IExclusiveGameItemComponentPrototype<IInsertable>
{
}

public interface IInsulatingPrototype : IExclusiveGameItemComponentPrototype<IInsulating>
{
}

public interface IJammableWeaponPrototype : IExclusiveGameItemComponentPrototype<IJammableWeapon>, IRangedWeaponPrototype
{
}

public interface IKeyPrototype : IExclusiveGameItemComponentPrototype<IKey>
{
}

public interface IKeyringPrototype : IExclusiveGameItemComponentPrototype<IKeyring>, IKeyPrototype
{
}

public interface ILaserPowerPackPrototype : IExclusiveGameItemComponentPrototype<ILaserPowerPack>
{
}

public interface ILightablePrototype : IExclusiveGameItemComponentPrototype<ILightable>
{
}

public interface ILiquidContainerPrototype : IExclusiveGameItemComponentPrototype<ILiquidContainer>, IOpenablePrototype
{
}

/// <summary>A liquid vessel with callback-free prepared contents publication.</summary>
public interface IPreparedLiquidContainerPrototype : ILiquidContainerPrototype, IExclusiveGameItemComponentPrototype<IPreparedLiquidContainer>
{
}

public interface ILiquidGridSupplierPrototype : IExclusiveGameItemComponentPrototype<ILiquidGridSupplier>
{
}

public interface IListablePrototype : IExclusiveGameItemComponentPrototype<IListable>
{
}

public interface ILockPrototype : IExclusiveGameItemComponentPrototype<ILock>
{
}

public interface ILockablePrototype : IExclusiveGameItemComponentPrototype<ILockable>
{
}

public interface IMusketCartridgePrototype : IExclusiveGameItemComponentPrototype<IMusketCartridge>
{
}

public interface IBayonetAttachmentPrototype : IExclusiveGameItemComponentPrototype<IBayonetAttachment>
{
}

public interface IFirearmAttachmentPrototype : IExclusiveGameItemComponentPrototype<IFirearmAttachment>
{
}

public interface IFirearmPrototype : IExclusiveGameItemComponentPrototype<IFirearm>, IRangedWeaponPrototype
{
}

public interface IFirearmAttachmentHostPrototype :
	IExclusiveGameItemComponentPrototype<IFirearmAttachmentHost>
{
}

public interface ILocksmithingToolPrototype : IExclusiveGameItemComponentPrototype<ILocksmithingTool>
{
}

public interface ILodgeConsequencePrototype : IExclusiveGameItemComponentPrototype<ILodgeConsequence>
{
}

public interface IMarketGoodWeightItemPrototype : IExclusiveGameItemComponentPrototype<IMarketGoodWeightItem>
{
}

public interface IMeasuringInstrumentPrototype : IExclusiveGameItemComponentPrototype<IMeasuringInstrument>
{
}

public interface IMeleeWeaponPrototype : IExclusiveGameItemComponentPrototype<IMeleeWeapon>, IWieldablePrototype
{
}

public interface IMicrocontrollerPrototype : IExclusiveGameItemComponentPrototype<IMicrocontroller>, ISignalSourceComponentPrototype, IConsumePowerPrototype, ISwitchablePrototype, IOnOffPrototype
{
}

public interface INaturalResistancePrototype : IExclusiveGameItemComponentPrototype<INaturalResistance>
{
}

public interface IObscureCharacteristicsPrototype : IExclusiveGameItemComponentPrototype<IObscureCharacteristics>
{
}

public interface IObscureIdentityPrototype : IExclusiveGameItemComponentPrototype<IObscureIdentity>, IObscureCharacteristicsPrototype
{
}

public interface IOfferingReceiverPrototype : IExclusiveGameItemComponentPrototype<IOfferingReceiver>, IContainerPrototype
{
}

public interface IOnOffPrototype : IAggregateGameItemComponentPrototype<IOnOff>
{
}

public interface IOpenablePrototype : IExclusiveGameItemComponentPrototype<IOpenable>
{
}

public interface IOrganImplantPrototype : IExclusiveGameItemComponentPrototype<IOrganImplant>, IImplantPrototype
{
}

public interface IPerishablePrototype : IExclusiveGameItemComponentPrototype<IPerishable>
{
}

public interface IPreparedFoodPrototype : IExclusiveGameItemComponentPrototype<IPreparedFood>, IEdiblePrototype,
	IPerishablePrototype
{
}

public interface IProduceHeatPrototype : IAggregateGameItemComponentPrototype<IProduceHeat>
{
}

public interface IProduceLightPrototype : IExclusiveGameItemComponentPrototype<IProduceLight>
{
}

public interface IProducePowerPrototype : IAggregateGameItemComponentPrototype<IProducePower>
{
}

public interface IPrimaryPowerProducerPrototype : IProducePowerPrototype
{
}

public interface IProstheticPrototype : IExclusiveGameItemComponentPrototype<IProsthetic>
{
}

public interface IProstheticMeleeWeaponPrototype : IExclusiveGameItemComponentPrototype<IProstheticMeleeWeapon>, IMeleeWeaponPrototype, IProstheticPrototype
{
}

public interface IProvideCoverPrototype : IExclusiveGameItemComponentPrototype<IProvideCover>
{
}

public interface IProvideGasForBreathingPrototype : IExclusiveGameItemComponentPrototype<IProvideGasForBreathing>
{
}

public interface IProvideItemTargetProjectionsPrototype : IAggregateGameItemComponentPrototype<IProvideItemTargetProjections>
{
}

public interface IPuffablePrototype : IExclusiveGameItemComponentPrototype<IPuffable>
{
}

public interface IQualityByTagPrototype : IExclusiveGameItemComponentPrototype<IQualityByTag>
{
}

public interface IRangedWeaponPlatformPrototype : IExclusiveGameItemComponentPrototype<IRangedWeaponPlatform>
{
}

public interface IEmplaceableRangedWeaponPrototype : IExclusiveGameItemComponentPrototype<IEmplaceableRangedWeapon>, IRangedWeaponPrototype
{
}

public interface IRangedWeaponPrototype : IExclusiveGameItemComponentPrototype<IRangedWeapon>, IWieldablePrototype, IRangedWeaponPlatformPrototype
{
}

public interface IRangedWeaponWithUnreadyEventPrototype : IExclusiveGameItemComponentPrototype<IRangedWeaponWithUnreadyEvent>, IRangedWeaponPrototype
{
}

public interface IReadablePrototype : IExclusiveGameItemComponentPrototype<IReadable>
{
}

public interface IReceivePrototype : IExclusiveGameItemComponentPrototype<IReceive>
{
}

public interface IRepairKitPrototype : IExclusiveGameItemComponentPrototype<IRepairKit>
{
}

public interface IRespondToSignalPrototype : IExclusiveGameItemComponentPrototype<IRespondToSignal>
{
}

public interface IRestraintPrototype : IExclusiveGameItemComponentPrototype<IRestraint>
{
}

public interface ISealStampPrototype : IExclusiveGameItemComponentPrototype<ISealStamp>
{
}

public interface ISealablePrototype : IExclusiveGameItemComponentPrototype<ISealable>
{
}

public interface IRuntimeConfigurableSignalSinkComponentPrototype : IAggregateGameItemComponentPrototype<IRuntimeConfigurableSignalSinkComponent>, ISignalSinkComponentPrototype
{
}

public interface IRuntimeProgrammableMicrocontrollerPrototype : IExclusiveGameItemComponentPrototype<IRuntimeProgrammableMicrocontroller>, IMicrocontrollerPrototype
{
}

public interface ISelectablePrototype : IExclusiveGameItemComponentPrototype<ISelectable>
{
}

public interface ISalvageablePrototype : IExclusiveGameItemComponentPrototype<ISalvageable>
{
}

public interface ISeveredBodypartPrototype : IExclusiveGameItemComponentPrototype<ISeveredBodypart>, IContainerPrototype, IButcherablePrototype
{
}

public interface ISharpenPrototype : IExclusiveGameItemComponentPrototype<ISharpen>
{
}

public interface ISheathPrototype : IExclusiveGameItemComponentPrototype<ISheath>
{
}

public interface IMultiSlotSheathPrototype : IExclusiveGameItemComponentPrototype<IMultiSlotSheath>, ISheathPrototype
{
}

public interface IShieldPrototype : IExclusiveGameItemComponentPrototype<IShield>, IWieldablePrototype
{
}

public interface IShopStallPrototype : IExclusiveGameItemComponentPrototype<IShopStall>, IContainerPrototype
{
}

public interface ISignalCableSegmentPrototype : IExclusiveGameItemComponentPrototype<ISignalCableSegment>, ISignalSourceComponentPrototype
{
}

public interface ISignalSinkComponentPrototype : IAggregateGameItemComponentPrototype<ISignalSinkComponent>
{
}

public interface ISignalSourceComponentPrototype : IAggregateGameItemComponentPrototype<ISignalSourceComponent>
{
}

public interface ISmokeablePrototype : IExclusiveGameItemComponentPrototype<ISmokeable>, ILightablePrototype
{
}

public interface IStableTicketPrototype : IExclusiveGameItemComponentPrototype<IStableTicket>
{
}

public interface IStackablePrototype : IExclusiveGameItemComponentPrototype<IStackable>
{
}

public interface ISwallowablePrototype : IExclusiveGameItemComponentPrototype<ISwallowable>
{
}

public interface ISwitchablePrototype : IAggregateGameItemComponentPrototype<ISwitchable>
{
}

public interface ITablePrototype : IExclusiveGameItemComponentPrototype<ITable>
{
}

public interface IConsumablePaperPrototype : IExclusiveGameItemComponentPrototype<IConsumablePaper>
{
}

public interface ITearablePrototype : IExclusiveGameItemComponentPrototype<ITearable>
{
}

public interface ITelephonePrototype : IExclusiveGameItemComponentPrototype<ITelephone>, ITransmitPrototype, IReceivePrototype, IConsumePowerPrototype, ISwitchablePrototype, IOnOffPrototype
{
}

public interface ITelephoneNumberOwnerPrototype : IAggregateGameItemComponentPrototype<ITelephoneNumberOwner>
{
}

public interface ITimePiecePrototype : IExclusiveGameItemComponentPrototype<ITimePiece>
{
}

public interface IToolItemPrototype : IExclusiveGameItemComponentPrototype<IToolItem>
{
}

public interface ITransmitPrototype : IExclusiveGameItemComponentPrototype<ITransmit>
{
}

public interface ITreatmentPrototype : IExclusiveGameItemComponentPrototype<ITreatment>
{
}

public interface ITurnablePrototype : IExclusiveGameItemComponentPrototype<ITurnable>
{
}

public interface IVariablePrototype : IExclusiveGameItemComponentPrototype<IVariable>
{
}

public interface IVehicleExteriorPrototype : IExclusiveGameItemComponentPrototype<IVehicleExterior>, IProvideItemTargetProjectionsPrototype
{
	/// <summary>Optional compartment prototype to source-room mappings for authored interiors.</summary>
	IReadOnlyDictionary<long, long> InteriorRoomTemplates => new Dictionary<long, long>();
}

public interface IVehicleAccessPointItemPrototype : IExclusiveGameItemComponentPrototype<IVehicleAccessPointItem>,
	IOpenablePrototype, ILockablePrototype, IProvideItemSpatialHostPrototype
{
}

public interface IVehicleCargoSpaceItemPrototype : IExclusiveGameItemComponentPrototype<IVehicleCargoSpaceItem>,
	IProvideItemSpatialHostPrototype
{
}

public interface IVehicleInstallablePrototype : IExclusiveGameItemComponentPrototype<IVehicleInstallable>
{
}

public interface IVehicleOarPrototype : IExclusiveGameItemComponentPrototype<IVehicleOar>
{
}

public interface IOutboardMotorPrototype : IExclusiveGameItemComponentPrototype<IOutboardMotor>
{
}

public interface IVehicleEnginePrototype : IExclusiveGameItemComponentPrototype<IVehicleEngine>
{
}

public interface IVendingMachinePrototype : IExclusiveGameItemComponentPrototype<IVendingMachine>, ISelectablePrototype, IListablePrototype
{
}

public interface IWearablePrototype : IExclusiveGameItemComponentPrototype<IWearable>
{
}

public interface IWieldablePrototype : IExclusiveGameItemComponentPrototype<IWieldable>
{
}

public interface IWriteablePrototype : IExclusiveGameItemComponentPrototype<IWriteable>
{
}

public interface IWritingImplementPrototype : IExclusiveGameItemComponentPrototype<IWritingImplement>
{
}

public interface IZeroGravityAnchorItemPrototype : IExclusiveGameItemComponentPrototype<IZeroGravityAnchorItem>
{
}

public interface IZeroGravityPropulsionPrototype : IExclusiveGameItemComponentPrototype<IZeroGravityPropulsion>
{
}

public interface IZeroGravityTetherItemPrototype : IExclusiveGameItemComponentPrototype<IZeroGravityTetherItem>
{
}

public interface IConditionalBindingItemPrototype : IExclusiveGameItemComponentPrototype<IConditionalBindingItem> { }
public interface ISpellSelectionShrinePrototype : IExclusiveGameItemComponentPrototype<ISpellSelectionShrine> { }
