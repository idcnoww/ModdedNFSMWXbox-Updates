using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.Graphics;
using Android.Graphics.Drawables;
using Android.OS;
using Android.Provider;
using Android.Views;
using Android.Widget;

namespace XuenLAB;

[Activity(Label = "XuenLAB", MainLauncher = true, Theme = "@android:style/Theme.Material.NoActionBar",
    ScreenOrientation = ScreenOrientation.SensorLandscape,
    ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.KeyboardHidden)]
public class MainActivity : Activity
{
    const int PickFile = 1, ExportLog = 2;
    static readonly Color Bg = Color.ParseColor("#0B0712"), Card = Color.ParseColor("#1B1229"),
        Purple = Color.ParseColor("#A855F7"), Soft = Color.ParseColor("#BDB2CF");
    Action back;
    TextView output;

    protected override void OnCreate(Bundle state)
    {
        base.OnCreate(state);
        Log.Init(FilesDir.AbsolutePath);
        AppDomain.CurrentDomain.UnhandledException += (_, e) => Log.Add("CRASH", e.ExceptionObject.ToString());
        Android.Runtime.AndroidEnvironment.UnhandledExceptionRaiser += (_, e) => Log.Add("CRASH", e.Exception.ToString());
        Log.Add("launcher", $"mulai, {Build.Manufacturer} {Build.Model}, Android {Build.VERSION.Release}");
        Home();
    }

    protected override void OnResume() { base.OnResume(); Log.Add("launcher", "resume"); }
    protected override void OnPause() { base.OnPause(); Log.Add("launcher", "pause"); }

#pragma warning disable CS0672, CS0618
    public override void OnBackPressed()
    {
        Log.Add("launcher", "tombol kembali");
        if (back != null) back(); else base.OnBackPressed();
    }
#pragma warning restore CS0672, CS0618

    int Dp(int v) => (int)(v * Resources.DisplayMetrics.Density);

    LinearLayout Page(string title, Action goBack)
    {
        back = goBack;
        output = null;
        Log.Add("launcher", "layar: " + title);
        var root = new LinearLayout(this) { Orientation = Orientation.Vertical };
        root.SetPadding(Dp(28), Dp(16), Dp(28), Dp(16));
        var head = new TextView(this) { Text = title, TextSize = 28 };
        head.SetTextColor(Color.White);
        head.SetTypeface(null, TypefaceStyle.Bold);
        root.AddView(head);
        var scroll = new ScrollView(this);
        scroll.SetBackgroundColor(Bg);
        scroll.AddView(root);
        SetContentView(scroll);
        return root;
    }

    void Add(ViewGroup parent, string text, Action tap, bool primary = false)
    {
        var b = new Button(this) { Text = text };
        b.SetAllCaps(false);
        b.SetTextColor(Color.White);
        var shape = new GradientDrawable();
        shape.SetColor((primary ? Purple : Card).ToArgb());
        shape.SetCornerRadius(Dp(16));
        b.Background = shape;
        b.Click += (_, _) =>
        {
            Log.Add("ui", "tap: " + text);
            try { tap(); }
            catch (Exception e) { Log.Add("error", e.ToString()); Toast.MakeText(this, e.Message, ToastLength.Long).Show(); }
        };
        var lp = new LinearLayout.LayoutParams(-1, Dp(60));
        lp.SetMargins(0, Dp(10), 0, 0);
        parent.AddView(b, lp);
    }

    TextView Note(ViewGroup parent, string text)
    {
        var t = new TextView(this) { Text = text, TextSize = 13 };
        t.SetTextColor(Soft);
        t.SetPadding(0, Dp(10), 0, 0);
        t.SetTextIsSelectable(true);
        parent.AddView(t);
        return t;
    }

    void Home()
    {
        var p = Page("XuenLAB", null);
        Note(p, "NFSMW Tool Suite");
        Add(p, "Open Tools", Tools, true);
        Add(p, "Logs", Logs);
    }

    void Tools()
    {
        var p = Page("Tools", Home);
        Add(p, "Binary", Binary, true);
        Add(p, "VltEd", () => Pending("VltEd"));
        Add(p, "OGVI", () => Pending("OGVI"));
        Add(p, "Kembali", Home);
    }

    void Pending(string name)
    {
        var p = Page(name, Tools);
        Note(p, "Belum dibuat. Belum ada fungsi edit di tool ini.");
        Add(p, "Kembali", Tools);
    }

    void Binary()
    {
        var p = Page("Binary (tahap 1: tes engine)", Tools);
        Add(p, "Tes Engine", () =>
        {
            var r = Engine.Probe(Assets);
            Log.Add("binary", r);
            output.Text = r;
        }, true);
        Add(p, "Pilih File", () =>
        {
            var i = new Intent(Intent.ActionOpenDocument);
            i.AddCategory(Intent.CategoryOpenable);
            i.SetType("*/*");
            StartActivityForResult(i, PickFile);
        });
        Add(p, "Kembali", Tools);
        output = Note(p, "Edit dan save belum tersedia.");
    }

    void Logs()
    {
        var p = Page("Logs", Home);
        Add(p, "Export log", () =>
        {
            var i = new Intent(Intent.ActionCreateDocument);
            i.AddCategory(Intent.CategoryOpenable);
            i.SetType("text/plain");
            i.PutExtra(Intent.ExtraTitle, $"xuenlab-{DateTime.Now:yyyyMMdd-HHmmss}.log");
            StartActivityForResult(i, ExportLog);
        }, true);
        Add(p, "Kembali", Home);
        var all = Log.Read();
        Note(p, all.Length > 30000 ? all[^30000..] : all);
    }

    protected override void OnActivityResult(int request, Result result, Intent data)
    {
        base.OnActivityResult(request, result, data);
        if (result != Result.Ok || data?.Data == null) { Log.Add("file", "dibatalkan"); return; }
        try
        {
            if (request == ExportLog)
            {
                using var o = ContentResolver.OpenOutputStream(data.Data, "wt");
                using var w = new StreamWriter(o);
                w.Write(Log.Read());
                w.Flush();
                Log.Add("file", "log diexport");
                return;
            }
            var name = "file";
            using (var c = ContentResolver.Query(data.Data, new[] { IOpenableColumns.DisplayName }, null, null, null))
                if (c != null && c.MoveToFirst()) name = c.GetString(0);
            using var s = ContentResolver.OpenInputStream(data.Data);
            using var m = new MemoryStream();
            s.CopyTo(m);
            var head = Convert.ToHexString(m.GetBuffer(), 0, (int)Math.Min(16, m.Length));
            var msg = $"{name}: {m.Length} byte, header {head}";
            Log.Add("binary", "file dibaca " + msg);
            if (output != null) output.Text = msg;
        }
        catch (Exception e)
        {
            Log.Add("error", e.ToString());
            Toast.MakeText(this, e.Message, ToastLength.Long).Show();
        }
    }
}
