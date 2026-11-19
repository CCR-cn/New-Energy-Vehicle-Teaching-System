using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;

class Launcher
{
    static void Main()
    {
        try
        {
            string dir = Path.Combine(Path.GetTempPath(), "NEVTeaching");
            Directory.CreateDirectory(dir);
            string file = Path.Combine(dir, "nev-teaching.html");
            Assembly asm = Assembly.GetExecutingAssembly();
            using (Stream s = asm.GetManifestResourceStream("nev.html"))
            using (FileStream f = File.Create(file))
            {
                s.CopyTo(f);
            }
            Process.Start(new ProcessStartInfo(file) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            Console.WriteLine("启动失败: " + ex.Message);
        }
    }
}
