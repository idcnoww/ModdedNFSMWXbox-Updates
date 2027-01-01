namespace XuenLAB;

static class Log
{
    static string file;
    static readonly object gate = new();
    public static void Init(string dir) => file ??= System.IO.Path.Combine(dir, "xuenlab.log");
    public static void Add(string tool, string msg)
    {
        lock (gate) File.AppendAllText(file, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [{tool}] {msg}\n");
    }
    public static string Read() => File.Exists(file) ? File.ReadAllText(file) : "";
}
