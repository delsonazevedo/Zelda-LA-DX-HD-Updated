using System;
using System.IO;
using ProjectZ.InGame.Things;

namespace ProjectZ
{
    public static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            var baseDir = AppContext.BaseDirectory;

            // Create portable.txt so SaveManager uses local save paths.
            var portableFile = Path.Combine(baseDir, "portable.txt");
            try
            {
                if (!File.Exists(portableFile))
                    File.WriteAllText(portableFile, "");
            }
            catch { }

            // Ensure writable directories exist on SD card.
            // Use try/catch - CreateDirectory may fail on Switch filesystem.
            try { Directory.CreateDirectory(Values.PathMods); } catch { }
            try { Directory.CreateDirectory(Values.PathLAHDMods); } catch { }
            try { Directory.CreateDirectory(Values.PathGraphicsMods); } catch { }

            using (var game = new Game1(editorMode: false, loadSave: false, loadSlot: 0))
            {
                game.Run();
            }
        }
    }
}
