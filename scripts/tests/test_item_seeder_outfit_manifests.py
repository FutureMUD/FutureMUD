"""Source fidelity and conventional-default regressions for the historical exporter."""
import importlib.util
import io
from pathlib import Path
import sys
import tempfile
import unittest
from unittest.mock import patch

SCRIPT = Path(__file__).resolve().parents[1] / "generate-item-seeder-outfit-manifests.py"
SPEC = importlib.util.spec_from_file_location("outfit_generator", SCRIPT)
generator = importlib.util.module_from_spec(SPEC)
sys.modules[SPEC.name] = generator
SPEC.loader.exec_module(generator)


class HistoricalOutfitSourceTests(unittest.TestCase):
	def fixture(self, full='"A complete robe, with a (folded) hem."'):
		return ('new("medieval_test", "robe", "a robe", null, ' + full +
			', SizeCategory.Normal, ItemQuality.Standard, 300, 2.5m, true, false, '
			'"linen", ["Clothing", "Religious"], ["Holdable", "Variable_Colour"], null, null, null, null)')

	def read_fixture(self, text):
		with tempfile.TemporaryDirectory() as directory:
			path = Path(directory) / "source.cs"
			path.write_text(text, encoding="utf-8-sig")
			return generator.extract_create_item_calls(path, "new", preserve_authored=True)

	def test_complete_normal_and_verbatim_literals_are_preserved(self):
		for literal, expected in [
			('"A complete robe, with a (folded) hem."', 'A complete robe, with a (folded) hem.'),
			(r'"A \"fold\", a slash \\, and (stitches)."', 'A "fold", a slash \\, and (stitches).'),
			('@"A ""fold"", a slash \\, and (stitches)."', 'A "fold", a slash \\, and (stitches).'),
		]:
			with self.subTest(literal=literal):
				item = self.read_fixture(self.fixture(literal))["medieval_test"]
				self.assertEqual(expected, item.full_description)
				self.assertTrue(item.use_authored_full_description)
				self.assertEqual(("Holdable", "Variable_Colour"), item.components)
				self.assertEqual("2.5", item.cost)

	def test_duplicate_and_unterminated_sources_fail(self):
		with self.assertRaisesRegex(ValueError, "duplicate item source medieval_test"):
			self.read_fixture(self.fixture() + ",\n" + self.fixture())
		with self.assertRaisesRegex(ValueError, r"source.cs:2: unterminated new call"):
			self.read_fixture("\n" + self.fixture()[:-1])

	def test_shared_records_are_the_exact_medieval_first_definitions(self):
		shared = self.read_fixture(self.fixture())
		with patch.object(generator, "extract_create_item_calls", side_effect=[{}, shared]):
			merged = generator.medieval_first_definition_items()
		self.assertEqual(shared, merged)
		rendered = "\n".join(generator.render_item_array("Example", list(merged.values())))
		self.assertIn(generator.cs(shared["medieval_test"].full_description), rendered)
		with patch.object(generator, "extract_create_item_calls", return_value=shared):
			with self.assertRaisesRegex(ValueError, "Duplicate direct/shared Medieval item source"):
				generator.medieval_first_definition_items()

	def test_legacy_export_refuses_to_overwrite_a_selection_view(self):
		with tempfile.TemporaryDirectory() as directory:
			view = Path(directory) / "View.cs"
			view.write_text("// compiled selection view", encoding="utf-8")
			for args in ([], ["--check"]):
				with self.subTest(args=args), patch.object(generator, "OUTPUT", view), \
					patch.object(sys, "argv", ["generator", *args]), patch("sys.stdout", new=io.StringIO()), \
					patch.object(generator, "generate", return_value="legacy arrays") as generate:
					self.assertEqual(1, generator.main())
					generate.assert_not_called()
					self.assertEqual("// compiled selection view", view.read_text(encoding="utf-8"))

	@patch.dict(generator.HISTORICAL_OUTFIT_COLOUR_DEFAULTS, {"example_wrap": "colour=white"})
	def test_explicit_entry_choices_override_conventions_without_mutating_source(self):
		default = generator.OutfitManifestItem("example_wrap")
		override = generator.OutfitManifestItem("example_wrap", load_arguments="colour=blue")
		unrelated = generator.OutfitManifestItem("unrelated", load_arguments="colour=green")
		outfit = generator.Outfit("example", "Example", "Example ensemble", (default, override, unrelated))
		rendered = "\n".join(generator.render_manifest_array("Example", [outfit]))
		for choice in ("colour=white", "colour=blue", "colour=green"):
			self.assertIn(f'LoadArguments = "{choice}"', rendered)
		self.assertEqual("", default.load_arguments)
		self.assertEqual("colour=blue", override.load_arguments)

	def override_row(self, key="renaissance_institution_academic_robe"):
		return [f"`{key}`", "a $colour sample", "`robe`", "`linen`", "`Normal`/`Good`",
			"150g/2m", "`Wear_Robe`, `Variable_Colour`", "`Clothing`", "Full description: A $colour test garment."]

	def test_institutional_admissions_use_the_complete_authored_override(self):
		key = "renaissance_institution_academic_robe"
		with patch.object(generator, "renaissance_item_overrides", return_value={key: self.override_row(key)}):
			item = generator.renaissance_admission_items()[key]
		self.assertEqual("A $colour test garment.", item.full_description)
		self.assertEqual(("Wear_Robe", "Variable_Colour"), item.components)
		rendered = "\n".join(generator.render_item_array("Example", [item]))
		self.assertIn(generator.cs(item.full_description), rendered)

	@patch.dict(generator.HISTORICAL_OUTFIT_COLOUR_DEFAULTS, {"renaissance_sample": "colour=white"})
	def test_generic_override_keeps_colour_choice_out_of_the_prototype(self):
		item = generator.item_from_9_cell_row(self.override_row("renaissance_sample"))
		self.assertTrue(item.skinnable)
		self.assertIn("Variable_Colour", item.components)
		rendered = "\n".join(generator.render_item_array("Example", [item]))
		self.assertIn(generator.cs("A $colour test garment."), rendered)
		self.assertNotIn("colour=white", rendered)
		outfit = generator.Outfit("sample", "Sample", "Example", (generator.OutfitManifestItem(item.stable_reference),))
		self.assertIn("colour=white", "\n".join(generator.render_manifest_array("Example", [outfit])))

	def test_conflicting_institutional_overrides_fail_with_source_location(self):
		row = self.override_row()
		original = "| " + " | ".join(row) + " |"
		conflicting = original.replace("150g", "250g")
		self.assertNotEqual(original, conflicting)
		with tempfile.TemporaryDirectory() as directory:
			path = Path(directory) / "overrides.md"
			path.write_text(original + "\n" + conflicting, encoding="utf-8")
			with patch.object(generator, "RENAISSANCE_DOCS", (path,)):
				with self.assertRaisesRegex(ValueError, r"overrides.md:2: Conflicting Renaissance stock overrides"):
					generator.renaissance_item_overrides()

	def test_skin_preserves_authored_variable_prose_and_unset_quality(self):
		with tempfile.TemporaryDirectory() as directory:
			path = Path(directory) / "skin.md"
			path.write_text("""## Seeded presentation skins
### sample
- Base prototype: sample_robe
- Override noun: robe
- Override short description: a $colour robe
- Override full description: The robe is $colour.
- Override quality: null
""", encoding="utf-8")
			skin, = generator.parse_documented_skins(path)
		self.assertEqual("null", skin.quality)
		self.assertIn("$colour", skin.short_description)
		self.assertIn("$colour", skin.full_description)
		rendered = "\n".join(generator.render_skin_array("Example", [skin]))
		self.assertIn(generator.cs(skin.full_description) + ", null)", rendered)
		self.assertNotIn("ItemQuality.null", rendered)

	@patch.dict(generator.HISTORICAL_OUTFIT_ENTRY_COLOUR_DEFAULTS, {("judicial", "sample_robe"): "colour=black"})
	def test_outfit_specific_default_precedence_does_not_leak_to_other_outfits(self):
		key = "sample_robe"
		default = generator.OutfitManifestItem(key)
		judicial = generator.Outfit("judicial", "Judicial", "Example", (default,))
		rendered = "\n".join(generator.render_manifest_array("Example", [judicial]))
		self.assertIn('LoadArguments = "colour=black"', rendered)
		other = generator.replace(judicial, key="other_outfit")
		self.assertNotIn("LoadArguments", "\n".join(generator.render_manifest_array("Example", [other])))
		explicit = generator.replace(judicial, items=(generator.replace(default, load_arguments="colour=blue"),))
		rendered = "\n".join(generator.render_manifest_array("Example", [explicit]))
		self.assertIn('LoadArguments = "colour=blue"', rendered)
		self.assertNotIn("colour=black", rendered)
		self.assertEqual("", default.load_arguments)


if __name__ == "__main__":
	unittest.main()
