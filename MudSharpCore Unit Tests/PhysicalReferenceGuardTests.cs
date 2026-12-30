#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Xml.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Database;
using MudSharp.Economy.Employment;
using MudSharp.Effects;
using MudSharp.Effects.Interfaces;
using MudSharp.Effects.Concrete;
using MudSharp.Effects.Concrete.SpellEffects;
using MudSharp.Body;
using MudSharp.Magic;
using MudSharp.Magic.Lifecycle;
using MudSharp.Framework;
using MudSharp.Framework.Revision;
using MudSharp.NPC.Templates;
using MudSharp.FutureProg;
using Db = MudSharp.Models;

namespace MudSharp_Unit_Tests;

[TestClass]
public class PhysicalReferenceGuardTests
{
	[TestMethod]
	public void RemainsComponents_FilteringOneBorrowedCorpse_TranslatesBeforeMaterialisation()
	{
		var options = new DbContextOptionsBuilder<FuturemudDatabaseContext>()
			.UseMySql("server=localhost;database=translation_only", ServerVersion.Parse("8.0.36-mysql"))
			.Options;
		using var context = new FuturemudDatabaseContext(options);
		var bodyItem = 317L;
		var sql = PhysicalReferenceGuard.RemainsComponents(context)
			.Where(x => x.ItemId == bodyItem && x.Type == "Corpse")
			.Select(x => x.Definition).ToQueryString();
		StringAssert.Contains(sql, "GameItemId");
		StringAssert.Contains(sql, "Definition");
		StringAssert.Contains(sql, "317");
	}

	private static PhysicalReferenceTargets Targets(PhysicalEntityKind kind, long id = 17) => new([new(kind, id, "candidate")]);
	private static string Effect(string type, string fields) => $"<Effects><Effect><Type>{type}</Type><Effect>{fields}</Effect></Effect></Effects>";

	[TestMethod]
	[DataRow("BodyBackup", "<BackupBodyId>17</BackupBodyId>")]
	[DataRow("SpellBodyBackup", "<BackupBodyId>&#49;&#55;</BackupBodyId>")]
	[DataRow("ForcedTransformationBaseline", "<BaselineBodyId>17</BaselineBodyId>")]
	[DataRow("SpellTransformForm", "<FormBodyId>17</FormBodyId><PriorBodyId>23</PriorBodyId>")]
	[DataRow("SpellLiveBodyPossession", "<AnchorCharacterId>10</AnchorCharacterId><TargetCharacterId>11</TargetCharacterId><TargetBodyId>17</TargetBodyId>")]
	public void Effects_KnownBodyFields_RetainOnlyTheirTypedBody(string type, string fields)
	{
		var refs = PhysicalReferenceCodecs.Effects(Effect(type, fields)).ToArray();
		Assert.IsTrue(refs.Any(Targets(PhysicalEntityKind.Body).Includes));
		Assert.IsFalse(refs.Any(Targets(PhysicalEntityKind.Character).Includes));
	}

	[TestMethod]
	[DataRow("HasLegalCounsel", "<Lawyer>17</Lawyer>")]
	[DataRow("InCustodyOfEnforcer", "<Enforcer>17</Enforcer>")]
	[DataRow("Lawyering", "<EngagedBy>17</EngagedBy>")]
	[DataRow("OnTrial", "<Prosecutor>17</Prosecutor>")]
	[DataRow("MagicClairaudienceConcentration", "<Target>17</Target>")]
	[DataRow("AnimalHunt", "<Target>&#49;7</Target><Ai>17</Ai>")]
	[DataRow("MonsterIntent", "<Target>17</Target><LastRace>17</LastRace>")]
	[DataRow("MonsterState", "<Provoker>17</Provoker><WarningTarget>4</WarningTarget><Corpse>17</Corpse>")]
	[DataRow("SpellSubjectiveDescription", "<FixedPerceiver>17</FixedPerceiver><TargetId>23</TargetId>")]
	[DataRow("PsionicTrace", "<SourceCharacterId>17</SourceCharacterId><SourceCellId>17</SourceCellId>")]
	[DataRow("Trap", "<CreatorId>17</CreatorId>")]
	[DataRow("TrapPayloadSchedule", "<CreatorId>4</CreatorId><TargetCharacterId>17</TargetCharacterId>")]
	public void Effects_KnownCharacterFields_DoNotMixBodyOrWoundIds(string type, string fields)
	{
		var refs = PhysicalReferenceCodecs.Effects(Effect(type, fields)).ToArray();
		Assert.IsTrue(refs.Any(Targets(PhysicalEntityKind.Character).Includes));
		Assert.IsFalse(refs.Any(Targets(PhysicalEntityKind.Body).Includes));
		Assert.IsFalse(refs.Any(Targets(PhysicalEntityKind.Wound).Includes));
	}

	[TestMethod]
	public void ReferenceDocumentCache_UsesExactPayloadAndResolvesTargetsAndOwnersOnEachPass()
	{
		var documents = new PhysicalReferenceDocuments();
		const string legacy = "<Definition><OriginalCharacter>7</OriginalCharacter></Definition>";
		Assert.AreEqual(17L, PhysicalReferenceCodecs.Component("Corpse", legacy, _ => 17, documents).Single().Id);
		Assert.AreEqual(29L, PhysicalReferenceCodecs.Component("Corpse", legacy, _ => 29, documents).Single().Id);

		var body = new PhysicalReferenceTargets([new(PhysicalEntityKind.Body, 17, "body")]) { Documents = documents };
		var actor = new PhysicalReferenceTargets([new(PhysicalEntityKind.Character, 17, "actor")]) { Documents = documents };
		var xml = Effect("BodyBackup", "<BackupBodyId>17</BackupBodyId>");
		Assert.IsFalse(PhysicalReferenceCodecs.Effects(xml, targets: actor).Any());
		Assert.IsTrue(PhysicalReferenceCodecs.Effects(xml, targets: body).Any(body.Includes));
		Assert.IsFalse(PhysicalReferenceCodecs.Effects(xml.Replace("17", "18"), targets: body).Any(body.Includes));
		Assert.ThrowsExactly<System.Xml.XmlException>(() => PhysicalReferenceCodecs.Effects("<bad", targets: body).ToArray());
		documents.Clear();
		Assert.IsTrue(PhysicalReferenceCodecs.Effects(xml, targets: body).Any(body.Includes));
	}

	[TestMethod]
	public void RelationshipPlans_ReuseOnlyTheQueryAndTrackCurrentOwnersAndClaims()
	{
		using var db = Context();
		var first = new Db.Body { Id = 7 };
		var second = new Db.Body { Id = 8 };
		var infection = new Db.Infection { Id = 1, OwnerId = 7 };
		db.AddRange(first, second, infection);
		db.SaveChanges();
		Assert.IsFalse(CharacterArchiveService.ProjectionBodyReferencesAreClear(db, first, [], out var held));
		StringAssert.Contains(held, "Infection.OwnerId");
		Assert.IsTrue(CharacterArchiveService.ProjectionBodyReferencesAreClear(db, first, [infection], out _));
		Assert.IsTrue(CharacterArchiveService.ProjectionBodyReferencesAreClear(db, second, [], out _));
		infection.OwnerId = 8;
		db.SaveChanges();
		Assert.IsTrue(CharacterArchiveService.ProjectionBodyReferencesAreClear(db, first, [], out _));
		Assert.IsFalse(CharacterArchiveService.ProjectionBodyReferencesAreClear(db, second, [], out _));
	}

	[TestMethod]
	public void Effects_NestedSpellChildren_InspectTheirCodecWithoutReadingStoredSpellText()
	{
		var xml = Effect("MagicSpellParent", "<Caster>7</Caster><CasterInstance>17</CasterInstance>" +
			"<StoredSpell><Definition><Body>17</Body><Formula>17</Formula></Definition></StoredSpell>" +
			"<Children><Effect><Type>SpellBodyBackup</Type><Effect><BackupBodyId>23</BackupBodyId></Effect></Effect></Children>");
		var refs = PhysicalReferenceCodecs.Effects(xml).ToArray();
		Assert.IsTrue(refs.Any(Targets(PhysicalEntityKind.CharacterInstance).Includes));
		Assert.IsFalse(refs.Any(Targets(PhysicalEntityKind.Body).Includes));
		Assert.IsTrue(refs.Any(Targets(PhysicalEntityKind.Body, 23).Includes));
	}

	[TestMethod]
	[DataRow("RecentSpeechContext")]
	[DataRow("PsychometricHistory")]
	[DataRow("ItemHidden")]
	[DataRow("MorgueStoredCorpse")]
	[DataRow("CheckResult")]
	public void Effects_CanonicalHistoryAndUnknownNumericFields_DoNotCreatePhysicalLinks(string type)
	{
		Assert.IsFalse(PhysicalReferenceCodecs.Effects(Effect(type,
			"<SpeakerId>17</SpeakerId><TargetId>17</TargetId><BodyId>17</BodyId><Text>17</Text>"))
			.Any(Targets(PhysicalEntityKind.Character).Includes));
	}

	[TestMethod]
	public void Effects_MalformedActualField_ReportsExactCodecField()
	{
		var error = Assert.ThrowsExactly<FormatException>(() =>
			PhysicalReferenceCodecs.Effects(Effect("BodyBackup", "<BackupBodyId>broken</BackupBodyId>")).ToArray());
		StringAssert.Contains(error.Message, "BodyBackup/BackupBodyId");
	}

	[TestMethod]
	public void Effects_BodyOnlyCleanup_DoesNotValidateUnrelatedCharacterIdentityField()
	{
		Assert.AreEqual(0, PhysicalReferenceCodecs.Effects(Effect("HasLegalCounsel", "<Lawyer>broken</Lawyer>"),
			targets: Targets(PhysicalEntityKind.Body)).Count());
	}

	[TestMethod]
	[DataRow("Character", true)]
	[DataRow("Body", false)]
	[DataRow("Room:v2", false)]
	[DataRow("Race", false)]
	[DataRow("GameItem", false)]
	public void ExplicitDiscriminator_EqualIdsInOtherDomains_DoNotMatch(string type, bool expected) =>
		Assert.AreEqual(expected, PhysicalReferenceCodecs.Typed(type, "17", "Target").Any(Targets(PhysicalEntityKind.Character).Includes));

	[TestMethod]
	public void Component_BodypartOnly_UsesItsActualWoundListAndBodyFields()
	{
		const string value = "<Definition><OriginalCharacterId>17</OriginalCharacterId><OriginalBodyId>23</OriginalBodyId>" +
			"<Wounds><Wound>&#49;7</Wound></Wounds><BodyPrototypeId>17</BodyPrototypeId></Definition>";
		var refs = PhysicalReferenceCodecs.Component("Bodypart", value, _ => throw new AssertFailedException()).ToArray();
		Assert.IsTrue(refs.Any(Targets(PhysicalEntityKind.Wound).Includes));
		Assert.IsFalse(refs.Any(Targets(PhysicalEntityKind.Body).Includes));
		Assert.IsFalse(refs.Any(Targets(PhysicalEntityKind.Character).Includes));
		Assert.AreEqual(0, PhysicalReferenceCodecs.Component("Container", value, _ => throw new AssertFailedException()).Count());
	}

	[TestMethod]
	[DataRow(0, true)]
	[DataRow(1, false)]
	public void Component_LegacyFinalDeathOnly_ResolvesBodyThroughExactCanonicalOwner(int context, bool expected)
	{
		var refs = PhysicalReferenceCodecs.Component("Corpse",
			$"<Definition><OriginalCharacter>3</OriginalCharacter><RemainsContext>{context}</RemainsContext></Definition>", id => id == 3 ? 17 : null);
		Assert.AreEqual(expected, refs.Any(Targets(PhysicalEntityKind.Body).Includes));
	}

	[TestMethod]
	[DataRow("<Member character='17' instance='23' role='1'/>")]
	[DataRow("<Member id='17'/>")]
	[DataRow("<Legacy>17</Legacy>")]
	public void Group_OnlyCodedMemberForms_AreActorReferences(string member)
	{
		var refs = PhysicalReferenceCodecs.Group($"<Group><Action>17</Action><Members>{member}</Members></Group>");
		Assert.IsTrue(refs.Any(Targets(PhysicalEntityKind.Character).Includes));
	}

	[TestMethod]
	public void Variable_TagAndCollectionShape_AreRequiredForCharacterReferences()
	{
		foreach (var type in new[] { ProgVariableTypes.Number, ProgVariableTypes.Race, ProgVariableTypes.Location, ProgVariableTypes.Text })
			Assert.AreEqual(0, PhysicalReferenceCodecs.Variable(type.ToStorageString(), "<var>17</var>").Count());
		Assert.IsTrue(PhysicalReferenceCodecs.Variable(ProgVariableTypes.Character.ToStorageString(), "<var>&#49;7</var>").Any(Targets(PhysicalEntityKind.Character).Includes));
		Assert.IsTrue(PhysicalReferenceCodecs.Variable((ProgVariableTypes.Character | ProgVariableTypes.Collection).ToStorageString(), "<vars><var>17</var><var>4</var></vars>").Any(Targets(PhysicalEntityKind.Character).Includes));
		Assert.IsFalse(PhysicalReferenceCodecs.Variable((ProgVariableTypes.Character | ProgVariableTypes.Dictionary).ToStorageString(), "<vars><value><key>17</key><var>4</var></value></vars>").Any(Targets(PhysicalEntityKind.Character).Includes));
	}

	[TestMethod]
	public void RouteMotion_OnlyCharacterParticipantsCarryActorInstanceReferences()
	{
		var refs = PhysicalReferenceCodecs.RouteMotion("{\"JourneyId\":17,\"Participants\":[{\"Type\":\"Vehicle\",\"Id\":17},{\"Type\":\"Character\",\"Id\":3,\"InstanceId\":17}]}").ToArray();
		Assert.IsFalse(refs.Any(Targets(PhysicalEntityKind.Character).Includes));
		Assert.IsTrue(refs.Any(Targets(PhysicalEntityKind.CharacterInstance).Includes));
	}

	[TestMethod]
	public void UserWait_OnlyCharacterFieldIsAnActorReference()
	{
		Assert.IsTrue(PhysicalReferenceCodecs.UserInput("{\"CharacterId\":17,\"TerminalItemId\":4}").Any(Targets(PhysicalEntityKind.Character).Includes));
		Assert.IsFalse(PhysicalReferenceCodecs.UserInput("{\"CharacterId\":4,\"TerminalItemId\":17}").Any(Targets(PhysicalEntityKind.Character).Includes));
	}

	[TestMethod]
	public void LiveReference_NonSavingEffect_HoldsWithoutSerializingOrMaterializing()
	{
		var effect = new Mock<IEffect>(MockBehavior.Strict);
		effect.As<IPhysicalEntityReferenceProvider>().SetupGet(x => x.PhysicalReferences)
			.Returns([new(PhysicalEntityKind.Body, 17, "ActualBody")]);
		Assert.IsTrue(PhysicalReferenceGuard.HasLiveReference([effect.Object], Targets(PhysicalEntityKind.Body)));
		Assert.IsFalse(PhysicalReferenceGuard.HasLiveReference([effect.Object], Targets(PhysicalEntityKind.Character)));
		effect.Verify(x => x.SaveToXml(It.IsAny<Dictionary<IEffect, TimeSpan>>()), Times.Never);
	}

	private sealed class QueryCapture : IQueryExpressionInterceptor
	{
		public readonly HashSet<Type> QueriedTypes = [];
		public Expression QueryCompilationStarting(Expression queryExpression, QueryExpressionEventData eventData)
		{
			new CaptureVisitor(QueriedTypes).Visit(queryExpression);
			return queryExpression;
		}
		private sealed class CaptureVisitor(HashSet<Type> types) : ExpressionVisitor
		{
			protected override Expression VisitExtension(Expression node)
			{
				if (node is EntityQueryRootExpression root) types.Add(root.EntityType.ClrType);
				return base.VisitExtension(node);
			}
		}
	}

	private static FuturemudDatabaseContext Context(QueryCapture? capture = null)
	{
		// Each database is isolated. Only the query-shape test needs its own interceptor
		// and therefore a distinct EF service provider.
		var options = new DbContextOptionsBuilder<FuturemudDatabaseContext>()
			.UseInMemoryDatabase(Guid.NewGuid().ToString(), settings => settings.EnableNullChecks(false));
		if (capture is not null) options.AddInterceptors(capture);
		return new FuturemudDatabaseContext(options.Options);
	}

	[TestMethod]
	[DataRow("Delete", "Keep", NpcCleanupPolicy.Keep)]
	[DataRow("Delete", "Archive", NpcCleanupPolicy.Archive)]
	[DataRow("Keep", "Delete", NpcCleanupPolicy.Keep)]
	[DataRow("Archive", "Delete", NpcCleanupPolicy.Archive)]
	[DataRow("Delete", "Delete", NpcCleanupPolicy.Delete)]
	[DataRow("Delete", "unknown", NpcCleanupPolicy.Keep)]
	public void PublishedCleanup_OnlyStrengthensTheCreationRevision(string original, string current, NpcCleanupPolicy expected)
	{
		using var db = Context();
		Db.NpcTemplate Revision(int revision, string policy, RevisionStatus status) => new()
		{
			Id = 42, RevisionNumber = revision, Type = "Variable",
			Definition = $"<Definition><DeadNpcCleanup>{policy}</DeadNpcCleanup></Definition>",
			EditableItem = new Db.EditableItem { Id = revision + 5, RevisionStatus = (int)status }
		};
		db.NpcTemplates.AddRange(Revision(0, original, RevisionStatus.Revised), Revision(1, current, RevisionStatus.Current));
		db.SaveChanges();
		var policies = CharacterArchiveService.ReadDispositions(db.NpcTemplates, 1);
		Assert.AreEqual(expected, policies[(42, 0)].Effective);
		Assert.AreEqual(1, policies[(42, 0)].PublishedRevision);
		db.NpcTemplates.Add(Revision(2, "Delete", RevisionStatus.UnderDesign));
		db.SaveChanges();
		Assert.AreEqual(NpcCleanupPolicy.Keep,
			CharacterArchiveService.ReadDispositions(db.NpcTemplates, 2)[(42, 2)].Effective);
		db.NpcTemplates.Add(Revision(3, "Delete", RevisionStatus.Current));
		db.SaveChanges();
		Assert.AreEqual(NpcCleanupPolicy.Keep,
			CharacterArchiveService.ReadDispositions(db.NpcTemplates, 2).GetValueOrDefault((42, 0)).Effective);
	}

	[TestMethod]
	[DataRow("<ActiveItem sellerid='17' sellertype='Character'/>", true, false)]
	[DataRow("<ActiveItem payoutid='17' payouttype='Character'/>", true, false)]
	[DataRow("<ActiveItem><Bid bidder='17'/></ActiveItem>", true, false)]
	[DataRow("<Unclaimed><ActiveItem/><Bid bidder='17'/></Unclaimed>", true, false)]
	[DataRow("<Unclaimed><ActiveItem character='17'/></Unclaimed>", true, false)]
	[DataRow("<Refund character='17'/>", true, false)]
	[DataRow("<Refund character='17' amount='1.50'/>", true, false)]
	[DataRow("<Refund character='17' amount='0.00'/>", false, true)]
	[DataRow("<SellerPayment targetid='17' targettype='Character'/>", true, false)]
	[DataRow("<SellerPayment targetid='17' targettype='Clan'/>", false, false)]
	[DataRow("<Result soldto='17'/>", false, true)]
	[DataRow("<Result sellerid='17' sellertype='Character'/>", false, true)]
	[DataRow("<Result sellerid='17' sellertype='Clan' soldto='117'/>", false, false)]
	public void OrdinaryNpc_AuctionsSeparateLiveClaimsFromTradingHistory(string xml, bool hold, bool history)
	{
		var claims = CharacterArchiveService.AuctionClaims(XElement.Parse($"<Definition>{xml}</Definition>"), 17);
		Assert.AreEqual(hold, claims.Hold is not null);
		Assert.AreEqual(history, claims.History);
	}

	[TestMethod]
	public void OrdinaryNpc_LoanSuccessorsAndSellerSharesRespectCustodyAndSettlement()
	{
		using var db = Context();
		var loan = new Db.LendingContract
		{
			Id = 1, BorrowerId = 4, Status = "Offered",
			Definition = """{"Kind":"Mortgage","SuccessorId":17,"SellerShares":[{"OwnerId":18,"OwnerType":"Character"},{"OwnerId":19,"OwnerType":"Clan"}],"ApprovedBy":20}"""
		};
		db.LendingContracts.Add(loan);
		db.SaveChanges();
		Assert.IsNotNull(CharacterArchiveService.OrdinaryClaims(db, 4).Hold);
		Assert.IsNotNull(CharacterArchiveService.OrdinaryClaims(db, 17).Hold);
		Assert.IsNotNull(CharacterArchiveService.OrdinaryClaims(db, 18).Hold);
		Assert.AreEqual(((string?)null, false), CharacterArchiveService.OrdinaryClaims(db, 19));
		Assert.AreEqual(((string?)null, true), CharacterArchiveService.OrdinaryClaims(db, 20));
		loan.Status = "Active";
		db.SaveChanges();
		Assert.IsNotNull(CharacterArchiveService.OrdinaryClaims(db, 4).Hold);
		Assert.IsNotNull(CharacterArchiveService.OrdinaryClaims(db, 17).Hold);
		Assert.AreEqual(((string?)null, true), CharacterArchiveService.OrdinaryClaims(db, 18));
		loan.Status = "Closed";
		loan.SecurityKey = "Item:1";
		db.SaveChanges();
		Assert.IsNotNull(CharacterArchiveService.OrdinaryClaims(db, 17).Hold);
		loan.SecurityKey = null;
		db.SaveChanges();
		Assert.AreEqual(((string?)null, true), CharacterArchiveService.OrdinaryClaims(db, 17));
		loan.Definition = "null";
		db.SaveChanges();
		Assert.IsNotNull(CharacterArchiveService.OrdinaryClaims(db, 4).Hold);
	}

	[TestMethod]
	public void OrdinaryNpc_OnlyUnsettledPayRequiresThePhysicalCharacter()
	{
		using var db = Context();
		var payroll = new Db.EmploymentPayableRecord
		{
			Id = 1, EmployeeId = 17, Status = (int)EmploymentPayableStatus.ReadyToClaim
		};
		var project = new Db.ProjectPayable { Id = 1, CharacterId = 18, ProjectOwnerCharacterId = 19 };
		db.EmploymentPayables.Add(payroll);
		db.ProjectPayables.Add(project);
		db.SaveChanges();
		foreach (var id in new[] { 17, 18, 19 }) Assert.IsNotNull(CharacterArchiveService.OrdinaryClaims(db, id).Hold);
		project.ClaimedAt = DateTime.UtcNow;
		foreach (var status in new[] { EmploymentPayableStatus.Claimed, EmploymentPayableStatus.Settled, EmploymentPayableStatus.Waived })
		{
			payroll.Status = (int)status;
			db.SaveChanges();
			foreach (var id in new[] { 17, 18, 19 })
				Assert.AreEqual(((string?)null, true), CharacterArchiveService.OrdinaryClaims(db, id));
		}
	}

	[TestMethod]
	public void OrdinaryNpc_ActiveTenantAndUnreturnedBondRequireTheCharacter()
	{
		using var db = Context();
		var lease = new Db.PropertyLease
		{
			Id = 1, LeaseholderReference = "17|Character", BondReturned = false,
			TenantInfo = "<Tenants><Tenant id='18' type='Character'/><Tenant id='19' type='Clan'/></Tenants>"
		};
		db.PropertyLeases.Add(lease);
		var property = new Db.Property { Id = 1, LeaseId = 1 };
		db.Properties.Add(property);
		db.SaveChanges();
		Assert.IsNotNull(CharacterArchiveService.OrdinaryClaims(db, 18).Hold);
		Assert.AreEqual(((string?)null, false), CharacterArchiveService.OrdinaryClaims(db, 19));
		property.LeaseId = null;
		db.SaveChanges();
		Assert.IsNotNull(CharacterArchiveService.OrdinaryClaims(db, 17).Hold);
		Assert.AreEqual(((string?)null, true), CharacterArchiveService.OrdinaryClaims(db, 18));
		lease.BondReturned = true;
		db.SaveChanges();
		Assert.AreEqual(((string?)null, true), CharacterArchiveService.OrdinaryClaims(db, 17));
	}

	[TestMethod]
	public void OrdinaryNpc_VehicleOccupantsAndMovementRecordsCanDependOnAnInstanceAlone()
	{
		using var db = Context();
		db.VehicleOccupancies.Add(new Db.VehicleOccupancy { Id = 1, CharacterId = 7, CharacterInstanceId = 17 });
		db.ActiveRouteMotions.Add(new Db.ActiveRouteMotion { Id = 1, MoverId = 33, MoverType = 0 });
		db.SaveChanges();
		Assert.IsTrue(CharacterArchiveService.HasInstanceClaims(db, 4, [17]));
		Assert.IsTrue(CharacterArchiveService.HasInstanceClaims(db, 4, [33]));
		Assert.IsTrue(CharacterArchiveService.HasInstanceClaims(db, 33, []));
		Assert.IsFalse(CharacterArchiveService.HasInstanceClaims(db, 4, [5]));
	}

	[TestMethod]
	public void PersistedGuard_StaticDefinitionTables_AreNeverQueried()
	{
		var capture = new QueryCapture();
		using var context = Context(capture);
		Assert.IsTrue(PhysicalReferenceGuard.PersistedReferencesAreClear(context, Targets(PhysicalEntityKind.Character), [], [], [], null, out var diagnostic), diagnostic);
		Assert.IsFalse(capture.QueriedTypes.Contains(typeof(Db.ArtificialIntelligence)));
		Assert.IsFalse(capture.QueriedTypes.Contains(typeof(Db.ArmourType)));
		Assert.IsFalse(capture.QueriedTypes.Contains(typeof(Db.AgricultureOperation)));
		Assert.IsFalse(capture.QueriedTypes.Contains(typeof(Db.AutobuilderAreaTemplate)));
		Assert.IsFalse(capture.QueriedTypes.Contains(typeof(Db.AutobuilderRoomTemplate)));
		Assert.IsTrue(capture.QueriedTypes.Contains(typeof(Db.Character)));
	}

	[TestMethod]
	public void PersistedGuard_ComponentDiscriminatorAndRevision_SelectOnlyRealRemains()
	{
		using var context = Context();
		context.GameItemComponentProtos.Add(new() { Id = 1, RevisionNumber = 1, Type = "Container", Name = "container", Definition = "<Definition/>", Description = "" });
		context.GameItemComponentProtos.Add(new() { Id = 1, RevisionNumber = 2, Type = "Bodypart", Name = "part", Definition = "<Definition/>", Description = "" });
		context.GameItemComponents.Add(new() { Id = 3, GameItemComponentProtoId = 1, GameItemComponentProtoRevision = 1, GameItemId = 6, Definition = "<Definition><OriginalBodyId>17</OriginalBodyId></Definition>" });
		context.GameItemComponents.Add(new() { Id = 4, GameItemComponentProtoId = 1, GameItemComponentProtoRevision = 2, GameItemId = 7, Definition = "<Definition><OriginalBodyId>17</OriginalBodyId></Definition>" });
		context.SaveChanges();
		Assert.AreEqual(4L, PhysicalReferenceGuard.RemainsComponents(context).Single().Id);
		Assert.IsFalse(PhysicalReferenceGuard.PersistedReferencesAreClear(context, Targets(PhysicalEntityKind.Body), [], [], [], null, out var diagnostic));
		StringAssert.Contains(diagnostic, "GameItemComponent 4");
		StringAssert.Contains(diagnostic, "Bodypart/OriginalBodyId");
		Assert.IsTrue(PhysicalReferenceGuard.PersistedReferencesAreClear(context, Targets(PhysicalEntityKind.Body), [], [], [], 7, out diagnostic), diagnostic);
	}

	[TestMethod]
	[DataRow("TopicalCream", "CreatorId", PhysicalEntityKind.Character)]
	[DataRow("ArmageddonEmberSeed", "CreatorInstanceId", PhysicalEntityKind.CharacterInstance)]
	public void PersistedGuard_ProtectsBoundConsumableCreator(string type, string attribute, PhysicalEntityKind kind)
	{
		using var context = Context();
		context.GameItemComponentProtos.Add(new() { Id = 1, RevisionNumber = 2, Type = type, Name = "binding", Definition = "<Definition/>", Description = "" });
		context.GameItemComponents.Add(new() { Id = 4, GameItemComponentProtoId = 1, GameItemComponentProtoRevision = 2, GameItemId = 7, Definition = $"<Definition {attribute}='17'/>" });
		context.SaveChanges();
		Assert.IsFalse(PhysicalReferenceGuard.RemainsComponents(context).Any());
		Assert.IsFalse(PhysicalReferenceGuard.PersistedReferencesAreClear(context, Targets(kind), [], [], [], null, out var diagnostic));
		StringAssert.Contains(diagnostic, $"{type}/@{attribute}");
		Assert.IsTrue(PhysicalReferenceGuard.PersistedReferencesAreClear(context, Targets(kind, 19), [], [], [], null, out diagnostic), diagnostic);
	}

	[TestMethod]
	[DataRow("117 23", null, false)]
	[DataRow("3 17 23", null, true)]
	[DataRow("", "<Witnesses><Witness kind='Character' source='17'/></Witnesses>", true)]
	[DataRow("", "<Witnesses><Witness kind='Virtual' source='17'/></Witnesses>", false)]
	[DataRow("", "<Witnesses><Witness kind='Character' source='4' location='17'/></Witnesses>", false)]
	[DataRow("", "<Witnesses><Witness source='17'", true)]
	public void NpcCleanup_CrimeWitnessHistoryDistinguishesCharacters(string witnesses, string? memory, bool expected)
	{
		using var context = Context();
		context.Crimes.Add(new() { Id = 4, WitnessIds = witnesses, WitnessMemory = memory });
		context.SaveChanges();
		Assert.AreEqual(expected, CharacterArchiveService.HasWitnessHistory(context, 17));
	}

	[TestMethod]
	public void PersistedGuard_UnloadedOtherActorEffect_ReportsExactSourceAndField()
	{
		using var context = Context();
		context.Characters.Add(new() { Id = 23, EffectData = Effect("BodyBackup", "<BackupBodyId>17</BackupBodyId>"), Name = "other" });
		context.SaveChanges();
		Assert.IsFalse(PhysicalReferenceGuard.PersistedReferencesAreClear(context, Targets(PhysicalEntityKind.Body), [], [], [], null, out var diagnostic));
		StringAssert.Contains(diagnostic, "Character.EffectData 23");
		StringAssert.Contains(diagnostic, "BodyBackup/BackupBodyId");
	}
	[TestMethod]
	[DataRow("AstralProjection", "ProjectionBodyId")]
	[DataRow("MagicalCopy", "CopyBodyId")]
	[DataRow("PhysicalClone", "CloneBodyId")]
	[DataRow("PossessedBody", "ShellBodyId")]
	[DataRow("PossessedCorpse", "OriginalBodyId")]
	[DataRow("AnimatedCorpse", "OriginalBodyId")]
	[DataRow("ScriptedAi", "BodyId")]
	public void InstanceMetadata_DeclaredKinds_KeepStaticAndSourceProvenanceSeparate(string type, string bodyField)
	{
		var refs = PhysicalReferenceCodecs.Effects($"<Effects><{type} AnchorCharacterId='3' AnchorInstanceId='4' {bodyField}='17' PlaneId='17' SourceSpellId='17' SourceTargetCharacterId='5' SourceTargetInstanceId='6'/></Effects>", instanceMetadata: true).ToArray();
		Assert.IsTrue(refs.Any(Targets(PhysicalEntityKind.Body).Includes));
		Assert.IsFalse(refs.Any(Targets(PhysicalEntityKind.Character).Includes));
		Assert.IsFalse(refs.Any(Targets(PhysicalEntityKind.CharacterInstance).Includes));
	}

	[TestMethod]
	[DataRow("SpellCorpsePossession")]
	[DataRow("SpellAnimatedCorpse")]
	[DataRow("SpellDeadSpeak")]
	public void CorpseEffects_ActualAnimatedIdentityPair_RetainsPhysicalInstance(string type)
	{
		var refs = PhysicalReferenceCodecs.Effects(Effect(type, "<AnchorCharacterId>3</AnchorCharacterId><OriginalCharacterId>17</OriginalCharacterId><AnimatedInstanceId>23</AnimatedInstanceId><OriginalBodyId>4</OriginalBodyId>")).ToArray();
		Assert.IsTrue(refs.Any(Targets(PhysicalEntityKind.Character).Includes));
		Assert.IsTrue(refs.Any(Targets(PhysicalEntityKind.CharacterInstance, 23).Includes));
		Assert.IsFalse(refs.Any(Targets(PhysicalEntityKind.Body).Includes));
	}

	[TestMethod]
	public void PossessedSource_DeathAndQuitRelationship_RetainsBothTypedIds()
	{
		var refs = PhysicalReferenceCodecs.Effects(Effect("SpellPossessedBody", "<AnchorCharacterId>3</AnchorCharacterId><SourceTargetCharacterId>17</SourceTargetCharacterId><SourceTargetInstanceId>23</SourceTargetInstanceId><ShellBodyId>4</ShellBodyId>")).ToArray();
		Assert.IsTrue(refs.Any(Targets(PhysicalEntityKind.Character).Includes));
		Assert.IsTrue(refs.Any(Targets(PhysicalEntityKind.CharacterInstance, 23).Includes));
		Assert.IsFalse(refs.Any(Targets(PhysicalEntityKind.Body).Includes));
		var metadata = PhysicalReferenceCodecs.Effects("<Effects><PossessedBody AnchorCharacterId='3' AnchorInstanceId='4' ShellBodyId='5' SourceTargetCharacterId='17' SourceTargetInstanceId='23'/></Effects>", instanceMetadata: true).ToArray();
		Assert.IsTrue(metadata.Any(Targets(PhysicalEntityKind.Character).Includes));
		Assert.IsTrue(metadata.Any(Targets(PhysicalEntityKind.CharacterInstance, 23).Includes));
		var live = new SpellPossessedBodyEffect(Mock.Of<ICharacter>(), Mock.Of<IMagicSpellEffectParent>(), "shell",
			3, 4, 5, 6, 17, 23, 17, CharacterInstancePersistencePolicy.DespawnOnReboot, "", "", "", "", "");
		Assert.IsFalse(live.SavingEffect);
		Assert.IsTrue(PhysicalReferenceGuard.HasLiveReference([live], Targets(PhysicalEntityKind.Character)));
		Assert.IsTrue(PhysicalReferenceGuard.HasLiveReference([live], Targets(PhysicalEntityKind.CharacterInstance, 23)));
		Assert.IsFalse(PhysicalReferenceGuard.HasLiveReference([live], Targets(PhysicalEntityKind.Body)));
		var unrelated = new SpellPossessedBodyEffect(Mock.Of<ICharacter>(), Mock.Of<IMagicSpellEffectParent>(), "shell",
			3, 4, 5, 6, 7, 8, 17, CharacterInstancePersistencePolicy.DespawnOnReboot, "", "", "", "", "");
		Assert.IsFalse(PhysicalReferenceGuard.HasLiveReference([unrelated], Targets(PhysicalEntityKind.Character)));
	}

	[TestMethod]
	public void Illusion_TargetAudienceIsAnIdentitySelector_AndDoesNotResolvePhysicalActor()
	{
		var refs = PhysicalReferenceCodecs.Effects(Effect("SpellPhantomIllusion", "<CasterId>3</CasterId><TargetId>17</TargetId>"));
		Assert.IsFalse(refs.Any(Targets(PhysicalEntityKind.Character).Includes));
	}

	[TestMethod]
	public void LivePeer_ConcreteNonSavingBinding_ReportsCharacterInstanceAndBodyWithoutCallbacks()
	{
		var peer = new Mock<ICharacter>();
		peer.SetupGet(x => x.Id).Returns(17);
		peer.SetupGet(x => x.InstanceId).Returns(23);
		peer.SetupGet(x => x.Body).Returns(Mock.Of<IBody>(x => x.Id == 29));
		var effect = new BeingBound(Mock.Of<ICharacter>()) { Binder = peer.Object };
		Assert.IsFalse(effect.SavingEffect);
		Assert.IsTrue(PhysicalReferenceGuard.HasLiveReference([effect], Targets(PhysicalEntityKind.Character)));
		Assert.IsTrue(PhysicalReferenceGuard.HasLiveReference([effect], Targets(PhysicalEntityKind.CharacterInstance, 23)));
		Assert.IsTrue(PhysicalReferenceGuard.HasLiveReference([effect], Targets(PhysicalEntityKind.Body, 29)));
	}

	[TestMethod]
	public void PersistedVariable_OnlyDeclaredCharacterValuesAreRead_AndDefaultsKeepTheirDeclaredType()
	{
		using var context = Context();
		var ownerType = ProgVariableTypes.Character.ToStorageString();
		context.VariableValues.Add(new() { ReferenceTypeDefinition = ownerType, ReferenceId = 17, ReferenceProperty = "text",
			ValueTypeDefinition = ProgVariableTypes.Text.ToStorageString(), ValueDefinition = new string('1', 1048577) });
		Assert.IsTrue(PhysicalReferenceGuard.PersistedReferencesAreClear(context, Targets(PhysicalEntityKind.Character), [], [], [], null, out var diagnostic), diagnostic);
		context.SaveChanges();
		Assert.IsTrue(PhysicalReferenceGuard.PersistedReferencesAreClear(context, Targets(PhysicalEntityKind.Character), [], [], [], null, out diagnostic), diagnostic);
		context.VariableDefinitions.Add(new() { OwnerTypeDefinition = ownerType, Property = "actor", ContainedTypeDefinition = ownerType });
		context.VariableDefaults.Add(new() { OwnerTypeDefinition = ownerType, Property = "actor", DefaultValue = "<var>17</var>" });
		context.SaveChanges();
		Assert.IsFalse(PhysicalReferenceGuard.PersistedReferencesAreClear(context, Targets(PhysicalEntityKind.Character), [], [], [], null, out diagnostic));
		StringAssert.Contains(diagnostic, "VariableDefault.DefaultValue");
	}

	[TestMethod]
	[DataRow(true)]
	[DataRow(false)]
	public void DeletedPrincipal_ActualIncomingForeignKey_HoldsUntilTheDependentIsInTheDeletionSet(bool instance)
	{
		using var context = Context();
		object principal;
		object dependent;
		if (instance)
		{
			principal = new Db.CharacterInstance { Id = 17 };
			dependent = new Db.CharacterInstance { Id = 23, AnchorInstanceId = 17 };
		}
		else
		{
			principal = new Db.Wound { Id = 17 };
			dependent = new Db.Infection { Id = 23, WoundId = 17 };
		}
		context.Add(principal); context.Add(dependent); context.SaveChanges();
		var method = typeof(CharacterArchiveService).GetMethod("DeletedPrincipalReferencesAreClear", BindingFlags.NonPublic | BindingFlags.Static)!;
		var removed = new HashSet<object> { principal };
		object?[] args = [context, removed, null];
		Assert.AreEqual(false, method.Invoke(null, args));
		StringAssert.Contains((string)args[2]!, instance ? "AnchorInstanceId" : "WoundId");
		removed.Add(dependent);
		Assert.AreEqual(true, method.Invoke(null, args));
	}

	[TestMethod]
	public void CompactableState_CannotBelongToAnotherPhysicalOwner()
	{
		Assert.IsTrue(CharacterArchiveService.HasForeignPhysicalOwner(new Db.PerceiverMerit { BodyId = 3, GameItemId = 4 }, 2, 3));
		Assert.IsTrue(CharacterArchiveService.HasForeignPhysicalOwner(new Db.HooksPerceivable { CharacterId = 2, RoomId = 3 }, 2, 3));
		Assert.IsTrue(CharacterArchiveService.HasForeignPhysicalOwner(new Db.Wound { BodyId = 3, VehicleId = 4 }, 2, 3));
		Assert.IsTrue(CharacterArchiveService.HasForeignPhysicalOwner(new Db.CharacterBody { BodyId = 3, CharacterId = 4 }, 2, 3));
		Assert.IsFalse(CharacterArchiveService.HasForeignPhysicalOwner(new Db.Wound { BodyId = 3, ActorOriginId = 4 }, 2, 3));
		Assert.IsFalse(CharacterArchiveService.HasForeignPhysicalOwner(new Db.HooksPerceivable { CharacterId = 2 }, 2, 3));
	}

	[TestMethod]
	public void DeletedPrincipal_BatchedWoundsCheckAllIdsAndPermitOnlyRemovedDependants()
	{
		using var context = Context();
		var wounds = Enumerable.Range(1, 256).Select(id => new Db.Wound { Id = id }).ToList();
		var retained = new Db.Infection { Id = 257, WoundId = 256 };
		context.AddRange(wounds);
		context.AddRange(new Db.Infection { Id = 258, WoundId = null }, retained);
		context.SaveChanges();
		var removed = wounds.Cast<object>().ToHashSet();
		Assert.IsFalse(CharacterArchiveService.DeletedPrincipalReferencesAreClear(context, removed, out var reason));
		StringAssert.Contains(reason, "WoundId retains Wound 256.");
		removed.Add(retained);
		Assert.IsTrue(CharacterArchiveService.DeletedPrincipalReferencesAreClear(context, removed, out _));
	}

	[TestMethod]
	public void BorrowedCorpse_UsesExactVersionedCodecAndClaims_IncludingEncodedIdentity()
	{
		using var context = Context();
		var now = DateTime.UtcNow;
		var id = Guid.NewGuid();
		context.MagicSpellLifecycles.Add(new() { Id = id, SpellId = 3, Grade = 1, CreatorId = 4, Family = "borrow",
			Mode = (int)SpellLifecycleMode.TemporaryCleanup, State = (int)SpellLifecycleState.Active, Version = 1,
			CreatedUtc = now, UpdatedUtc = now, DeadlineUtc = now.AddMinutes(1),
			Provenance = "<CorpseAnimation version='1' corpse='&#49;7' owner='4' body='6' cell='8' layer='0'><Source>corpse 23</Source></CorpseAnimation>",
			Entities = [new() { LifecycleId = id, Kind = (int)SpellOwnedEntityKind.CharacterInstance, Role = (int)SpellOwnedEntityRole.CreatedEntity, EntityId = 23 }] });
		context.SaveChanges();
		var method = typeof(SpellOwnedCorpseAnimationService).GetMethod("HasUnfinishedBorrow", BindingFlags.NonPublic | BindingFlags.Static)!;
		Assert.AreEqual(true, method.Invoke(null, [context, 17L]));
		Assert.AreEqual(false, method.Invoke(null, [context, 23L]));
	}

}
