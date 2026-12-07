using System.Collections.Generic;

namespace Distorted.SystemUI
{
    internal static class ScrapbookDescriptions
    {
        private static readonly Dictionary<string, string>[] Pages =
        {
            new Dictionary<string, string>
            {
                ["Admission Register"] = "Lists Mira's hospital admission.",
                ["Bedside Note"] = "Explains how to examine objects and record clues.",
                ["Drawing Piece"] = "Recovered from the school locker.",
                ["Incomplete Report"] = "Links the Patient to the same accident.",
                ["Medical File"] = "Matched using the admission date, patient number and ward symbol.",
                ["Patient Wristband"] = "Links the patient number to the accident.",
                ["Photograph Pieces"] = "The first piece is found inside the desk.",
                ["Room 207"] = "The room Mira locates in the hospital ward.",
                ["School Code"] = "The date used to open the school locker.",
                ["Street Memory Fragment"] = "Collected at the end of the street.",
                ["Torn Symbol Note"] = "Shows a moon, a star and a flower in order.",
                ["Ward Map"] = "Helps Mira locate Room 207.",
            },
            new Dictionary<string, string>
            {
                ["Cracked Hand Mirror"] = "Reveals hidden writing and helps identify the real Doppelgänger.",
                ["Drawing Piece"] = "A drawing fragment found in a school locker.",
                ["Matching Bracelets"] = "Restore some of Mira's health.",
                ["Memory Fragment"] = "A memory Mira collects in the street.",
                ["Mirror Fragment I"] = "A piece needed to complete the mirror frame.",
                ["Mirror Fragment II"] = "A piece retrieved from the hanging cage.",
                ["Music Box Mechanism"] = "The mechanism used to repair the music box.",
                ["Music Box"] = "Its melody clears the mist when played on the marked stand.",
                ["Paper Airplane"] = "Makes Mira run faster for five seconds.",
                ["Photograph Pieces"] = "Build up the childhood photograph as Mira collects them.",
                ["Pocket Watch"] = "Briefly slows time.",
                ["Teddy Bear I"] = "The first of two childhood teddy bears.",
                ["Teddy Bear II"] = "The second childhood teddy bear. Together the bears create light in the final fight.",
                ["Toy Heartgun"] = "Briefly staggers the Chaser. It has limited ammunition.",
                ["Ward Key"] = "Opens the locked hospital ward.",
                ["Winding Key"] = "A part needed to repair the music box.",
            },
            new Dictionary<string, string>
            {
                ["Mira"] = "A curious girl who explores, collects clues and solves puzzles to recover her memories.",
                ["The Chaser"] = "A relentless creature that pursues Mira through the school and hospital escape routes.",
                ["The Distortion"] = "The final enemy. Its four phases embody fear, sadness, guilt and denial.",
                ["The Doppelganger"] = "A distorted copy of Mira that creates false doubles in the Mirror Hall.",
                ["The Echo"] = "A small floating mechanical creature that gives spoken hints.",
                ["The Forgotten"] = "A lonely figure whose aura slows Mira. The repaired music box makes it retreat.",
                ["The Patient and the Ghost"] = "A quiet guide who appears near clues and leads Mira toward important places.",
                ["The Shadow"] = "A creature made of dark strands that stalks Mira. It cannot enter marked safe lights.",
            },
        };

        public static string Get(int tab, string title) =>
            Pages[tab].TryGetValue(title, out string description) ? description : string.Empty;
    }
}
