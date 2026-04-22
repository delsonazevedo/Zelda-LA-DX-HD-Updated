using System.IO;
using ProjectZ.InGame.Things;
using System;
#if !ANDROID
using NativeFileDialogSharp;
#endif

namespace ProjectZ.InGame.SaveLoad
{
    public class DataMapSerializer
    {
        public static void SaveDialog(string[,] data)
        {
        #if !ANDROID
            var result = Dialog.FileSave("data");
            if (result.IsOk)
                SaveData(result.Path, data);
        #endif
        }

        public static void LoadDialog(ref string[,] data)
        {
        #if !ANDROID
            var result = Dialog.FileOpen("data");
            if (result.IsOk)
                data = LoadData(result.Path);
        #endif
        }

        public static void SaveData(string path, string[,] data)
        {
            var dir = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(dir))
                Directory.CreateDirectory(dir);
            using var writer = new StreamWriter(path);
            writer.WriteLine(data.GetLength(0));
            writer.WriteLine(data.GetLength(1));
            for (var y = 0; y < data.GetLength(1); y++)
            {
                var line = "";
                for (var x = 0; x < data.GetLength(0); x++)
                    line += (data[x, y] ?? "") + ";";
                writer.WriteLine(line);
            }
        }

        public static string[,] LoadData(string path)
        {
            int lx = 256;
            int ly = 256;
            
            // Read headers safely
            try 
            {
                using var stream = GameFS.OpenReadAny(path);
                using var reader = new StreamReader(stream);
                if (int.TryParse(reader.ReadLine(), out var parsedX) &&
                    int.TryParse(reader.ReadLine(), out var parsedY) &&
                    parsedX >= 0 && parsedY >= 0)
                {
                    lx = parsedX;
                    ly = parsedY;
                }
            }
            catch { }

            // Strings default to null, which Map.cs handles perfectly. No need to initialize with loops.
            var output = new string[lx, ly];

            try
            {
                using var stream = GameFS.OpenReadAny(path);
                using var reader = new StreamReader(stream);
                reader.ReadLine(); // skip lengthX
                reader.ReadLine(); // skip lengthY

                for (int y = 0; y < ly; y++)
                {
                    var line = reader.ReadLine();
                    if (string.IsNullOrEmpty(line))
                        break;
                    
                    int x = 0;
                    int start = 0;
                    while (start < line.Length && x < lx)
                    {
                        int end = line.IndexOf(';', start);
                        if (end == -1)
                            end = line.Length;
                        
                        if (end > start)
                        {
                            var val = line.Substring(start, end - start);
                            try 
                            {
                                // Array.SetValue performs a strict bounds check.
                                output.SetValue(val, x, y);
                            }
                            catch (IndexOutOfRangeException)
                            {
                                break;
                            }
                        }
                        
                        start = end + 1;
                        x++;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[DataMapSerializer] LoadData failed: {ex.Message}");
                // If AOT crashes on the 2D array access, return a brand new array without looping!
                return new string[lx, ly];
            }

            return output;
        }
    }
}