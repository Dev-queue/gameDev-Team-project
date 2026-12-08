namespace Distorted.LevelOne
{
    
    public static class LevelOneProgress
    {
        public static bool RunStarted;
        public static bool HasTeddy;
        public static bool HasMusicBox;
        public static bool HasPhoto;
        public static bool DrawerSolved;
        public static bool ClueNoteRead;       
        public static bool BedroomDoorOpened;
        public static bool ShadowAwakened;

        public static string CurrentCheckpoint = "Room";

        public static bool HasAllExitItems
        {
            get { return HasTeddy && HasMusicBox && HasPhoto; }
        }

        public static void ResetForNewRun()
        {
            RunStarted = false;
            HasTeddy = false;
            HasMusicBox = false;
            HasPhoto = false;
            DrawerSolved = false;
            ClueNoteRead = false;
            BedroomDoorOpened = false;
            ShadowAwakened = false;
            CurrentCheckpoint = "Room";
        }

        public static void EnsureChaseItems()
        {
            ClueNoteRead = true;
            if (HasAllExitItems)
                return;

            HasTeddy = true;
            HasMusicBox = true;
            HasPhoto = true;
            DrawerSolved = true;
            BedroomDoorOpened = true;
        }

        public static void MarkCheckpoint(string checkpointName)
        {
            CurrentCheckpoint = checkpointName;
        }
    }
}
