using System;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Dimorphism {
    // Mod settings storage
    public class DimorphismSettings : ModSettings {
        // Skills
        public float skillMultiplier = 1.1f;

        // Male stat buffs
        public float maleCarryingCapacityMultiplier = 1.10f;
        public float maleMoveSpeedMultiplier = 1.10f;
        public float maleIncomingDamageMultiplier = 0.90f;
        public float malePainShockThresholdMultiplier = 1.10f;
        public float maleMassMultiplier = 1.20f;
        public float maleMeleeDamageMultiplier = 1.20f;
        public float maleAlcoholMoodMultiplier = 1.30f;

        // Female stat buffs
        public int femaleBeautyAddition = 1;
        public float femaleSkipViolenceChance = 0.75f;
        public float femaleHungerRateMultiplier = 0.80f;
        public int femaleNearChildMoodBonus = 10;
        public float femaleComfortBeautyMoodMultiplier = 1.30f;
        
        // Raid gender ratios
        public float raidFemaleProbability = 0.25f;

        public override void ExposeData() {
            base.ExposeData();
            Scribe_Values.Look(ref skillMultiplier, "skillMultiplier", 1.1f);
            Scribe_Values.Look(ref maleCarryingCapacityMultiplier, "maleCarryingCapacityMultiplier", 1.30f);
            Scribe_Values.Look(ref maleMoveSpeedMultiplier, "maleMoveSpeedMultiplier", 1.10f);
            Scribe_Values.Look(ref maleIncomingDamageMultiplier, "maleIncomingDamageMultiplier", 0.90f);
            Scribe_Values.Look(ref malePainShockThresholdMultiplier, "malePainShockThresholdMultiplier", 1.10f);
            Scribe_Values.Look(ref maleMassMultiplier, "maleMassMultiplier", 1.20f);
            Scribe_Values.Look(ref maleMeleeDamageMultiplier, "maleMeleeDamageMultiplier", 1.20f);
            Scribe_Values.Look(ref maleAlcoholMoodMultiplier, "maleAlcoholMoodMultiplier", 1.30f);
            Scribe_Values.Look(ref femaleBeautyAddition, "femaleBeautyAddition", 1);
            Scribe_Values.Look(ref femaleSkipViolenceChance, "femaleSkipViolenceChance", 0.75f);
            Scribe_Values.Look(ref femaleHungerRateMultiplier, "femaleHungerRateMultiplier", 0.80f);
            Scribe_Values.Look(ref femaleNearChildMoodBonus, "femaleNearChildMoodBonus", 10);
            Scribe_Values.Look(ref femaleComfortBeautyMoodMultiplier, "femaleComfortBeautyMoodMultiplier", 1.30f);
            Scribe_Values.Look(ref raidFemaleProbability, "raidFemaleProbability", 0.25f);
        }
    }

    // Mod entry point with settings UI
    public class DimorphismMod : Mod {
        public static DimorphismSettings settings;
        private static Vector2 scrollPosition = Vector2.zero;

        public DimorphismMod(ModContentPack content) : base(content) {
            settings = GetSettings<DimorphismSettings>();
        }

        public override void DoSettingsWindowContents(Rect inRect) {
            // Calculate the height needed for all content
            float contentHeight = 1600f; // Adjust this if needed
            Rect viewRect = new Rect(0f, 0f, inRect.width - 20f, contentHeight);

            Widgets.BeginScrollView(inRect, ref scrollPosition, viewRect);
            Listing_Standard listingStandard = new Listing_Standard();
            listingStandard.Begin(viewRect);
            Text.Font = GameFont.Small;

            // Skill multipliers section
            Text.Font = GameFont.Medium;
            listingStandard.Label("Skill Learning Speed Multiplier");
            Text.Font = GameFont.Small;
            listingStandard.Label("This multiplier is a flat low-level increase to the speed at which a pawn will learn gender-predisposed skills.", -1f);
            listingStandard.Gap();

            listingStandard.Label($"Skill Multiplier: {settings.skillMultiplier:F2}");
            settings.skillMultiplier = listingStandard.Slider(settings.skillMultiplier, 1.0f, 2.0f);
            listingStandard.Label("Men: Construction, Mining, Shooting and Melee. Women: Animals, Artistic, Medical, Plants, Cooking and Social.", -1f);
            listingStandard.Gap();
            listingStandard.Gap();

            // Male buffs
            Text.Font = GameFont.Medium;
            listingStandard.Label("Male Stat Multipliers");
            Text.Font = GameFont.Small;
            listingStandard.Gap();

            listingStandard.Label($"Carrying Capacity: {settings.maleCarryingCapacityMultiplier:F2}");
            settings.maleCarryingCapacityMultiplier = listingStandard.Slider(settings.maleCarryingCapacityMultiplier, 0.5f, 2.0f);
            listingStandard.Label("This affects carrying capacity while performing tasks, carryable gear/weapons, and caravan hauling capacity.", -1f);
            listingStandard.Gap();

            listingStandard.Label($"Move Speed: {settings.maleMoveSpeedMultiplier:F2}");
            settings.maleMoveSpeedMultiplier = listingStandard.Slider(settings.maleMoveSpeedMultiplier, 0.5f, 2.0f);
            listingStandard.Gap();

            listingStandard.Label($"Incoming Damage: {settings.maleIncomingDamageMultiplier:F2}");
            settings.maleIncomingDamageMultiplier = listingStandard.Slider(settings.maleIncomingDamageMultiplier, 0.5f, 1.5f);
            listingStandard.Gap();

            listingStandard.Label($"Pain Shock Threshold: {settings.malePainShockThresholdMultiplier:F2}");
            settings.malePainShockThresholdMultiplier = listingStandard.Slider(settings.malePainShockThresholdMultiplier, 0.5f, 2.0f);
            listingStandard.Gap();

            listingStandard.Label($"Mass: {settings.maleMassMultiplier:F2}");
            settings.maleMassMultiplier = listingStandard.Slider(settings.maleMassMultiplier, 0.5f, 2.0f);
            listingStandard.Gap();

            listingStandard.Label($"Melee Damage: {settings.maleMeleeDamageMultiplier:F2}");
            settings.maleMeleeDamageMultiplier = listingStandard.Slider(settings.maleMeleeDamageMultiplier, 0.5f, 2.0f);
            listingStandard.Gap();
            
            listingStandard.Label($"Alcohol Mood Boost: {settings.maleAlcoholMoodMultiplier:F2}");
            settings.maleAlcoholMoodMultiplier = listingStandard.Slider(settings.maleAlcoholMoodMultiplier, 1.0f, 2.0f);
            listingStandard.Label("Multiplier for positive alcohol-related mood effects.", -1f);
            listingStandard.Gap();
            listingStandard.Gap();

            // Female buffs
            Text.Font = GameFont.Medium;
            listingStandard.Label("Female Stat Modifiers");
            Text.Font = GameFont.Small;
            listingStandard.Gap();

            listingStandard.Label($"Beauty Addition: {settings.femaleBeautyAddition}");
            settings.femaleBeautyAddition = (int)listingStandard.Slider(settings.femaleBeautyAddition, 0f, 4f);
            listingStandard.Label("This is a flat addition to beauty. Beauty predisposes other pawns to like you. Default is 0, maximum is 4.", -1f);
            listingStandard.Gap();

            listingStandard.Label($"Skip Violence Chance: {settings.femaleSkipViolenceChance:P0}");
            settings.femaleSkipViolenceChance = listingStandard.Slider(settings.femaleSkipViolenceChance, 0.0f, 1.0f);
            listingStandard.Label("When a woman would have a violent mental break, this is the chance for her to have an Insulting Spree instead. Violent breaks are defined as Berserk, Sadistic Rage, Murderous Rage, Slaughterer, Social Fighting and all Tantrums.", -1f);
            listingStandard.Gap();

            listingStandard.Label($"Hunger Rate Multiplier: {settings.femaleHungerRateMultiplier:F2}");
            settings.femaleHungerRateMultiplier = listingStandard.Slider(settings.femaleHungerRateMultiplier, 0.5f, 1.0f);
            listingStandard.Gap();
            
            listingStandard.Label($"Near Child Mood Bonus: +{settings.femaleNearChildMoodBonus}");
            settings.femaleNearChildMoodBonus = (int)listingStandard.Slider(settings.femaleNearChildMoodBonus, 0f, 20f);
            listingStandard.Label("Mood bonus for women within 20 tiles of colony children under 13 years old. Children also get this same bonus when near other children.", -1f);
            listingStandard.Gap();
            
            listingStandard.Label($"Comfort/Beauty Mood Boost: {settings.femaleComfortBeautyMoodMultiplier:F2}");
            settings.femaleComfortBeautyMoodMultiplier = listingStandard.Slider(settings.femaleComfortBeautyMoodMultiplier, 1.0f, 2.0f);
            listingStandard.Label("Multiplier for positive comfort and beauty-related mood effects (nice rooms, comfortable furniture, etc.).", -1f);
            listingStandard.Gap();

            // Raid gender ratios
            Text.Font = GameFont.Medium;
            listingStandard.Label("Raid Gender Ratios");
            Text.Font = GameFont.Small;
            listingStandard.Gap();

            listingStandard.Label($"Female Raider Probability: {settings.raidFemaleProbability:P0}");
            settings.raidFemaleProbability = listingStandard.Slider(settings.raidFemaleProbability, 0.0f, 1.0f);
            listingStandard.Label("The probability that a female raider will instead spawn as male (by default, raids are composed of 50/50).", -1f);
            listingStandard.Gap();

            listingStandard.End();
            Widgets.EndScrollView();
            base.DoSettingsWindowContents(inRect);
        }

        public override string SettingsCategory() {
            return "Dimorphism";
        }
    }

    [StaticConstructorOnStartup]
    public static class DimorphismInit {
		// Configuration - now reads from mod settings
        public static float SkillMultiplier => DimorphismMod.settings.skillMultiplier;
        public static float MaleCarryingCapacityMultiplier => DimorphismMod.settings.maleCarryingCapacityMultiplier;
        public static float MaleMoveSpeedMultiplier => DimorphismMod.settings.maleMoveSpeedMultiplier;
        public static float MaleIncomingDamageMultiplier => DimorphismMod.settings.maleIncomingDamageMultiplier;
        public static float MalePainShockThresholdMultiplier => DimorphismMod.settings.malePainShockThresholdMultiplier;
        public static float MaleMassMultiplier => DimorphismMod.settings.maleMassMultiplier;
        public static float MaleMeleeDamageMultiplier => DimorphismMod.settings.maleMeleeDamageMultiplier;
        public static float MaleAlcoholMoodMultiplier => DimorphismMod.settings.maleAlcoholMoodMultiplier;
		public static int FemaleBeautyAddition => DimorphismMod.settings.femaleBeautyAddition;
		public static float FemaleSkipViolenceChance => DimorphismMod.settings.femaleSkipViolenceChance;
        public static float FemaleHungerRateMultiplier => DimorphismMod.settings.femaleHungerRateMultiplier;
        public static int FemaleNearChildMoodBonus => DimorphismMod.settings.femaleNearChildMoodBonus;
        public static float FemaleComfortBeautyMoodMultiplier => DimorphismMod.settings.femaleComfortBeautyMoodMultiplier;
        public static float RaidFemaleProbability => DimorphismMod.settings.raidFemaleProbability;

		// implementation
        private static readonly Dictionary<Gender, Dictionary<StatDef, float>> StatMultipliers = new Dictionary<Gender, Dictionary<StatDef, float>>();

        static DimorphismInit() {
            Log.Message("[Dimorphism] Initializing mod...");

            // Initialize stat multipliers
            // Male buffs
            AddStatMultiplier(Gender.Male, StatDefOf.CarryingCapacity, MaleCarryingCapacityMultiplier);
            AddStatMultiplier(Gender.Male, StatDefOf.MoveSpeed, MaleMoveSpeedMultiplier);
            AddStatMultiplier(Gender.Male, StatDefOf.IncomingDamageFactor, MaleIncomingDamageMultiplier);
            AddStatMultiplier(Gender.Male, StatDefOf.PainShockThreshold, MalePainShockThresholdMultiplier);
            AddStatMultiplier(Gender.Male, StatDefOf.Mass, MaleMassMultiplier);
            AddStatMultiplier(Gender.Male, StatDefOf.MeleeDamageFactor, MaleMeleeDamageMultiplier);

            // Female buffs - hunger rate handled via separate patch below

            int maleStats = StatMultipliers.ContainsKey(Gender.Male) ? StatMultipliers[Gender.Male].Count : 0;
            int femaleStats = StatMultipliers.ContainsKey(Gender.Female) ? StatMultipliers[Gender.Female].Count : 0;
            Log.Message($"[Dimorphism] Registered multipliers for {maleStats} male stats, {femaleStats} female stats");

            var harmony = new Harmony("jackarunda.dimorphism");
            harmony.PatchAll(Assembly.GetExecutingAssembly());

            Log.Message("[Dimorphism] Harmony patches applied");
        }

        private static void AddStatMultiplier(Gender gender, StatDef stat, float multiplier) {
            if (!StatMultipliers.ContainsKey(gender)) {
                StatMultipliers[gender] = new Dictionary<StatDef, float>();
            }
            StatMultipliers[gender][stat] = multiplier;
        }

        public static float GetGenderStatMultiplier(StatDef stat, Gender gender) {
            if (StatMultipliers.TryGetValue(gender, out var statMultipliers) &&
                statMultipliers.TryGetValue(stat, out float multiplier)) {
                return multiplier;
            }
            return 1f;
        }

        public static string GetGenderStatExplanation(StatDef stat, Gender gender) {
            float multiplier = GetGenderStatMultiplier(stat, gender);
            if (Math.Abs(multiplier - 1f) < 0.01f) return null;
            return $"Gender ({gender}): x{multiplier:F2}";
        }
    }

    // Runtime postfix for stat values (applies after any custom StatWorkers)
    // Note: Removed explicit type specification to let Harmony auto-match the correct overload in RimWorld 1.6
    [HarmonyPatch(typeof(StatExtension), nameof(StatExtension.GetStatValue))]
    public static class StatExtension_GetStatValue_Patch {
        public static void Postfix(Thing thing, StatDef stat, bool applyPostProcess, ref float __result) {
            if (!applyPostProcess || thing == null || stat == null) return;

            Pawn pawn = thing as Pawn;
            if (pawn == null || pawn.gender == Gender.None) return;
            
            // Only apply to humanlike pawns (not animals)
            if (!pawn.RaceProps.Humanlike) return;

            // Only apply to adults (age >= 13)
            if (pawn.ageTracker != null && pawn.ageTracker.AgeBiologicalYears < 13) return;

            float multiplier = DimorphismInit.GetGenderStatMultiplier(stat, pawn.gender);
            __result *= multiplier;
        }
    }

    // Postfix for stat explanations (appends to tooltips)
    [HarmonyPatch(typeof(StatWorker), nameof(StatWorker.GetExplanationUnfinalized))]
    public static class StatWorker_GetExplanationUnfinalized_Patch {
        public static void Postfix(StatWorker __instance, StatRequest req, ToStringNumberSense numberSense, ref string __result) {
            if (!req.HasThing) return;

            Pawn pawn = req.Thing as Pawn;
            if (pawn == null || pawn.gender == Gender.None) return;
            
            // Only apply to humanlike pawns (not animals)
            if (!pawn.RaceProps.Humanlike) return;

            // Only apply to adults (age >= 13)
            if (pawn.ageTracker != null && pawn.ageTracker.AgeBiologicalYears < 13) return;

            StatDef stat = (StatDef)AccessTools.Field(typeof(StatWorker), "stat").GetValue(__instance);
            string explanation = DimorphismInit.GetGenderStatExplanation(stat, pawn.gender);
            if (!string.IsNullOrEmpty(explanation)) {
                StringBuilder sb = new StringBuilder(__result);
                sb.AppendLine(explanation);
                __result = sb.ToString();
            }
        }
    }

    // Patch for caravan mass capacity calculation
    [HarmonyPatch(typeof(MassUtility), nameof(MassUtility.Capacity))]
    public static class MassUtility_Capacity_Patch {
        public static void Postfix(Pawn p, ref float __result) {
            if (p == null || p.gender == Gender.None) return;
            
            // Only apply to humanlike pawns (not animals)
            if (!p.RaceProps.Humanlike) return;

            // Only apply to adults (age >= 13)
            if (p.ageTracker != null && p.ageTracker.AgeBiologicalYears < 13) return;

            float multiplier = DimorphismInit.GetGenderStatMultiplier(StatDefOf.CarryingCapacity, p.gender);
            __result *= multiplier;
        }
    }

    // Patch for skill learning speed
    [HarmonyPatch(typeof(SkillRecord), nameof(SkillRecord.Learn))]
    public static class SkillRecord_Learn_Patch {
        // Skill lists for each gender
        private static readonly Dictionary<Gender, HashSet<SkillDef>> BuffedSkills = new Dictionary<Gender, HashSet<SkillDef>> {
            { Gender.Male, new HashSet<SkillDef> {
                    SkillDefOf.Mining,
                    SkillDefOf.Construction,
                    SkillDefOf.Shooting,
                    SkillDefOf.Melee
                }
            },
            { Gender.Female, new HashSet<SkillDef> {
                    SkillDefOf.Plants,
                    SkillDefOf.Animals,
                    SkillDefOf.Artistic,
                    SkillDefOf.Medicine,
                    SkillDefOf.Cooking,
                    SkillDefOf.Social
                }
            }
        };

        public static void Prefix(SkillRecord __instance, ref float xp) {
            if (__instance == null || __instance.def == null) return;

            Pawn pawn = __instance.Pawn;
            if (pawn == null || pawn.gender == Gender.None) return;
            
            // Only apply to humanlike pawns (not animals)
            if (!pawn.RaceProps.Humanlike) return;

            // Only apply to adults (age >= 13)
            if (pawn.ageTracker != null && pawn.ageTracker.AgeBiologicalYears < 13) return;

            if (BuffedSkills.TryGetValue(pawn.gender, out var skills) && skills.Contains(__instance.def)) {
                xp *= DimorphismInit.SkillMultiplier;
            }
        }
    }

    // Patch for beauty stat - add flat bonus for women
    [HarmonyPatch(typeof(StatExtension), nameof(StatExtension.GetStatValue))]
    public static class Beauty_GetStatValue_Patch {
        public static void Postfix(Thing thing, StatDef stat, bool applyPostProcess, ref float __result) {
            if (!applyPostProcess || thing == null || stat != StatDefOf.PawnBeauty) return;

            Pawn pawn = thing as Pawn;
            if (pawn == null || pawn.gender != Gender.Female) return;
            
            // Only apply to humanlike pawns (not animals)
            if (!pawn.RaceProps.Humanlike) return;

            // Only apply to adults (age >= 13)
            if (pawn.ageTracker != null && pawn.ageTracker.AgeBiologicalYears < 13) return;

            // Don't add bonus if beauty is already at or above the cap (4)
            if (__result >= 4f) return;

            // Add flat beauty bonus for females
            __result += DimorphismInit.FemaleBeautyAddition;
        }
    }

    // Patch for food/hunger rate - reduce hunger rate for women by 20%
    [HarmonyPatch(typeof(Need_Food), nameof(Need_Food.NeedInterval))]
    public static class Need_Food_NeedInterval_Patch {
        private static readonly Dictionary<Pawn, float> LastCurLevel = new Dictionary<Pawn, float>();

        public static void Prefix(Need_Food __instance) {
            // Use reflection to get the pawn from the Need
            Pawn pawn = (Pawn)AccessTools.Field(typeof(Need), "pawn").GetValue(__instance);
            if (pawn == null || pawn.gender != Gender.Female) return;
            if (!pawn.RaceProps.Humanlike) return;

            // Only apply to adults (age >= 13)
            if (pawn.ageTracker != null && pawn.ageTracker.AgeBiologicalYears < 13) return;

            // Store the current hunger level before interval processing
            LastCurLevel[pawn] = __instance.CurLevel;
        }

        public static void Postfix(Need_Food __instance) {
            // Use reflection to get the pawn from the Need
            Pawn pawn = (Pawn)AccessTools.Field(typeof(Need), "pawn").GetValue(__instance);
            if (pawn == null || pawn.gender != Gender.Female) return;
            if (!pawn.RaceProps.Humanlike) return;

            // Only apply to adults (age >= 13)
            if (pawn.ageTracker != null && pawn.ageTracker.AgeBiologicalYears < 13) return;

            // If we stored a previous level, reduce the hunger change by 20%
            if (LastCurLevel.TryGetValue(pawn, out float previousLevel)) {
                float change = __instance.CurLevel - previousLevel;
                // Reduce the hunger loss
                __instance.CurLevel = previousLevel + (change * DimorphismInit.FemaleHungerRateMultiplier);
                LastCurLevel.Remove(pawn);
            }
        }
    }

    // Patch for mental state handler - swap violent breaks to Insulting Spree for women
    [HarmonyPatch(typeof(Verse.AI.MentalStateHandler), "TryStartMentalState")]
    public static class MentalStateHandler_TryStartMentalState_Patch {
        // Define violent mental breaks that we want to reduce for women
        private static readonly HashSet<string> ViolentMentalStates = new HashSet<string> {
            "Berserk",
            "Tantrum",
            "TargetedTantrum",
			"BedroomTantrum",
			"SadisticRage",
            "SadisticRageKill",
            "MurderousRage",
			"Slaughterer",
			"EntityKiller",
            "SocialFighting"
        };

        public static bool Prefix(Verse.AI.MentalStateHandler __instance, MentalStateDef stateDef, ref bool __result) {
            // Log that we're being called
            string stateDefName = stateDef?.defName ?? "NULL";
            
            // Use reflection to get the pawn from the handler
            Pawn pawn = (Pawn)AccessTools.Field(typeof(Verse.AI.MentalStateHandler), "pawn").GetValue(__instance);
            
            if (pawn == null) {
                return true;
            }

            if (pawn.gender != Gender.Female) {
                return true;
            }
            
            if (!pawn.RaceProps.Humanlike) {
                return true;
            }

            // Only apply to adults (age >= 13)
            if (pawn.ageTracker != null && pawn.ageTracker.AgeBiologicalYears < 13) {
                return true;
            }

            // Check if this is a violent mental state
            if (string.IsNullOrEmpty(stateDefName)) {
                return true;
            }
            
            bool isViolent = ViolentMentalStates.Contains(stateDefName);
            
            if (isViolent) {
                // 75% chance to swap violent break to Insulting Spree for women
                if (Rand.Chance(DimorphismInit.FemaleSkipViolenceChance)) {
                    // Try to get Insulting Spree mental state def
                    MentalStateDef insultingSpree = DefDatabase<MentalStateDef>.GetNamedSilentFail("InsultingSpree");
                    if (insultingSpree != null) {
                        // Start the InsultingSpree instead
                        __result = __instance.TryStartMentalState(insultingSpree);
                        return false; // Skip the original method
                    } else {
                        Log.Warning("[Dimorphism] Could not find InsultingSpree mental state def - allowing original break");
                    }
                }
            }

            return true; // Run the original method
        }
    }

    // Patch for raid gender ratios - reduce female raiders
    [HarmonyPatch(typeof(PawnGenerator), "GeneratePawn", new Type[] { typeof(PawnGenerationRequest) })]
    public static class PawnGenerator_GeneratePawn_Patch {
        public static void Postfix(PawnGenerationRequest request, ref Pawn __result) {
            if (__result == null) return;

            // Only apply to humanlike pawns
            if (!__result.RaceProps.Humanlike) return;

            // Check if player faction exists (won't exist during game initialization/character creation)
            Faction playerFaction = Faction.OfPlayerSilentFail;
            if (playerFaction == null) return;

            // Check if this pawn is from a hostile faction
            bool isHostile = __result.Faction != null && __result.Faction.HostileTo(playerFaction);

            // Check if this is a raid/threat context (not defenders at their own base)
            // We want to apply this only to pawns that are coming TO the player's map as attackers
            bool isRaidContext = request.Context == PawnGenerationContext.NonPlayer;

            // Additionally check if the tile is the player's current map
            // If the player is attacking an enemy base, the tile won't be the player's home
            Map playerMap = Find.CurrentMap;
            bool isOnPlayerMap = playerMap != null && __result.Map == playerMap;

            // Only modify gender if: hostile AND raid context AND spawning on player's map
            if (!isHostile || !isRaidContext || !isOnPlayerMap) return;

            // If the pawn is already male, nothing to do
            if (__result.gender == Gender.Male) return;

            // If the pawn is female, check if we should change them to male based on our probability
            if (__result.gender == Gender.Female) {
                // Calculate the chance this pawn should be male
                // If raidFemaleProbability is 0.25, then 75% of females should become males
                float maleChance = 1f - DimorphismInit.RaidFemaleProbability;

                // We need to account for the fact that ~50% of pawns are already male
                // So we only need to convert some of the females
                // If we want 25% female overall, and we have 50% female naturally,
                // we need to convert 50% of females to males
                float conversionRate = (0.5f - DimorphismInit.RaidFemaleProbability) / 0.5f;

                if (Rand.Chance(conversionRate)) {
                    // Use reflection to set the gender field (it's private)
                    FieldInfo genderField = AccessTools.Field(typeof(Pawn), "gender");
                    if (genderField != null) {
                        genderField.SetValue(__result, Gender.Male);
                    }
                }
            }
        }
    }

    // System for giving women mood buff when near children
    [StaticConstructorOnStartup]
    public static class ChildProximityMoodSystem {
        public static ThoughtDef NearChildThought;
        public static ThoughtDef ChildNearOtherChildrenThought;
        public const int CHECK_INTERVAL = 250; // Check every 250 ticks (~4 seconds)
        public const float CHILD_PROXIMITY_RADIUS = 20f;

        static ChildProximityMoodSystem() {
            // Create a custom ThoughtDef for adult women being near children
            NearChildThought = new ThoughtDef {
                defName = "Dimorphism_NearChild",
                thoughtClass = typeof(Thought_Memory),
                durationDays = 0.125f, // Lasts 3 hours, will be refreshed if still near children
                stackLimit = 1,
                stages = new List<ThoughtStage> {
                    new ThoughtStage {
                        label = "near children",
                        description = "Our colony's children are so adorable.",
                        baseMoodEffect = 0f // Will be set dynamically
                    }
                }
            };

            // Create a custom ThoughtDef for children being near other children
            ChildNearOtherChildrenThought = new ThoughtDef {
                defName = "Dimorphism_ChildNearOtherChildren",
                thoughtClass = typeof(Thought_Memory),
                durationDays = 0.125f, // Lasts 3 hours, will be refreshed if still near other children
                stackLimit = 1,
                stages = new List<ThoughtStage> {
                    new ThoughtStage {
                        label = "near other children",
                        description = "I love having friends to play with!",
                        baseMoodEffect = 0f // Will be set dynamically
                    }
                }
            };

            // Manually inject the defs into the game's database
            DefDatabase<ThoughtDef>.Add(NearChildThought);
            DefDatabase<ThoughtDef>.Add(ChildNearOtherChildrenThought);
        }

        public static int GetMoodBonus() {
            return DimorphismInit.FemaleNearChildMoodBonus;
        }
    }

    // MapComponent to periodically check for nearby children and apply mood buff
    public class ChildProximityMapComponent : MapComponent {
        private int tickCounter = 0;

        public ChildProximityMapComponent(Map map) : base(map) {
        }

        public override void MapComponentTick() {
            base.MapComponentTick();
            tickCounter++;

            // Only check every CHECK_INTERVAL ticks for performance
            if (tickCounter < ChildProximityMoodSystem.CHECK_INTERVAL) return;
            tickCounter = 0;

            // Check all colonist pawns on this map
            foreach (Pawn pawn in map.mapPawns.FreeColonistsSpawned) {
                // Only apply to humanlike pawns
                if (!pawn.RaceProps.Humanlike) continue;

                // Need a valid needs tracker and mood
                if (pawn.needs?.mood?.thoughts?.memories == null) continue;

                // Check if pawn has age tracker
                if (pawn.ageTracker == null) continue;

                float pawnAge = pawn.ageTracker.AgeBiologicalYears;
                bool pawnIsChild = pawnAge < 13;
                bool pawnIsAdultWoman = !pawnIsChild && pawn.gender == Gender.Female;

                // Skip if this is a male adult or child male (they don't get either buff)
                if (!pawnIsChild && !pawnIsAdultWoman) continue;

                bool hasNearbyRelevantChild = false;

                foreach (Pawn otherPawn in map.mapPawns.AllPawnsSpawned) {
                    // Skip self
                    if (otherPawn == pawn) continue;

                    // Check if it's a child (age < 13)
                    if (otherPawn.RaceProps.Humanlike && 
                        otherPawn.ageTracker != null && 
                        otherPawn.ageTracker.AgeBiologicalYears < 13) {

                        // Check distance
                        float distance = pawn.Position.DistanceTo(otherPawn.Position);
                        if (distance <= ChildProximityMoodSystem.CHILD_PROXIMITY_RADIUS) {
                            hasNearbyRelevantChild = true;
                            break;
                        }
                    }
                }

                // Apply appropriate mood buff
                if (hasNearbyRelevantChild) {
                    if (pawnIsAdultWoman) {
                        // Adult woman near children
                        ChildProximityMoodSystem.NearChildThought.stages[0].baseMoodEffect = ChildProximityMoodSystem.GetMoodBonus();
                        pawn.needs.mood.thoughts.memories.TryGainMemory(ChildProximityMoodSystem.NearChildThought);
                    } else if (pawnIsChild) {
                        // Child near other children - uses same configured value as adult women
                        ChildProximityMoodSystem.ChildNearOtherChildrenThought.stages[0].baseMoodEffect = ChildProximityMoodSystem.GetMoodBonus();
                        pawn.needs.mood.thoughts.memories.TryGainMemory(ChildProximityMoodSystem.ChildNearOtherChildrenThought);
                    }
                }
            }
        }
    }

    // Patch to add our MapComponent to all maps
    [HarmonyPatch(typeof(Map), nameof(Map.FinalizeInit))]
    public static class Map_FinalizeInit_Patch {
        public static void Postfix(Map __instance) {
            __instance.components.Add(new ChildProximityMapComponent(__instance));
        }
    }

    // Patch to boost mood effects based on gender - using base Thought class
    [HarmonyPatch(typeof(Thought), "MoodOffset")]
    public static class Thought_MoodOffset_Patch {
        // List of alcohol-related thought defNames for males
        private static readonly HashSet<string> AlcoholThoughts = new HashSet<string> {
            "Inebriated",
            "SlightlyInebriated",
            "WarmGlow",
            "Drunk",
            "AlcoholWarmth"
        };

        // List of comfort/beauty-related thought defNames for females
        private static readonly HashSet<string> ComfortBeautyThoughts = new HashSet<string> {
            "NeedBeauty", // Pretty/Beautiful/Gorgeous environment
            "NeedComfort", // Comfortable/Very comfortable/etc
            "AteInImpressiveDiningRoom",
            "JoyActivityInImpressiveRecRoom",
            "SleptInImpressiveBedroom"
        };

        public static void Postfix(Thought __instance, ref float __result) {
            // Only boost positive mood effects
            if (__result <= 0) return;

            // Get the pawn who has this thought
            Pawn pawn = __instance.pawn;
            if (pawn == null || pawn.gender == Gender.None) return;

            // Only apply to humanlike pawns
            if (!pawn.RaceProps.Humanlike) return;

            // Only apply to adults (age >= 13)
            if (pawn.ageTracker != null && pawn.ageTracker.AgeBiologicalYears < 13) return;

            // Check thought defName
            string defName = __instance.def?.defName;
            if (string.IsNullOrEmpty(defName)) return;

            // Apply male alcohol boost
            if (pawn.gender == Gender.Male && AlcoholThoughts.Contains(defName)) {
                __result *= DimorphismInit.MaleAlcoholMoodMultiplier;
            }

            // Apply female comfort/beauty boost
            if (pawn.gender == Gender.Female && ComfortBeautyThoughts.Contains(defName)) {
                __result *= DimorphismInit.FemaleComfortBeautyMoodMultiplier;
            }
        }
    }

}
