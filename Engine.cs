using System.Reflection;
namespace XuenLAB;

// Muat DLL asli Binary. DLL bertanda x64 tapi isinya IL, jadi field Machine diubah ke ARM64.
static class Engine
{
    static readonly Dictionary<string, Assembly> loaded = new();

    public static string Probe(Android.Content.Res.AssetManager assets)
    {
        var report = new System.Text.StringBuilder();
        foreach (var name in new[] { "CoreExtensions", "Nikki", "Endscript" })
        {
            try
            {
                if (!loaded.TryGetValue(name, out var asm))
                {
                    using var s = assets.Open($"engine/{name}.dll");
                    using var m = new MemoryStream();
                    s.CopyTo(m);
                    var b = m.ToArray();
                    int pe = BitConverter.ToInt32(b, 0x3c);
                    b[pe + 4] = 0x64; b[pe + 5] = 0xAA;
                    loaded[name] = asm = Assembly.Load(b);
                }
                report.AppendLine($"OK {name}: {asm.GetTypes().Length} type");
            }
            catch (ReflectionTypeLoadException e)
            {
                report.AppendLine($"SEBAGIAN {name}: {e.Types.Count(t => t != null)}/{e.Types.Length} type");
                foreach (var x in e.LoaderExceptions.Take(5)) report.AppendLine("  " + x?.Message);
            }
            catch (Exception e) { report.AppendLine($"GAGAL {name}: {e}"); }
        }
        return report.ToString();
    }

    static Engine()
    {
        AppDomain.CurrentDomain.AssemblyResolve += (_, a) =>
            loaded.GetValueOrDefault(new AssemblyName(a.Name).Name);
    }
}
