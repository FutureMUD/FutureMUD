# Seeded material properties

The Database Seeder defines stock substances where each package creates them. Substance names and material aliases use lowercase. Tag labels retain Title Case. A liquid can count as another liquid, leave a solid residue, and have tags of its own. These relationships serve different consumers.

## Properties that affect play

| Stock field | How the engine uses it | Basis for the review |
| --- | --- | --- |
| Solid absorbency | Sets internal liquid capacity from dry mass. The item also retains a size-dependent film. | Litres per kilogram for wet cloth or porous stock. Dense metals and glass have zero uptake. Capillary retention can give a synthetic fabric substantial capacity even when its fibre absorbs little water. |
| Density | Determines the mass of liquid carried, enters buoyancy comparisons, and acts as a hardness proxy in physical combat. | Stored in kg/m³. Solid creation helpers take relative density and convert it once. Solids, liquids and gases use the same stored scale. A litre of fresh water weighs about a kilogram. |
| Impact and shear yield | Stock armour expressions divide these values by calibrated reference strengths. | Preserve the existing combat scale. Comparing two materials by density can give counterintuitive hardness rankings, especially for a dense soft metal. |
| Conductivity | Armour formulas receive the material's thermal and electrical conductivity as variables. | Thermal conductivity is in W/(m·K) and electrical conductivity is in S/m. The reciprocal of resistivity supplies the latter. Composition, moisture, temperature and direction matter for an individual specimen. |
| Hydration, alcohol and satiation | Drinking supplies water and alcohol by volume and applies separate hours of hunger and thirst relief. | Oils supply no hydration. Ordinary unsweetened tea and coffee supply water with negligible food satiation. Satiation hours are gameplay estimates. |
| Composition and relationships | Breathable and counts-as relationships select valid media. Gas oxidation participates in fire behaviour. Solvents and residues govern cleaning and deposits. | Gas density alone does not determine breathability. Tags classify materials for queries, crafting, agriculture and exposure families. |
| Heat and phase data | The environmental exposure system uses damage thresholds and authored reactions. The fluid model carries relative enthalpy into drying. | Specific heat, phase points and descriptive data can be useful to builders. A melting point alone does not implement a phase transition. |

The item and body implementations calculate capacities, and exposure transport allocates finite volumes across bare skin, clothing and runoff. The mixture code converts retained volume to carried mass and evaluates ingested liquids. [Item capacity](../../MudSharpCore/GameItems/GameItem.cs) · [Bodypart capacity](../../MudSharpCore/Body/Implementations/Body.cs) · [Exposure transport](../../MudSharpCore/Form/Material/ExposureTransport.cs) · [Liquid mixture](../../FutureMUDLibrary/Form/Material/LiquidMixture.cs)

Weapon impacts compare density as a hardness proxy. Armour formulas receive the material's impact, shear and conductivity values. Burning items check the surrounding gas's oxidation factor. [Weapon impacts](../../MudSharpCore/Combat/Moves/WeaponAttackMove.cs) · [Armour expressions](../../MudSharpCore/Combat/ArmourType.cs) · [Atmospheric oxidation](../../MudSharpCore/Effects/Concrete/OnFire.cs)

## Choosing values

Cotton, wool, silk, paper, finished hides, fired clay and sponge have different capillary structures. Absorbency represents additional liquid held by a wetted item, so the relevant denominator is its **dry** mass. Two measured cotton weaves, for example, held about 1.2 and 2.6 g of water per gram of fabric. The cotton default of 1.5 L/kg falls between them. The reference study reports cloth construction alongside uptake. For wood, short wetting of a finished item generally fills only part of the pore volume available under prolonged waterlogging. The seeded fabric, wood and fantasy-hide values are representative estimates. [Fabric measurements, table 1](https://pmc.ncbi.nlm.nih.gov/articles/PMC6124134/) · [USDA Wood Handbook, moisture relations](https://www.fpl.fs.usda.gov/documnts/fplgtr/fplgtr113/ch03.pdf)

The following capacities are for one Normal item weighing 200 g dry, with the default 10 mL surface film. Multiply capacity by the number of units in a stack. The stack carries the mass of the liquid it actually retained. For example, ten cotton items can hold 3.1 L in total. If they retain a 500 mL spill of water, their combined weight rises by 500 g.

| Material | Internal uptake (L/kg) | Internal capacity | Total including film |
| --- | ---: | ---: | ---: |
| glass or copper | 0 | 0 mL | 10 mL |
| porcelain | 0.002 | 0.4 mL | 10.4 mL |
| denim | 0.85 | 170 mL | 180 mL |
| wool | 1.2 | 240 mL | 250 mL |
| cotton | 1.5 | 300 mL | 310 mL |
| microfiber | 3 | 600 mL | 610 mL |
| sponge | 8 | 1,600 mL | 1,610 mL |

Mineral values represent the mineral specimen, while loose aggregate, foam and manufactured boards use representative bulk stock. For example, galena is around 7,580 kg/m³ and halite around 2,170 kg/m³. Metal transport properties refer to room-temperature material where feasible. Annealed copper conducts at about 58 MS/m, and brass and bronze vary considerably with composition. Tissue and bone values represent typical biological materials. Unspecified mixtures, alloys and supernatural substances use estimates from their closest stock analogue. [Galena](https://handbookofmineralogy.org/pdfs/galena.pdf) · [Halite](https://handbookofmineralogy.org/pdfs/halite.pdf) · [Copper Development Association](https://www.copper.org/publications/pub_list/pdf/a1360.pdf) · [IT’IS tissue properties](https://itis.swiss/virtual-population/tissue-properties/database)

Common gas densities describe the pure gas near standard pressure. Air mixtures use representative values for their described conditions. The gas table uses approximate room-temperature transport properties for helium, nitrogen, oxygen, carbon dioxide and the noble gases. Viscosity is kinematic viscosity in cSt. [NIST gas thermal conductivities](https://tsapps.nist.gov/publication/get_pdf.cfm?pub_id=926438) · [NIST gas viscosities](https://tsapps.nist.gov/publication/get_pdf.cfm?pub_id=907539)

On a fresh installation, explicit zero values survive insertion for nonporous solids, nonhydrating liquids and inert atmospheres. On an existing installation, the core seeder recognises former stock liquid densities when they still match their old values. Other stock solids generally retain their existing physical values on rerun, including builder changes. Runtime surface-film settings take effect for both new and existing items.

See the [materials, liquids and gases builder guide](../Builder%20Guides/Materials_Liquids_and_Gases_Builder_Guide.md#how-much-liquid-stays-on-an-item) for surface-film settings, example capacities and the player-facing material editors.
