using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Microsoft.Win32;

namespace ALGSetupForge
{
    public enum ElementKind
    {
        Logo, Icon, Image, Line, HeaderBanner, FooterBanner, SideBanner, Button, Heading, Text, ProgressSpinner, Checkbox
    }

    public enum SpinnerStyle
    {
        LinearGradientBar,
        RotatingRing,
        OrbitingSmallDots,
        PulseWaveDots,
        DualArcSpinner,
        SegmentedCircle
    }

    public enum ScreenKind
    {
        PreInstallSplash,
        Welcome,
        License,
        Readme,
        DirectorySelect,
        ComponentsSelect,
        AdditionalTasks,
        ReadyToInstall,
        Progress,
        PostInstallSplash,
        Finish,
        Uninstall,
        Custom
    }

    public class ButtonTemplatePreset
    {
        public string Name { get; set; } = "";
        public string NormalStartHex { get; set; } = "#2563EB";
        public string NormalEndHex { get; set; } = "#7C3AED";
        public string HoverHex { get; set; } = "#1D4ED8";
        public string PressedHex { get; set; } = "#1E3A8A";
        public string BorderHex { get; set; } = "#93C5FD";
        public double BorderThickness { get; set; } = 1.5;
        public double CornerRadius { get; set; } = 10;
        public string AnimationType { get; set; } = "ScalePulse";
    }

    public class SplashTemplatePreset
    {
        public string Name { get; set; } = "";
        public string BgStartHex { get; set; } = "#0F172A";
        public string BgEndHex { get; set; } = "#1E293B";
        public string AccentHex { get; set; } = "#38BDF8";
        public SpinnerStyle Spinner { get; set; } = SpinnerStyle.OrbitingSmallDots;
        public int AutoAdvanceSeconds { get; set; } = 3;
        public string SubtitleText { get; set; } = "جاري تهيئة بيئة التشغيل...";
    }

    public class DesignerElementModel : INotifyPropertyChanged
    {
        private string _id = Guid.NewGuid().ToString("N")[..8];
        private ElementKind _kind;
        private string _text = "عنصر جديد";
        private double _x = 40;
        private double _y = 40;
        private double _width = 180;
        private double _height = 46;
        private string _normalStartHex = "#3B82F6";
        private string _normalEndHex = "#8B5CF6";
        private string _hoverHex = "#2563EB";
        private string _pressedHex = "#1D4ED8";
        private string _borderHex = "#CBD5E1";
        private double _borderThickness = 1;
        private double _cornerRadius = 8;
        private string _animationType = "ScalePulse";
        private string _imagePath = "";
        private string _fontFamilyName = "Segoe UI";
        private double _fontSize = 14;
        private bool _isBold = true;
        private bool _isOpaqueCapsule = false;
        private SpinnerStyle _spinnerStyle = SpinnerStyle.RotatingRing;

        public string Id { get => _id; set { _id = value; OnPropertyChanged(); } }
        public ElementKind Kind { get => _kind; set { _kind = value; OnPropertyChanged(); } }
        public string Text { get => _text; set { _text = value; OnPropertyChanged(); } }
        public double X { get => _x; set { _x = Math.Max(0, value); OnPropertyChanged(); } }
        public double Y { get => _y; set { _y = Math.Max(0, value); OnPropertyChanged(); } }
        public double Width { get => _width; set { _width = Math.Max(20, value); OnPropertyChanged(); } }
        public double Height { get => _height; set { _height = Math.Max(10, value); OnPropertyChanged(); } }
        public string NormalStartHex { get => _normalStartHex; set { _normalStartHex = value; OnPropertyChanged(); } }
        public string NormalEndHex { get => _normalEndHex; set { _normalEndHex = value; OnPropertyChanged(); } }
        public string HoverHex { get => _hoverHex; set { _hoverHex = value; OnPropertyChanged(); } }
        public string PressedHex { get => _pressedHex; set { _pressedHex = value; OnPropertyChanged(); } }
        public string BorderHex { get => _borderHex; set { _borderHex = value; OnPropertyChanged(); } }
        public double BorderThickness { get => _borderThickness; set { _borderThickness = value; OnPropertyChanged(); } }
        public double CornerRadius { get => _cornerRadius; set { _cornerRadius = value; OnPropertyChanged(); } }
        public string AnimationType { get => _animationType; set { _animationType = value; OnPropertyChanged(); } }
        public string ImagePath { get => _imagePath; set { _imagePath = value; OnPropertyChanged(); } }
        public string FontFamilyName { get => _fontFamilyName; set { _fontFamilyName = value; OnPropertyChanged(); } }
        public double FontSize { get => _fontSize; set { _fontSize = value; OnPropertyChanged(); } }
        public bool IsBold { get => _isBold; set { _isBold = value; OnPropertyChanged(); } }
        public bool IsOpaqueCapsule { get => _isOpaqueCapsule; set { _isOpaqueCapsule = value; OnPropertyChanged(); } }
        public SpinnerStyle SpinnerStyle { get => _spinnerStyle; set { _spinnerStyle = value; OnPropertyChanged(); } }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    public class InstallerScreenModel : INotifyPropertyChanged
    {
        private string _title = "شاشة الترحيب";
        private ScreenKind _kind = ScreenKind.Welcome;
        private string _bgStartHex = "#1E293B";
        private string _bgEndHex = "#0F172A";
        private string _primaryFont = "Segoe UI";
        private string _secondaryFont = "Tahoma";
        private int _autoAdvanceSeconds = 0;
        private string _sideImagePath = "";
        private string _backgroundImagePath = "";

        public string Title { get => _title; set { _title = value; OnPropertyChanged(); } }
        public ScreenKind Kind { get => _kind; set { _kind = value; OnPropertyChanged(); } }
        public string BgStartHex { get => _bgStartHex; set { _bgStartHex = value; OnPropertyChanged(); } }
        public string BgEndHex { get => _bgEndHex; set { _bgEndHex = value; OnPropertyChanged(); } }
        public string PrimaryFont { get => _primaryFont; set { _primaryFont = value; OnPropertyChanged(); } }
        public string SecondaryFont { get => _secondaryFont; set { _secondaryFont = value; OnPropertyChanged(); } }
        public int AutoAdvanceSeconds { get => _autoAdvanceSeconds; set { _autoAdvanceSeconds = Math.Max(0, value); OnPropertyChanged(); } }
        public string SideImagePath { get => _sideImagePath; set { _sideImagePath = value; OnPropertyChanged(); } }
        public string BackgroundImagePath { get => _backgroundImagePath; set { _backgroundImagePath = value; OnPropertyChanged(); } }

        public ObservableCollection<DesignerElementModel> Elements { get; set; } = new();

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    public class FileAssociationItem
    {
        public string Extension { get; set; } = ".myext";
        public string ProgId { get; set; } = "MyApp.Document";
        public string Description { get; set; } = "مستند البرنامج";
        public string IconPath { get; set; } = "{app}\\App.exe,0";
    }

    public class InstallFileEntry
    {
        public string SourcePath { get; set; } = "";
        public string DestDir { get; set; } = "{app}";
        public string Flags { get; set; } = "ignoreversion";
    }

    public class SetupProjectModel
    {
        public string ProjectName { get; set; } = "تطبيقي الاحترافي";
        public string AppVersion { get; set; } = "1.0.0";
        public string Publisher { get; set; } = "ALG Software";
        public string DefaultDirName { get; set; } = "{autopf}\\MyApp";
        public string OutputDir { get; set; } = "Output";
        public string OutputBaseFilename { get; set; } = "Setup_MyApp";
        public string SetupIconFile { get; set; } = "";
        public bool CreateDesktopIcon { get; set; } = true;
        public bool SupportArabicRTL { get; set; } = true;
        public bool SupportEnglishLTR { get; set; } = true;

        public string InnoWindowBgHex { get; set; } = "#1E293B";
        public string InnoTextColorHex { get; set; } = "#F8FAFC";
        public string InnoAccentButtonHex { get; set; } = "#3B82F6";
        public string InnoFontName { get; set; } = "Segoe UI";
        public int InnoFontSize { get; set; } = 10;

        public ObservableCollection<InstallFileEntry> Files { get; set; } = new();
        public ObservableCollection<FileAssociationItem> FileAssociations { get; set; } = new();
        public ObservableCollection<InstallerScreenModel> Screens { get; set; } = new();
    }

    public static class ForgePresetsLibrary
    {
        public static List<ButtonTemplatePreset> Get10ButtonTemplates() => new()
        {
            new() { Name = "1. جريديانت ملكي (Royal Blue-Violet)", NormalStartHex = "#2563EB", NormalEndHex = "#7C3AED", HoverHex = "#1D4ED8", PressedHex = "#1E3A8A", BorderHex = "#93C5FD", CornerRadius = 10, AnimationType = "ScalePulse" },
            new() { Name = "2. زمردي نيون (Emerald Tech)", NormalStartHex = "#059669", NormalEndHex = "#10B981", HoverHex = "#047857", PressedHex = "#065F46", BorderHex = "#6EE7B7", CornerRadius = 12, AnimationType = "GlowShift" },
            new() { Name = "3. غروب برتقالي (Sunset Fire)", NormalStartHex = "#EA580C", NormalEndHex = "#DB2777", HoverHex = "#C2410C", PressedHex = "#9A3412", BorderHex = "#FDBA74", CornerRadius = 20, AnimationType = "ScalePulse" },
            new() { Name = "4. ذهبي فاخر (Luxury Gold)", NormalStartHex = "#D97706", NormalEndHex = "#F59E0B", HoverHex = "#B45309", PressedHex = "#78350F", BorderHex = "#FDE68A", CornerRadius = 6, AnimationType = "Bounce" },
            new() { Name = "5. سماوي زجاجي (Cyber Cyan)", NormalStartHex = "#0284C7", NormalEndHex = "#06B6D4", HoverHex = "#0369A1", PressedHex = "#075985", BorderHex = "#67E8F9", CornerRadius = 14, AnimationType = "GlowShift" },
            new() { Name = "6. داكن معدني (Obsidian Steel)", NormalStartHex = "#334155", NormalEndHex = "#0F172A", HoverHex = "#475569", PressedHex = "#020617", BorderHex = "#94A3B8", CornerRadius = 8, AnimationType = "ScalePulse" },
            new() { Name = "7. قرمزي جريء (Crimson Alert)", NormalStartHex = "#DC2626", NormalEndHex = "#991B1B", HoverHex = "#B91C1C", PressedHex = "#7F1D1D", BorderHex = "#FCA5A5", CornerRadius = 10, AnimationType = "Bounce" },
            new() { Name = "8. بنفسجي سحري (Mystic Neon)", NormalStartHex = "#9333EA", NormalEndHex = "#EC4899", HoverHex = "#7E22CE", PressedHex = "#6B21A8", BorderHex = "#F0ABFC", CornerRadius = 24, AnimationType = "GlowShift" },
            new() { Name = "9. أبيض ناصع محدد (Clean Outline)", NormalStartHex = "#FFFFFF", NormalEndHex = "#F1F5F9", HoverHex = "#E2E8F0", PressedHex = "#CBD5E1", BorderHex = "#3B82F6", BorderThickness = 2, CornerRadius = 8, AnimationType = "ScalePulse" },
            new() { Name = "10. تدرج الشفق (Aurora Teal-Indigo)", NormalStartHex = "#14B8A6", NormalEndHex = "#4F46E5", HoverHex = "#0D9488", PressedHex = "#3730A3", BorderHex = "#5EEAD4", CornerRadius = 16, AnimationType = "GlowShift" }
        };

        public static List<SplashTemplatePreset> Get10SplashTemplates() => new()
        {
            new() { Name = "Splash 1: دائرة دوارة نيون (Pre-Install)", BgStartHex = "#0F172A", BgEndHex = "#1E1B4B", AccentHex = "#38BDF8", Spinner = SpinnerStyle.RotatingRing, AutoAdvanceSeconds = 3, SubtitleText = "جاري فحص النظام وتجهيز ملفات التثبيت..." },
            new() { Name = "Splash 2: نقاط مدارية صغيرة (Orbiting Dots)", BgStartHex = "#111827", BgEndHex = "#064E3B", AccentHex = "#10B981", Spinner = SpinnerStyle.OrbitingSmallDots, AutoAdvanceSeconds = 4, SubtitleText = "يرجى الانتظار لحظات..." },
            new() { Name = "Splash 3: قوس مزدوج سريع (Dual Arc)", BgStartHex = "#1E1B4B", BgEndHex = "#4C1D95", AccentHex = "#C084FC", Spinner = SpinnerStyle.DualArcSpinner, AutoAdvanceSeconds = 3, SubtitleText = "تحميل المكونات الأساسية..." },
            new() { Name = "Splash 4: شريط جريديانت متدرج (Linear Bar)", BgStartHex = "#090D16", BgEndHex = "#1E293B", AccentHex = "#F59E0B", Spinner = SpinnerStyle.LinearGradientBar, AutoAdvanceSeconds = 3, SubtitleText = "تهيئة معالج التثبيت..." },
            new() { Name = "Splash 5: دائرة مقسمة تقنية (Segmented Circle)", BgStartHex = "#18181B", BgEndHex = "#27272A", AccentHex = "#F43F5E", Spinner = SpinnerStyle.SegmentedCircle, AutoAdvanceSeconds = 3, SubtitleText = "التحقق من التوقيع الرقمي..." },
            new() { Name = "Splash 6: موجات نابضة (Post-Install)", BgStartHex = "#064E3B", BgEndHex = "#022C22", AccentHex = "#34D399", Spinner = SpinnerStyle.PulseWaveDots, AutoAdvanceSeconds = 4, SubtitleText = "جاري إنهاء الإعدادات وتسجيل الاختصارات..." },
            new() { Name = "Splash 7: أزرق سماوي حديث (Post-Install)", BgStartHex = "#0C4A6E", BgEndHex = "#082F49", AccentHex = "#7DD3FC", Spinner = SpinnerStyle.OrbitingSmallDots, AutoAdvanceSeconds = 3, SubtitleText = "تم التثبيت! جاري تحسين الأداء..." },
            new() { Name = "Splash 8: ذهبي ملكي (Post-Install)", BgStartHex = "#292524", BgEndHex = "#1C1917", AccentHex = "#FBBF24", Spinner = SpinnerStyle.RotatingRing, AutoAdvanceSeconds = 3, SubtitleText = "تطبيق التفضيلات النهائية..." },
            new() { Name = "Splash 9: أرجواني داكن (Pre/Post)", BgStartHex = "#2E1065", BgEndHex = "#0F172A", AccentHex = "#E879F9", Spinner = SpinnerStyle.DualArcSpinner, AutoAdvanceSeconds = 3, SubtitleText = "جاري المعالجة..." },
            new() { Name = "Splash 10: رمادي هندسي (Minimal Tech)", BgStartHex = "#1F2937", BgEndHex = "#111827", AccentHex = "#60A5FA", Spinner = SpinnerStyle.SegmentedCircle, AutoAdvanceSeconds = 2, SubtitleText = "استعداد للانطلاق..." }
        };

        public static List<string> Get12ScreenTemplateNames() => new()
        {
            "1. قالب كلاسيكي (Wizard Classic)",
            "2. قالب حديث مسطح (Modern Flat)",
            "3. قالب بسيط (Minimal)",
            "4. قالب شريط جانبي وبانر (Sidebar Banner)",
            "5. قالب داكن احترافي (Dark Pro)",
            "6. قالب الصفحة الواحدة (Single Page)",
            "7. قالب محمول (Portable Extractor)",
            "8. [جديد] قالب زجاجي شفاف (Glassmorphism Fluent)",
            "9. [جديد] قالب الألعاب والوسائط (Gaming & RGB Neon)",
            "10. [جديد] قالب الشركات والمؤسسات (Enterprise Clean)",
            "11. [جديد] قالب البطاقة العائمة (Floating Card Wizard)",
            "12. [جديد] قالب التدرج البنفسجي (Royal Gradient Suite)"
        };
    }

    public interface IInstallerBuildEngine
    {
        string EngineName { get; }
        string GenerateScript(SetupProjectModel project);
        Task<(bool Success, string OutputLog)> BuildAsync(SetupProjectModel project, string compilerExePath, Action<string> onLog);
    }

    public class InnoSetupBuildEngine : IInstallerBuildEngine
    {
        public string EngineName => "Inno Setup (ISCC.exe)";

        private static string HexToInnoBgr(string hex)
        {
            hex = hex.TrimStart('#');
            if (hex.Length == 6)
            {
                string r = hex[..2];
                string g = hex.Substring(2, 2);
                string b = hex.Substring(4, 2);
                return $"${b}{g}{r}";
            }
            return "$2B1E1E";
        }

        public string GenerateScript(SetupProjectModel p)
        {
            var sb = new StringBuilder();
            sb.AppendLine("; Generated automatically by ALG-SETUP FORGE");
            sb.AppendLine("[Setup]");
            sb.AppendLine($"AppName={p.ProjectName}");
            sb.AppendLine($"AppVersion={p.AppVersion}");
            sb.AppendLine($"AppPublisher={p.Publisher}");
            sb.AppendLine($"DefaultDirName={p.DefaultDirName}");
            sb.AppendLine($"OutputDir={p.OutputDir}");
            sb.AppendLine($"OutputBaseFilename={p.OutputBaseFilename}");
            sb.AppendLine("Compression=lzma2/ultra64");
            sb.AppendLine("SolidCompression=yes");
            sb.AppendLine("WizardStyle=modern");
            if (!string.IsNullOrWhiteSpace(p.SetupIconFile) && File.Exists(p.SetupIconFile))
                sb.AppendLine($"SetupIconFile={p.SetupIconFile}");
            if (p.FileAssociations.Count > 0)
                sb.AppendLine("ChangesAssociations=yes");

            sb.AppendLine("\n[Languages]");
            if (p.SupportEnglishLTR)
                sb.AppendLine("Name: \"english\"; MessagesFile: \"compiler:Default.isl\"");
            if (p.SupportArabicRTL)
                sb.AppendLine("Name: \"arabic\"; MessagesFile: \"compiler:Languages\\Arabic.isl\"");

            sb.AppendLine("\n[Files]");
            foreach (var f in p.Files)
            {
                sb.AppendLine($"Source: \"{f.SourcePath}\"; DestDir: \"{f.DestDir}\"; Flags: {f.Flags}");
            }

            if (p.FileAssociations.Count > 0)
            {
                sb.AppendLine("\n[Registry]");
                foreach (var assoc in p.FileAssociations)
                {
                    sb.AppendLine($"Root: HKA; Subkey: \"Software\\Classes\\{assoc.Extension}\\OpenWithProgids\"; ValueType: string; ValueName: \"{assoc.ProgId}\"; ValueData: \"\"; Flags: uninsdeletevalue");
                    sb.AppendLine($"Root: HKA; Subkey: \"Software\\Classes\\{assoc.ProgId}\"; ValueType: string; ValueName: \"\"; ValueData: \"{assoc.Description}\"; Flags: uninsdeletekey");
                    sb.AppendLine($"Root: HKA; Subkey: \"Software\\Classes\\{assoc.ProgId}\\DefaultIcon\"; ValueType: string; ValueName: \"\"; ValueData: \"{assoc.IconPath}\"");
                    sb.AppendLine($"Root: HKA; Subkey: \"Software\\Classes\\{assoc.ProgId}\\shell\\open\\command\"; ValueType: string; ValueName: \"\"; ValueData: \"\"\"{{app}}\\App.exe\"\" \"\"%1\"\"\"");
                }
            }

            sb.AppendLine("\n[Code]");
            sb.AppendLine("procedure InitializeWizard();");
            sb.AppendLine("begin");
            sb.AppendLine($"  WizardForm.Color := {HexToInnoBgr(p.InnoWindowBgHex)};");
            sb.AppendLine($"  WizardForm.Font.Name := '{p.InnoFontName}';");
            sb.AppendLine($"  WizardForm.Font.Size := {p.InnoFontSize};");
            sb.AppendLine($"  WizardForm.Font.Color := {HexToInnoBgr(p.InnoTextColorHex)};");
            sb.AppendLine($"  WizardForm.WelcomePage.Color := {HexToInnoBgr(p.InnoWindowBgHex)};");
            sb.AppendLine($"  WizardForm.InnerPage.Color := {HexToInnoBgr(p.InnoWindowBgHex)};");
            sb.AppendLine($"  WizardForm.FinishedPage.Color := {HexToInnoBgr(p.InnoWindowBgHex)};");
            sb.AppendLine("end;");

            return sb.ToString();
        }

        public async Task<(bool Success, string OutputLog)> BuildAsync(SetupProjectModel project, string compilerExePath, Action<string> onLog)
        {
            if (!File.Exists(compilerExePath))
            {
                string msg = $"[خطأ] لم يتم العثور على مترجم Inno Setup في المسار: {compilerExePath}";
                onLog(msg);
                return (false, msg);
            }

            string tempIss = System.IO.Path.Combine(System.IO.Path.GetTempPath(), $"forge_{Guid.NewGuid():N}.iss");
            await File.WriteAllTextAsync(tempIss, GenerateScript(project), Encoding.UTF8);
            onLog($"[INFO] تم توليد السكربت بنجاح: {tempIss}");

            return await RunProcessAsync(compilerExePath, $"\"{tempIss}\"", onLog);
        }

        internal static async Task<(bool Success, string OutputLog)> RunProcessAsync(string exe, string args, Action<string> onLog)
        {
            var sb = new StringBuilder();
            var psi = new ProcessStartInfo
            {
                FileName = exe,
                Arguments = args,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true,
                StandardOutputEncoding = Encoding.UTF8
            };

            using var proc = new Process { StartInfo = psi };
            proc.OutputDataReceived += (_, e) => { if (e.Data != null) { sb.AppendLine(e.Data); onLog(e.Data); } };
            proc.ErrorDataReceived += (_, e) => { if (e.Data != null) { sb.AppendLine("[ERR] " + e.Data); onLog("[ERR] " + e.Data); } };

            proc.Start();
            proc.BeginOutputReadLine();
            proc.BeginErrorReadLine();
            await proc.WaitForExitAsync();

            return (proc.ExitCode == 0, sb.ToString());
        }
    }

    public class NsisBuildEngine : IInstallerBuildEngine
    {
        public string EngineName => "NSIS (makensis.exe)";

        public string GenerateScript(SetupProjectModel p)
        {
            var sb = new StringBuilder();
            sb.AppendLine("; Generated by ALG-SETUP FORGE for NSIS");
            sb.AppendLine("!include \"MUI2.nsh\"");
            sb.AppendLine($"Name \"{p.ProjectName}\"");
            sb.AppendLine($"OutFile \"{p.OutputDir}\\{p.OutputBaseFilename}_NSIS.exe\"");
            sb.AppendLine($"InstallDir \"{p.DefaultDirName.Replace("{autopf}", "$PROGRAMFILES64")}\"");
            sb.AppendLine("!insertmacro MUI_PAGE_WELCOME");
            sb.AppendLine("!insertmacro MUI_PAGE_DIRECTORY");
            sb.AppendLine("!insertmacro MUI_PAGE_INSTFILES");
            sb.AppendLine("!insertmacro MUI_PAGE_FINISH");
            if (p.SupportArabicRTL) sb.AppendLine("!insertmacro MUI_LANGUAGE \"Arabic\"");
            if (p.SupportEnglishLTR) sb.AppendLine("!insertmacro MUI_LANGUAGE \"English\"");

            sb.AppendLine("\nSection \"MainSection\" SEC01");
            sb.AppendLine("  SetOutPath \"$INSTDIR\"");
            foreach (var f in p.Files)
            {
                sb.AppendLine($"  File \"{f.SourcePath}\"");
            }
            sb.AppendLine("SectionEnd");
            return sb.ToString();
        }

        public async Task<(bool Success, string OutputLog)> BuildAsync(SetupProjectModel project, string compilerExePath, Action<string> onLog)
        {
            if (!File.Exists(compilerExePath))
            {
                string msg = $"[خطأ] لم يتم العثور على makensis.exe في المسار: {compilerExePath}";
                onLog(msg);
                return (false, msg);
            }

            string tempNsi = System.IO.Path.Combine(System.IO.Path.GetTempPath(), $"forge_{Guid.NewGuid():N}.nsi");
            await File.WriteAllTextAsync(tempNsi, GenerateScript(project), Encoding.UTF8);
            onLog($"[INFO] تم توليد سكربت NSIS: {tempNsi}");
            return await InnoSetupBuildEngine.RunProcessAsync(compilerExePath, $"\"{tempNsi}\"", onLog);
        }
    }

    public class PeResourceAndUnpackerService
    {
        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        private static extern IntPtr BeginUpdateResource(string pFileName, [MarshalAs(UnmanagedType.Bool)] bool bDeleteExistingResources);

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        private static extern bool UpdateResource(IntPtr hUpdate, IntPtr lpType, IntPtr lpName, ushort wLanguage, byte[] lpData, uint cbData);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool EndUpdateResource(IntPtr hUpdate, [MarshalAs(UnmanagedType.Bool)] bool fDiscard);

        public string CreateSafeWorkingCopy(string originalExePath)
        {
            string dir = System.IO.Path.GetDirectoryName(originalExePath) ?? "";
            string name = System.IO.Path.GetFileNameWithoutExtension(originalExePath);
            string ext = System.IO.Path.GetExtension(originalExePath);
            string backupPath = System.IO.Path.Combine(dir, $"{name}_backup_{DateTime.Now:yyyyMMddHHmmss}{ext}");
            string patchedPath = System.IO.Path.Combine(dir, $"{name}_Modified{ext}");

            File.Copy(originalExePath, backupPath, true);
            File.Copy(originalExePath, patchedPath, true);
            return patchedPath;
        }

        public bool ReplaceStringResource(string targetExeCopy, ushort stringId, string newText)
        {
            IntPtr hUpdate = BeginUpdateResource(targetExeCopy, false);
            if (hUpdate == IntPtr.Zero) return false;
            byte[] data = Encoding.Unicode.GetBytes(newText);
            bool ok = UpdateResource(hUpdate, (IntPtr)6, (IntPtr)(stringId / 16 + 1), 1033, data, (uint)data.Length);
            return EndUpdateResource(hUpdate, !ok) && ok;
        }

        public async Task<(string DetectedType, string ExtractedFolder, string Log)> UnpackInstallerAsync(
            string installerPath, string innoExtractExe, string sevenZipExe, Action<string> onLog)
        {
            string outDir = System.IO.Path.Combine(System.IO.Path.GetTempPath(), $"Unpacked_{System.IO.Path.GetFileNameWithoutExtension(installerPath)}_{Guid.NewGuid():N}"[..32]);
            Directory.CreateDirectory(outDir);

            byte[] headerBytes = await File.ReadAllBytesAsync(installerPath);
            string asciiSample = Encoding.ASCII.GetString(headerBytes.Take(Math.Min(headerBytes.Length, 250_000)).ToArray());

            if (asciiSample.Contains("Inno Setup", StringComparison.OrdinalIgnoreCase))
            {
                onLog("[كشف تلقائي] نوع المثبت: Inno Setup");
                if (!File.Exists(innoExtractExe)) return ("Inno Setup", outDir, "أداة innoextract.exe غير موجودة في مجلد الأدوات.");
                var res = await InnoSetupBuildEngine.RunProcessAsync(innoExtractExe, $"\"{installerPath}\" -d \"{outDir}\"", onLog);
                return ("Inno Setup", outDir, res.OutputLog);
            }
            else if (asciiSample.Contains("Nullsoft", StringComparison.OrdinalIgnoreCase) || installerPath.EndsWith(".msi", StringComparison.OrdinalIgnoreCase))
            {
                string type = installerPath.EndsWith(".msi", StringComparison.OrdinalIgnoreCase) ? "Windows Installer (MSI)" : "NSIS Installer";
                onLog($"[كشف تلقائي] نوع المثبت: {type}");
                if (!File.Exists(sevenZipExe)) return (type, outDir, "أداة 7z.exe غير موجودة في مجلد الأدوات.");
                var res = await InnoSetupBuildEngine.RunProcessAsync(sevenZipExe, $"x \"{installerPath}\" -o\"{outDir}\" -y", onLog);
                return (type, outDir, res.OutputLog);
            }

            return ("غير مدعوم / محمي", outDir, "المثبت مشفر أو بصيغة غير قياسية. يمكنك تعديل الـ Resources الخارجية فقط بأمان.");
        }

        public SetupProjectModel ImportScriptToProject(string scriptPath)
        {
            var proj = new SetupProjectModel();
            string content = File.ReadAllText(scriptPath);
            var appNameMatch = Regex.Match(content, @"AppName\s*=\s*(.+)");
            if (appNameMatch.Success) proj.ProjectName = appNameMatch.Groups[1].Value.Trim();
            var verMatch = Regex.Match(content, @"AppVersion\s*=\s*(.+)");
            if (verMatch.Success) proj.AppVersion = verMatch.Groups[1].Value.Trim();
            return proj;
        }
    }

    public class InteractiveScreenCanvas : Canvas
    {
        public event Action<DesignerElementModel?>? ElementSelected;
        private DesignerElementModel? _selectedModel;
        private FrameworkElement? _selectedVisual;
        private Point _dragStart;
        private bool _isDragging;
        private readonly Border _selectionBox;
        private readonly Thumb _resizeBottomRight;

        public InteractiveScreenCanvas()
        {
            ClipToBounds = true;
            Background = Brushes.Transparent;

            _selectionBox = new Border
            {
                BorderBrush = new SolidColorBrush(Color.FromRgb(56, 189, 248)),
                BorderThickness = new Thickness(2),
                Visibility = Visibility.Collapsed,
                IsHitTestVisible = false
            };

            _resizeBottomRight = new Thumb
            {
                Width = 14,
                Height = 14,
                Cursor = Cursors.SizeNWSE,
                Visibility = Visibility.Collapsed,
                Template = CreateThumbTemplate()
            };

            _resizeBottomRight.DragDelta += (_, e) =>
            {
                if (_selectedModel == null || _selectedVisual == null) return;
                _selectedModel.Width += e.HorizontalChange;
                _selectedModel.Height += e.VerticalChange;
                _selectedVisual.Width = _selectedModel.Width;
                _selectedVisual.Height = _selectedModel.Height;
                UpdateAdornerBounds();
            };

            MouseLeftButtonDown += (_, e) =>
            {
                if (e.Source == this)
                {
                    SelectElement(null, null);
                }
            };
        }

        private ControlTemplate CreateThumbTemplate()
        {
            string xaml = @"<ControlTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'>
                <Ellipse Fill='#38BDF8' Stroke='#FFFFFF' StrokeThickness='2'/>
            </ControlTemplate>";
            return (ControlTemplate)XamlReader.Parse(xaml);
        }

        public void RenderScreen(InstallerScreenModel screen, bool isLiveInteractivePreview)
        {
            Children.Clear();
            _selectedVisual = null;

            Background = CreateLinearBrush(screen.BgStartHex, screen.BgEndHex);

            if (!string.IsNullOrEmpty(screen.BackgroundImagePath) && File.Exists(screen.BackgroundImagePath))
            {
                var bgImg = new Image
                {
                    Source = new BitmapImage(new Uri(screen.BackgroundImagePath)),
                    Stretch = Stretch.UniformToFill,
                    Width = ActualWidth > 0 ? ActualWidth : 760,
                    Height = ActualHeight > 0 ? ActualHeight : 480,
                    Opacity = 0.35
                };
                Children.Add(bgImg);
            }

            if (!string.IsNullOrEmpty(screen.SideImagePath) && File.Exists(screen.SideImagePath))
            {
                var sideImg = new Image
                {
                    Source = new BitmapImage(new Uri(screen.SideImagePath)),
                    Stretch = Stretch.UniformToFill,
                    Width = 210,
                    Height = ActualHeight > 0 ? ActualHeight : 480
                };
                SetLeft(sideImg, 0);
                SetTop(sideImg, 0);
                Children.Add(sideImg);
            }

            foreach (var el in screen.Elements)
            {
                FrameworkElement visual = BuildVisualForElement(el, isLiveInteractivePreview);
                visual.Width = el.Width;
                visual.Height = el.Height;
                SetLeft(visual, el.X);
                SetTop(visual, el.Y);

                if (!isLiveInteractivePreview)
                {
                    AttachDesignerHandlers(visual, el);
                }

                Children.Add(visual);
            }

            Children.Add(_selectionBox);
            Children.Add(_resizeBottomRight);
            _selectionBox.Visibility = Visibility.Collapsed;
            _resizeBottomRight.Visibility = Visibility.Collapsed;
        }

        private void AttachDesignerHandlers(FrameworkElement visual, DesignerElementModel model)
        {
            visual.Cursor = Cursors.SizeAll;
            visual.PreviewMouseLeftButtonDown += (_, e) =>
            {
                SelectElement(model, visual);
                _isDragging = true;
                _dragStart = e.GetPosition(this);
                visual.CaptureMouse();
                e.Handled = true;
            };

            visual.PreviewMouseMove += (_, e) =>
            {
                if (!_isDragging || _selectedModel != model) return;
                Point current = e.GetPosition(this);
                double dx = current.X - _dragStart.X;
                double dy = current.Y - _dragStart.Y;
                model.X += dx;
                model.Y += dy;
                SetLeft(visual, model.X);
                SetTop(visual, model.Y);
                _dragStart = current;
                UpdateAdornerBounds();
            };

            visual.PreviewMouseLeftButtonUp += (_, _) =>
            {
                _isDragging = false;
                visual.ReleaseMouseCapture();
            };
        }

        public void SelectElement(DesignerElementModel? model, FrameworkElement? visual)
        {
            _selectedModel = model;
            _selectedVisual = visual;
            ElementSelected?.Invoke(model);
            UpdateAdornerBounds();
        }

        public void UpdateAdornerBounds()
        {
            if (_selectedModel == null || _selectedVisual == null)
            {
                _selectionBox.Visibility = Visibility.Collapsed;
                _resizeBottomRight.Visibility = Visibility.Collapsed;
                return;
            }

            _selectionBox.Visibility = Visibility.Visible;
            _selectionBox.Width = _selectedModel.Width + 4;
            _selectionBox.Height = _selectedModel.Height + 4;
            SetLeft(_selectionBox, _selectedModel.X - 2);
            SetTop(_selectionBox, _selectedModel.Y - 2);

            _resizeBottomRight.Visibility = Visibility.Visible;
            SetLeft(_resizeBottomRight, _selectedModel.X + _selectedModel.Width - 7);
            SetTop(_resizeBottomRight, _selectedModel.Y + _selectedModel.Height - 7);
        }

        private FrameworkElement BuildVisualForElement(DesignerElementModel el, bool isLive)
        {
            switch (el.Kind)
            {
                case ElementKind.Button:
                    return BuildCustomGradientButton(el, isLive);

                case ElementKind.ProgressSpinner:
                    return BuildAnimatedSpinner(el);

                case ElementKind.Logo:
                case ElementKind.Icon:
                case ElementKind.Image:
                case ElementKind.SideBanner:
                    if (!string.IsNullOrEmpty(el.ImagePath) && File.Exists(el.ImagePath))
                    {
                        return new Border
                        {
                            CornerRadius = new CornerRadius(el.CornerRadius),
                            ClipToBounds = true,
                            Child = new Image { Source = new BitmapImage(new Uri(el.ImagePath)), Stretch = Stretch.UniformToFill }
                        };
                    }
                    return new Border
                    {
                        Background = CreateLinearBrush("#1E293B", "#334155"),
                        BorderBrush = new SolidColorBrush(Color.FromRgb(56, 189, 248)),
                        BorderThickness = new Thickness(1.5),
                        CornerRadius = new CornerRadius(el.CornerRadius),
                        Child = new TextBlock
                        {
                            Text = $"🖼️ {el.Text}\n(ارفع صورة من الخصائص)",
                            Foreground = Brushes.White,
                            FontWeight = FontWeights.Bold,
                            TextAlignment = TextAlignment.Center,
                            VerticalAlignment = VerticalAlignment.Center,
                            HorizontalAlignment = HorizontalAlignment.Center
                        }
                    };

                case ElementKind.Line:
                    return new Border
                    {
                        Background = CreateLinearBrush(el.NormalStartHex, el.NormalEndHex),
                        CornerRadius = new CornerRadius(2)
                    };

                case ElementKind.HeaderBanner:
                case ElementKind.FooterBanner:
                    return new Border
                    {
                        Background = CreateLinearBrush(el.NormalStartHex, el.NormalEndHex),
                        BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(el.BorderHex)),
                        BorderThickness = new Thickness(el.BorderThickness),
                        CornerRadius = new CornerRadius(el.CornerRadius),
                        Child = new TextBlock
                        {
                            Text = el.Text,
                            Foreground = Brushes.White,
                            FontFamily = new FontFamily(el.FontFamilyName),
                            FontSize = el.FontSize,
                            FontWeight = FontWeights.Bold,
                            VerticalAlignment = VerticalAlignment.Center,
                            Margin = new Thickness(16, 0, 16, 0)
                        }
                    };

                case ElementKind.Heading:
                case ElementKind.Text:
                default:
                    var tb = new TextBlock
                    {
                        Text = el.Text,
                        Foreground = Brushes.White,
                        FontFamily = new FontFamily(el.FontFamilyName),
                        FontSize = el.FontSize,
                        FontWeight = el.IsBold ? FontWeights.Bold : FontWeights.Normal,
                        VerticalAlignment = VerticalAlignment.Center,
                        HorizontalAlignment = HorizontalAlignment.Center,
                        TextWrapping = TextWrapping.Wrap
                    };

                    if (el.IsOpaqueCapsule || el.Kind == ElementKind.Heading)
                    {
                        return new Border
                        {
                            Background = CreateLinearBrush(el.NormalStartHex, el.NormalEndHex),
                            BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(el.BorderHex)),
                            BorderThickness = new Thickness(el.BorderThickness),
                            CornerRadius = new CornerRadius(el.CornerRadius > 0 ? el.CornerRadius : 18),
                            Padding = new Thickness(14, 6, 14, 6),
                            Child = tb
                        };
                    }
                    return tb;
            }
        }

        private FrameworkElement BuildCustomGradientButton(DesignerElementModel el, bool isLive)
        {
            var normalBrush = CreateLinearBrush(el.NormalStartHex, el.NormalEndHex);
            var hoverBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(el.HoverHex));
            var pressedBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(el.PressedHex));

            var btn = new Border
            {
                Background = normalBrush,
                BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(el.BorderHex)),
                BorderThickness = new Thickness(el.BorderThickness),
                CornerRadius = new CornerRadius(el.CornerRadius),
                RenderTransformOrigin = new Point(0.5, 0.5),
                RenderTransform = new ScaleTransform(1.0, 1.0),
                Child = new TextBlock
                {
                    Text = el.Text,
                    Foreground = Brushes.White,
                    FontFamily = new FontFamily(el.FontFamilyName),
                    FontSize = el.FontSize,
                    FontWeight = FontWeights.Bold,
                    VerticalAlignment = VerticalAlignment.Center,
                    HorizontalAlignment = HorizontalAlignment.Center
                }
            };

            btn.MouseEnter += (_, _) =>
            {
                btn.Background = hoverBrush;
                if (el.AnimationType == "ScalePulse" || el.AnimationType == "Bounce")
                {
                    var anim = new DoubleAnimation(1.06, TimeSpan.FromMilliseconds(160));
                    ((ScaleTransform)btn.RenderTransform).BeginAnimation(ScaleTransform.ScaleXProperty, anim);
                    ((ScaleTransform)btn.RenderTransform).BeginAnimation(ScaleTransform.ScaleYProperty, anim);
                }
            };

            btn.MouseLeave += (_, _) =>
            {
                btn.Background = normalBrush;
                var anim = new DoubleAnimation(1.0, TimeSpan.FromMilliseconds(160));
                ((ScaleTransform)btn.RenderTransform).BeginAnimation(ScaleTransform.ScaleXProperty, anim);
                ((ScaleTransform)btn.RenderTransform).BeginAnimation(ScaleTransform.ScaleYProperty, anim);
            };

            btn.MouseLeftButtonDown += (_, _) =>
            {
                if (isLive) btn.Background = pressedBrush;
            };

            btn.MouseLeftButtonUp += (_, _) =>
            {
                if (isLive) btn.Background = hoverBrush;
            };

            return btn;
        }

        private FrameworkElement BuildAnimatedSpinner(DesignerElementModel el)
        {
            var accent = (Color)ColorConverter.ConvertFromString(el.NormalStartHex);
            var accent2 = (Color)ColorConverter.ConvertFromString(el.NormalEndHex);

            if (el.SpinnerStyle == SpinnerStyle.LinearGradientBar)
            {
                return new ProgressBar
                {
                    IsIndeterminate = true,
                    Foreground = CreateLinearBrush(el.NormalStartHex, el.NormalEndHex),
                    Background = new SolidColorBrush(Color.FromArgb(60, 255, 255, 255)),
                    BorderThickness = new Thickness(0)
                };
            }

            if (el.SpinnerStyle == SpinnerStyle.OrbitingSmallDots || el.SpinnerStyle == SpinnerStyle.PulseWaveDots)
            {
                var host = new Canvas { Width = 64, Height = 64, RenderTransformOrigin = new Point(0.5, 0.5) };
                var rotate = new RotateTransform(0);
                host.RenderTransform = rotate;

                int dotCount = 8;
                for (int i = 0; i < dotCount; i++)
                {
                    double angle = i * (2 * Math.PI / dotCount);
                    double radius = 22;
                    double dotSize = 5 + (i % 3) * 2;
                    var dot = new Ellipse
                    {
                        Width = dotSize,
                        Height = dotSize,
                        Fill = new SolidColorBrush(i % 2 == 0 ? accent : accent2),
                        Opacity = 0.35 + (0.65 * i / dotCount)
                    };
                    SetLeft(dot, 32 + radius * Math.Cos(angle) - dotSize / 2);
                    SetTop(dot, 32 + radius * Math.Sin(angle) - dotSize / 2);
                    host.Children.Add(dot);
                }

                var spinAnim = new DoubleAnimation(0, 360, TimeSpan.FromSeconds(1.4)) { RepeatBehavior = RepeatBehavior.Forever };
                rotate.BeginAnimation(RotateTransform.AngleProperty, spinAnim);
                return host;
            }

            var ring = new Ellipse
            {
                Width = 56,
                Height = 56,
                Stroke = CreateLinearBrush(el.NormalStartHex, el.NormalEndHex),
                StrokeThickness = 5,
                StrokeDashArray = el.SpinnerStyle == SpinnerStyle.SegmentedCircle
                    ? new DoubleCollection { 2, 1.5 }
                    : new DoubleCollection { 8, 4 },
                RenderTransformOrigin = new Point(0.5, 0.5)
            };
            var ringRotate = new RotateTransform(0);
            ring.RenderTransform = ringRotate;
            ringRotate.BeginAnimation(RotateTransform.AngleProperty,
                new DoubleAnimation(0, 360, TimeSpan.FromSeconds(1.1)) { RepeatBehavior = RepeatBehavior.Forever });

            return ring;
        }

        public static LinearGradientBrush CreateLinearBrush(string startHex, string endHex)
        {
            Color c1 = (Color)ColorConverter.ConvertFromString(startHex);
            Color c2 = (Color)ColorConverter.ConvertFromString(endHex);
            return new LinearGradientBrush(c1, c2, new Point(0, 0), new Point(1, 1));
        }
    }

    public class App : Application
    {
        [STAThread]
        public static void Main()
        {
            var app = new App();
            app.Run(new MainWindow());
        }
    }

    public class MainWindow : Window
    {
        private readonly SetupProjectModel _project = new();
        private readonly InnoSetupBuildEngine _innoEngine = new();
        private readonly NsisBuildEngine _nsisEngine = new();
        private readonly PeResourceAndUnpackerService _peService = new();

        private int _currentThemeIndex = 0;
        private readonly List<(string Name, string HeaderStart, string HeaderEnd, string BgMain, string CardBg)> _themes = new()
        {
            ("1. المحيط الملكي (Royal Ocean)", "#1E3A8A", "#6D28D9", "#0F172A", "#1E293B"),
            ("2. الزمرد الرقمي (Cyber Emerald)", "#065F46", "#0D9488", "#091512", "#112621"),
            ("3. غروب الياقوت (Crimson Sunset)", "#991B1B", "#C2410C", "#180C0C", "#291515"),
            ("4. الذهب الداكن (Obsidian Gold)", "#78350F", "#B45309", "#12100E", "#1F1B17"),
            ("5. السماء الفاتحة (Clean Daylight)", "#2563EB", "#0284C7", "#F1F5F9", "#FFFFFF")
        };

        private Border _headerBanner = null!;
        private Border _footerBanner = null!;
        private Grid _rootGrid = null!;
        private InteractiveScreenCanvas _designerCanvas = null!;
        private InstallerScreenModel _activeScreen = null!;
        private DesignerElementModel? _selectedElement;
        private StackPanel _propertiesHost = null!;
        private TextBox _logOutputBox = null!;
        private CheckBox _livePreviewToggle = null!;
        private ComboBox _screenSelector = null!;

        private readonly string _isccPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Tools", "InnoSetup", "ISCC.exe");
        private readonly string _nsisPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Tools", "NSIS", "makensis.exe");
        private readonly string _innoExtractPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Tools", "innoextract", "innoextract.exe");
        private readonly string _sevenZipPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Tools", "7Zip", "7z.exe");

        public MainWindow()
        {
            Title = "باني المثبتات الاحترافي — ALG-SETUP FORGE";
            Width = 1420;
            Height = 880;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            FlowDirection = FlowDirection.RightToLeft;
            FontFamily = new FontFamily("Segoe UI");
            FontWeight = FontWeights.Bold;

            InitializeDefaultScreens();
            BuildShellLayout();
            ApplyTheme(0);
        }

        private void InitializeDefaultScreens()
        {
            var preSplash = new InstallerScreenModel
            {
                Title = "شاشة Splash قبل التثبيت",
                Kind = ScreenKind.PreInstallSplash,
                BgStartHex = "#0F172A",
                BgEndHex = "#1E1B4B",
                AutoAdvanceSeconds = 3
            };
            preSplash.Elements.Add(new DesignerElementModel { Kind = ElementKind.Heading, Text = "مرحباً بك في معالج تثبيت البرنامج", X = 180, Y = 60, Width = 400, Height = 48, IsOpaqueCapsule = true, NormalStartHex = "#2563EB", NormalEndHex = "#7C3AED" });
            preSplash.Elements.Add(new DesignerElementModel { Kind = ElementKind.ProgressSpinner, Text = "Spinner", X = 345, Y = 190, Width = 70, Height = 70, SpinnerStyle = SpinnerStyle.OrbitingSmallDots, NormalStartHex = "#38BDF8", NormalEndHex = "#A855F7" });
            preSplash.Elements.Add(new DesignerElementModel { Kind = ElementKind.Text, Text = "جاري فحص المتطلبات وتهيئة الملفات...", X = 210, Y = 290, Width = 340, Height = 36, IsOpaqueCapsule = false });

            var welcome = new InstallerScreenModel
            {
                Title = "شاشة الترحيب الرئيسية (Welcome)",
                Kind = ScreenKind.Welcome,
                BgStartHex = "#1E293B",
                BgEndHex = "#0F172A"
            };
            welcome.Elements.Add(new DesignerElementModel { Kind = ElementKind.HeaderBanner, Text = "معالج التثبيت الاحترافي — الإصدار 1.0", X = 0, Y = 0, Width = 760, Height = 58, NormalStartHex = "#1D4ED8", NormalEndHex = "#6D28D9", CornerRadius = 0 });
            welcome.Elements.Add(new DesignerElementModel { Kind = ElementKind.Heading, Text = "تثبيت تطبيقي الاحترافي على جهازك", X = 190, Y = 110, Width = 380, Height = 50, IsOpaqueCapsule = true, NormalStartHex = "#0284C7", NormalEndHex = "#4F46E5" });
            welcome.Elements.Add(new DesignerElementModel { Kind = ElementKind.Button, Text = "التالي >", X = 40, Y = 415, Width = 140, Height = 44, NormalStartHex = "#2563EB", NormalEndHex = "#7C3AED", HoverHex = "#1D4ED8", PressedHex = "#1E3A8A" });
            welcome.Elements.Add(new DesignerElementModel { Kind = ElementKind.FooterBanner, Text = "ALG-SETUP FORGE Engine", X = 0, Y = 405, Width = 760, Height = 65, NormalStartHex = "#1D4ED8", NormalEndHex = "#6D28D9", CornerRadius = 0 });

            var postSplash = new InstallerScreenModel
            {
                Title = "شاشة Splash بعد التثبيت",
                Kind = ScreenKind.PostInstallSplash,
                BgStartHex = "#064E3B",
                BgEndHex = "#022C22",
                AutoAdvanceSeconds = 3
            };
            postSplash.Elements.Add(new DesignerElementModel { Kind = ElementKind.Heading, Text = "اكتمل التثبيت بنجاح! جاري التشغيل...", X = 180, Y = 70, Width = 400, Height = 48, IsOpaqueCapsule = true, NormalStartHex = "#059669", NormalEndHex = "#10B981" });
            postSplash.Elements.Add(new DesignerElementModel { Kind = ElementKind.ProgressSpinner, Text = "PostSpinner", X = 345, Y = 190, Width = 70, Height = 70, SpinnerStyle = SpinnerStyle.RotatingRing, NormalStartHex = "#34D399", NormalEndHex = "#38BDF8" });

            _project.Screens.Add(preSplash);
            _project.Screens.Add(welcome);
            _project.Screens.Add(postSplash);
            _activeScreen = welcome;
        }

        private void BuildShellLayout()
        {
            _rootGrid = new Grid();
            _rootGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(82) });
            _rootGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            _rootGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(44) });

            _headerBanner = new Border { Padding = new Thickness(24, 10, 24, 10) };
            var headerDock = new DockPanel();

            var brandStack = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            brandStack.Children.Add(new TextBlock
            {
                Text = "⚡ باني المثبتات الاحترافي — ALG-SETUP FORGE",
                FontSize = 21,
                Foreground = Brushes.White,
                VerticalAlignment = VerticalAlignment.Center
            });

            var magicThemeBtn = CreateGradientButton("✨ زر الثيم السحري (5 ثيمات)", "#F59E0B", "#EC4899");
            magicThemeBtn.Margin = new Thickness(12, 0, 0, 0);
            magicThemeBtn.Click += (_, _) =>
            {
                _currentThemeIndex = (_currentThemeIndex + 1) % _themes.Count;
                ApplyTheme(_currentThemeIndex);
                Log($"[الثيم السحري] تم التبديل إلى: {_themes[_currentThemeIndex].Name}");
            };

            var buildInnoBtn = CreateGradientButton("🚀 بناء Setup.exe (ISCC)", "#10B981", "#059669");
            buildInnoBtn.Margin = new Thickness(10, 0, 0, 0);
            buildInnoBtn.Click += async (_, _) => await ExecuteBuildAsync(_innoEngine, _isccPath);

            var buildNsisBtn = CreateGradientButton("📦 بناء NSIS (makensis)", "#3B82F6", "#6366F1");
            buildNsisBtn.Margin = new Thickness(10, 0, 0, 0);
            buildNsisBtn.Click += async (_, _) => await ExecuteBuildAsync(_nsisEngine, _nsisPath);

            var actionsPanel = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Left };
            actionsPanel.Children.Add(buildInnoBtn);
            actionsPanel.Children.Add(buildNsisBtn);
            actionsPanel.Children.Add(magicThemeBtn);

            DockPanel.SetDock(brandStack, Dock.Right);
            DockPanel.SetDock(actionsPanel, Dock.Left);
            headerDock.Children.Add(brandStack);
            headerDock.Children.Add(actionsPanel);
            _headerBanner.Child = headerDock;
            Grid.SetRow(_headerBanner, 0);
            _rootGrid.Children.Add(_headerBanner);

            var mainTabs = new TabControl
            {
                Margin = new Thickness(12),
                Background = Brushes.Transparent,
                BorderThickness = new Thickness(0)
            };

            mainTabs.Items.Add(new TabItem { Header = "🎨 مصمم الشاشات والمعاينة الحية", Content = BuildDesignerTab() });
            mainTabs.Items.Add(new TabItem { Header = "🛠️ محرر Resources (EXE / DLL)", Content = BuildPeResourceTab() });
            mainTabs.Items.Add(new TabItem { Header = "🔍 محلل المثبتات وإعادة البناء (Inno/NSIS/MSI)", Content = BuildUnpackerTab() });
            mainTabs.Items.Add(new TabItem { Header = "⚙️ الإعدادات وربط الملفات والتصدير", Content = BuildSettingsAndExportTab() });

            Grid.SetRow(mainTabs, 1);
            _rootGrid.Children.Add(mainTabs);

            _footerBanner = new Border { Padding = new Thickness(20, 6, 20, 6) };
            var footerText = new TextBlock
            {
                Text = "ALG-SETUP FORGE v1.0 | ترخيص مجاني 100% | جاهز للبناء التلقائي عبر GitHub Actions (Portable ZIP + Setup.exe)",
                Foreground = Brushes.White,
                FontSize = 12,
                VerticalAlignment = VerticalAlignment.Center
            };
            _footerBanner.Child = footerText;
            Grid.SetRow(_footerBanner, 2);
            _rootGrid.Children.Add(_footerBanner);

            Content = _rootGrid;
        }

        private UIElement BuildDesignerTab()
        {
            var grid = new Grid { Margin = new Thickness(0, 8, 0, 0) };
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(270) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(310) });

            var leftScroll = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
            var leftPanel = new StackPanel { Margin = new Thickness(6) };

            leftPanel.Children.Add(CreateOpaqueSectionTitle("➕ إضافة عناصر للشاشة"));
            var addCombo = new ComboBox { Margin = new Thickness(0, 6, 0, 6), Height = 36 };
            foreach (ElementKind kind in Enum.GetValues(typeof(ElementKind)))
                addCombo.Items.Add(kind);
            addCombo.SelectedIndex = 0;

            var addBtn = CreateGradientButton("إضافة العنصر المختار للشاشة", "#2563EB", "#7C3AED");
            addBtn.Click += (_, _) =>
            {
                if (addCombo.SelectedItem is ElementKind k)
                {
                    var newEl = new DesignerElementModel
                    {
                        Kind = k,
                        Text = k == ElementKind.Button ? "زر جديد" : k.ToString(),
                        X = 80,
                        Y = 120,
                        Width = k == ElementKind.Line ? 300 : (k == ElementKind.HeaderBanner || k == ElementKind.FooterBanner ? 760 : 180),
                        Height = k == ElementKind.Line ? 6 : (k == ElementKind.ProgressSpinner ? 68 : 46),
                        IsOpaqueCapsule = k == ElementKind.Heading
                    };
                    _activeScreen.Elements.Add(newEl);
                    RefreshDesignerCanvas();
                }
            };
            leftPanel.Children.Add(addCombo);
            leftPanel.Children.Add(addBtn);

            leftPanel.Children.Add(CreateOpaqueSectionTitle("🔘 10 قوالب أزرار جاهزة"));
            var btnPresetCombo = new ComboBox { Margin = new Thickness(0, 6, 0, 6), Height = 34, DisplayMemberPath = "Name" };
            foreach (var bp in ForgePresetsLibrary.Get10ButtonTemplates()) btnPresetCombo.Items.Add(bp);
            btnPresetCombo.SelectedIndex = 0;

            var applyBtnPreset = CreateGradientButton("إدراج زر بالقالب المختار", "#0284C7", "#4F46E5");
            applyBtnPreset.Click += (_, _) =>
            {
                if (btnPresetCombo.SelectedItem is ButtonTemplatePreset bp)
                {
                    _activeScreen.Elements.Add(new DesignerElementModel
                    {
                        Kind = ElementKind.Button,
                        Text = "تثبيت الآن",
                        X = 120,
                        Y = 220,
                        Width = 170,
                        Height = 46,
                        NormalStartHex = bp.NormalStartHex,
                        NormalEndHex = bp.NormalEndHex,
                        HoverHex = bp.HoverHex,
                        PressedHex = bp.PressedHex,
                        BorderHex = bp.BorderHex,
                        BorderThickness = bp.BorderThickness,
                        CornerRadius = bp.CornerRadius,
                        AnimationType = bp.AnimationType
                    });
                    RefreshDesignerCanvas();
                }
            };
            leftPanel.Children.Add(btnPresetCombo);
            leftPanel.Children.Add(applyBtnPreset);

            leftPanel.Children.Add(CreateOpaqueSectionTitle("⏳ 10 قوالب شاشات Splash"));
            var splashCombo = new ComboBox { Margin = new Thickness(0, 6, 0, 6), Height = 34, DisplayMemberPath = "Name" };
            foreach (var sp in ForgePresetsLibrary.Get10SplashTemplates()) splashCombo.Items.Add(sp);
            splashCombo.SelectedIndex = 0;

            var createSplashBtn = CreateGradientButton("إنشاء شاشة Splash من القالب", "#059669", "#10B981");
            createSplashBtn.Click += (_, _) =>
            {
                if (splashCombo.SelectedItem is SplashTemplatePreset sp)
                {
                    var scr = new InstallerScreenModel
                    {
                        Title = sp.Name,
                        Kind = ScreenKind.PreInstallSplash,
                        BgStartHex = sp.BgStartHex,
                        BgEndHex = sp.BgEndHex,
                        AutoAdvanceSeconds = sp.AutoAdvanceSeconds
                    };
                    scr.Elements.Add(new DesignerElementModel { Kind = ElementKind.Heading, Text = sp.Name, X = 180, Y = 60, Width = 400, Height = 46, IsOpaqueCapsule = true, NormalStartHex = sp.AccentHex, NormalEndHex = "#1E293B" });
                    scr.Elements.Add(new DesignerElementModel { Kind = ElementKind.ProgressSpinner, Text = "Spinner", X = 345, Y = 180, Width = 70, Height = 70, SpinnerStyle = sp.Spinner, NormalStartHex = sp.AccentHex, NormalEndHex = "#FFFFFF" });
                    scr.Elements.Add(new DesignerElementModel { Kind = ElementKind.Text, Text = sp.SubtitleText, X = 200, Y = 280, Width = 360, Height = 36 });
                    _project.Screens.Add(scr);
                    _screenSelector.SelectedItem = scr;
                }
            };
            leftPanel.Children.Add(splashCombo);
            leftPanel.Children.Add(createSplashBtn);

            leftPanel.Children.Add(CreateOpaqueSectionTitle("🖥️ 12 قالب شاشة جاهز"));
            var screenTplCombo = new ComboBox { Margin = new Thickness(0, 6, 0, 6), Height = 34 };
            foreach (var name in ForgePresetsLibrary.Get12ScreenTemplateNames()) screenTplCombo.Items.Add(name);
            screenTplCombo.SelectedIndex = 0;
            leftPanel.Children.Add(screenTplCombo);

            leftScroll.Content = leftPanel;
            Grid.SetColumn(leftScroll, 0);
            grid.Children.Add(leftScroll);

            var centerDock = new DockPanel { Margin = new Thickness(8, 0, 8, 0) };
            var topToolbar = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 8) };

            _screenSelector = new ComboBox { Width = 250, Height = 34, ItemsSource = _project.Screens, DisplayMemberPath = "Title", SelectedItem = _activeScreen };
            _screenSelector.SelectionChanged += (_, _) =>
            {
                if (_screenSelector.SelectedItem is InstallerScreenModel s)
                {
                    _activeScreen = s;
                    RefreshDesignerCanvas();
                    BuildPropertiesPanel(null);
                }
            };

            var newCustomScreenBtn = CreateGradientButton("+ شاشة مخصصة جديدة", "#6366F1", "#8B5CF6");
            newCustomScreenBtn.Margin = new Thickness(8, 0, 0, 0);
            newCustomScreenBtn.Click += (_, _) =>
            {
                var custom = new InstallerScreenModel { Title = $"شاشة مخصصة {_project.Screens.Count + 1}", Kind = ScreenKind.Custom };
                _project.Screens.Add(custom);
                _screenSelector.SelectedItem = custom;
            };

            _livePreviewToggle = new CheckBox
            {
                Content = "▶️ تفعيل المعاينة الحية التفاعلية (Live Preview)",
                Foreground = Brushes.White,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(14, 0, 0, 0)
            };
            _livePreviewToggle.Checked += (_, _) => RefreshDesignerCanvas();
            _livePreviewToggle.Unchecked += (_, _) => RefreshDesignerCanvas();

            topToolbar.Children.Add(_screenSelector);
            topToolbar.Children.Add(newCustomScreenBtn);
            topToolbar.Children.Add(_livePreviewToggle);
            DockPanel.SetDock(topToolbar, Dock.Top);
            centerDock.Children.Add(topToolbar);

            var canvasFrame = new Border
            {
                Width = 760,
                Height = 480,
                CornerRadius = new CornerRadius(14),
                BorderBrush = new SolidColorBrush(Color.FromRgb(56, 189, 248)),
                BorderThickness = new Thickness(2),
                ClipToBounds = true,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };

            _designerCanvas = new InteractiveScreenCanvas { Width = 760, Height = 480 };
            _designerCanvas.ElementSelected += el => BuildPropertiesPanel(el);
            canvasFrame.Child = _designerCanvas;
            centerDock.Children.Add(canvasFrame);

            Grid.SetColumn(centerDock, 1);
            grid.Children.Add(centerDock);

            var propScroll = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
            _propertiesHost = new StackPanel { Margin = new Thickness(6) };
            propScroll.Content = _propertiesHost;
            Grid.SetColumn(propScroll, 2);
            grid.Children.Add(propScroll);

            RefreshDesignerCanvas();
            BuildPropertiesPanel(null);
            return grid;
        }

        private void BuildPropertiesPanel(DesignerElementModel? el)
        {
            _selectedElement = el;
            _propertiesHost.Children.Clear();

            _propertiesHost.Children.Add(CreateOpaqueSectionTitle("🖥️ خصائص الشاشة الحالية"));

            AddLabeledInput(_propertiesHost, "عنوان الشاشة:", _activeScreen.Title, v => _activeScreen.Title = v);
            AddLabeledInput(_propertiesHost, "مدة الانتقال التلقائي (ثواني):", _activeScreen.AutoAdvanceSeconds.ToString(), v =>
            {
                if (int.TryParse(v, out int sec)) _activeScreen.AutoAdvanceSeconds = sec;
            });

            var fonts = new[] { "Segoe UI", "Tahoma", "Cairo", "Arial", "Consolas", "Times New Roman" };
            AddLabeledCombo(_propertiesHost, "الخط الأساسي (العناوين):", fonts, _activeScreen.PrimaryFont, f => { _activeScreen.PrimaryFont = f; RefreshDesignerCanvas(); });
            AddLabeledCombo(_propertiesHost, "الخط الثانوي (النصوص):", fonts, _activeScreen.SecondaryFont, f => { _activeScreen.SecondaryFont = f; RefreshDesignerCanvas(); });

            var uploadSideImgBtn = CreateGradientButton("📁 رفع صورة جانبية للشاشة", "#0284C7", "#0EA5E9");
            uploadSideImgBtn.Margin = new Thickness(0, 4, 0, 4);
            uploadSideImgBtn.Click += (_, _) =>
            {
                var dlg = new OpenFileDialog { Filter = "Images|*.png;*.jpg;*.jpeg;*.bmp;*.ico" };
                if (dlg.ShowDialog() == true) { _activeScreen.SideImagePath = dlg.FileName; RefreshDesignerCanvas(); }
            };
            _propertiesHost.Children.Add(uploadSideImgBtn);

            var uploadBgImgBtn = CreateGradientButton("🖼️ رفع صورة خلفية للشاشة", "#4F46E5", "#7C3AED");
            uploadBgImgBtn.Margin = new Thickness(0, 0, 0, 8);
            uploadBgImgBtn.Click += (_, _) =>
            {
                var dlg = new OpenFileDialog { Filter = "Images|*.png;*.jpg;*.jpeg;*.bmp" };
                if (dlg.ShowDialog() == true) { _activeScreen.BackgroundImagePath = dlg.FileName; RefreshDesignerCanvas(); }
            };
            _propertiesHost.Children.Add(uploadBgImgBtn);

            if (el != null)
            {
                _propertiesHost.Children.Add(CreateOpaqueSectionTitle($"🎯 خصائص العنصر: {el.Kind}"));
                AddLabeledInput(_propertiesHost, "النص / التسمية:", el.Text, v => { el.Text = v; RefreshDesignerCanvas(); });
                AddLabeledInput(_propertiesHost, "العرض (Width):", el.Width.ToString("0"), v => { if (double.TryParse(v, out double w)) { el.Width = w; RefreshDesignerCanvas(); } });
                AddLabeledInput(_propertiesHost, "الارتفاع (Height):", el.Height.ToString("0"), v => { if (double.TryParse(v, out double h)) { el.Height = h; RefreshDesignerCanvas(); } });
                AddLabeledInput(_propertiesHost, "اللون العام 1 (Hex):", el.NormalStartHex, v => { el.NormalStartHex = v; RefreshDesignerCanvas(); });
                AddLabeledInput(_propertiesHost, "اللون العام 2 Gradient:", el.NormalEndHex, v => { el.NormalEndHex = v; RefreshDesignerCanvas(); });
                AddLabeledInput(_propertiesHost, "لون عند المرور (Hover):", el.HoverHex, v => { el.HoverHex = v; RefreshDesignerCanvas(); });
                AddLabeledInput(_propertiesHost, "لون عند الضغط (Pressed):", el.PressedHex, v => { el.PressedHex = v; RefreshDesignerCanvas(); });
                AddLabeledInput(_propertiesHost, "لون الإطار (Border):", el.BorderHex, v => { el.BorderHex = v; RefreshDesignerCanvas(); });

                var anims = new[] { "ScalePulse", "GlowShift", "Bounce", "None" };
                AddLabeledCombo(_propertiesHost, "نوع الأنيميشن:", anims, el.AnimationType, a => { el.AnimationType = a; RefreshDesignerCanvas(); });

                if (el.Kind == ElementKind.ProgressSpinner)
                {
                    var spinners = Enum.GetNames(typeof(SpinnerStyle));
                    AddLabeledCombo(_propertiesHost, "شكل الشريط المتحرك:", spinners, el.SpinnerStyle.ToString(), s =>
                    {
                        if (Enum.TryParse<SpinnerStyle>(s, out var st)) { el.SpinnerStyle = st; RefreshDesignerCanvas(); }
                    });
                }

                var uploadElImgBtn = CreateGradientButton("📤 رفع صورة/أيقونة من الجهاز", "#10B981", "#059669");
                uploadElImgBtn.Margin = new Thickness(0, 6, 0, 4);
                uploadElImgBtn.Click += (_, _) =>
                {
                    var dlg = new OpenFileDialog { Filter = "Images & Icons|*.png;*.jpg;*.jpeg;*.ico;*.bmp" };
                    if (dlg.ShowDialog() == true) { el.ImagePath = dlg.FileName; RefreshDesignerCanvas(); }
                };
                _propertiesHost.Children.Add(uploadElImgBtn);

                var delBtn = CreateGradientButton("🗑️ حذف العنصر المحدد", "#DC2626", "#991B1B");
                delBtn.Click += (_, _) =>
                {
                    _activeScreen.Elements.Remove(el);
                    BuildPropertiesPanel(null);
                    RefreshDesignerCanvas();
                };
                _propertiesHost.Children.Add(delBtn);
            }
        }

        private UIElement BuildPeResourceTab()
        {
            var stack = new StackPanel { Margin = new Thickness(20), MaxWidth = 800 };
            stack.Children.Add(CreateOpaqueSectionTitle("🛠️ محرر Resources و Version Info لأي ملف EXE / DLL (مع نسخة احتياطية إلزامية)"));

            var pathBox = new TextBox { Height = 36, Margin = new Thickness(0, 8, 0, 8), IsReadOnly = true };
            var browseBtn = CreateGradientButton("📂 اختيار ملف EXE أو DLL", "#2563EB", "#7C3AED");
            browseBtn.Click += (_, _) =>
            {
                var dlg = new OpenFileDialog { Filter = "Executable & Libraries|*.exe;*.dll" };
                if (dlg.ShowDialog() == true) pathBox.Text = dlg.FileName;
            };

            var strIdBox = new TextBox { Height = 34, Text = "101", Margin = new Thickness(0, 4, 0, 8) };
            var newTextBox = new TextBox { Height = 34, Text = "النص المعدل الجديد", Margin = new Thickness(0, 4, 0, 8) };

            var patchBtn = CreateGradientButton("💾 إنشاء نسخة احتياطية وتطبيق التعديل", "#10B981", "#059669");
            patchBtn.Click += (_, _) =>
            {
                if (!File.Exists(pathBox.Text)) return;
                string safeCopy = _peService.CreateSafeWorkingCopy(pathBox.Text);
                if (ushort.TryParse(strIdBox.Text, out ushort id))
                {
                    bool ok = _peService.ReplaceStringResource(safeCopy, id, newTextBox.Text);
                    Log(ok
                        ? $"[PE Editor] تم حفظ نسخة معدلة بأمان: {safeCopy} (تنبيه: التعديل يبطل التوقيع الرقمي الأصلي)"
                        : $"[PE Editor] تعذر تحديث String Table للملف المحمي.");
                }
            };

            stack.Children.Add(browseBtn);
            stack.Children.Add(pathBox);
            stack.Children.Add(new TextBlock { Text = "معرف النص (String ID):", Foreground = Brushes.White });
            stack.Children.Add(strIdBox);
            stack.Children.Add(new TextBlock { Text = "النص البديل:", Foreground = Brushes.White });
            stack.Children.Add(newTextBox);
            stack.Children.Add(patchBtn);
            return stack;
        }

        private UIElement BuildUnpackerTab()
        {
            var stack = new StackPanel { Margin = new Thickness(20), MaxWidth = 850 };
            stack.Children.Add(CreateOpaqueSectionTitle("🔍 محلل المثبتات وإعادة البناء (Inno Setup / NSIS / MSI)"));
            stack.Children.Add(new TextBlock
            {
                Text = "تنبيه الاستخدام المشروع: هذه الأداة مخصصة لتفكيك وتعديل برامجك الخاصة أو ما تملك إذنًا بتعديله.",
                Foreground = new SolidColorBrush(Color.FromRgb(251, 191, 36)),
                Margin = new Thickness(0, 6, 0, 10)
            });

            var installerBox = new TextBox { Height = 36, Margin = new Thickness(0, 4, 0, 8), IsReadOnly = true };
            var pickBtn = CreateGradientButton("📦 اختيار مثبت لفحصه وتفكيكه", "#0284C7", "#4F46E5");
            pickBtn.Click += (_, _) =>
            {
                var dlg = new OpenFileDialog { Filter = "Installers|*.exe;*.msi" };
                if (dlg.ShowDialog() == true) installerBox.Text = dlg.FileName;
            };

            var unpackBtn = CreateGradientButton("⚡ كشف النوع وتفكيك المحتوى الآن", "#10B981", "#059669");
            unpackBtn.Click += async (_, _) =>
            {
                if (!File.Exists(installerBox.Text)) return;
                var res = await _peService.UnpackInstallerAsync(installerBox.Text, _innoExtractPath, _sevenZipPath, Log);
                Log($"[النتيجة] النوع: {res.DetectedType} | مجلد الاستخراج: {res.ExtractedFolder}");
            };

            stack.Children.Add(pickBtn);
            stack.Children.Add(installerBox);
            stack.Children.Add(unpackBtn);
            return stack;
        }

        private UIElement BuildSettingsAndExportTab()
        {
            var stack = new StackPanel { Margin = new Thickness(20), MaxWidth = 900 };
            stack.Children.Add(CreateOpaqueSectionTitle("⚙️ إعدادات المشروع، ألوان Inno الحقيقية، والاستيراد والتصدير"));

            AddLabeledInput(stack, "اسم التطبيق:", _project.ProjectName, v => _project.ProjectName = v);
            AddLabeledInput(stack, "لون نافذة Inno Setup الحقيقية (Hex):", _project.InnoWindowBgHex, v => _project.InnoWindowBgHex = v);
            AddLabeledInput(stack, "خط نافذة Inno Setup الحقيقية:", _project.InnoFontName, v => _project.InnoFontName = v);

            var btnRow = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 12, 0, 12) };

            var addAssocBtn = CreateGradientButton("🔗 إضافة ربط امتداد ملف (.myext)", "#2563EB", "#7C3AED");
            addAssocBtn.Click += (_, _) =>
            {
                _project.FileAssociations.Add(new FileAssociationItem());
                Log("[File Associations] تم إضافة ربط امتداد .myext إلى سجل Registry للمثبت.");
            };

            var exportTemplateBtn = CreateGradientButton("💾 تصدير كقالب (.sftemplate)", "#059669", "#10B981");
            exportTemplateBtn.Margin = new Thickness(8, 0, 0, 0);
            exportTemplateBtn.Click += (_, _) =>
            {
                var dlg = new SaveFileDialog { Filter = "Setup Forge Template|*.sftemplate", FileName = "CustomTemplate.sftemplate" };
                if (dlg.ShowDialog() == true)
                {
                    File.WriteAllText(dlg.FileName, JsonSerializer.Serialize(_project, new JsonSerializerOptions { WriteIndented = true }));
                    Log($"[تصدير] تم حفظ القالب بنجاح: {dlg.FileName}");
                }
            };

            var importScriptBtn = CreateGradientButton("📥 استيراد سكربت (.iss / .nsi)", "#D97706", "#F59E0B");
            importScriptBtn.Margin = new Thickness(8, 0, 0, 0);
            importScriptBtn.Click += (_, _) =>
            {
                var dlg = new OpenFileDialog { Filter = "Installer Scripts|*.iss;*.nsi" };
                if (dlg.ShowDialog() == true)
                {
                    var imported = _peService.ImportScriptToProject(dlg.FileName);
                    _project.ProjectName = imported.ProjectName;
                    _project.AppVersion = imported.AppVersion;
                    Log($"[استيراد] تم استيراد المشروع: {imported.ProjectName} v{imported.AppVersion}");
                }
            };

            var exportReportBtn = CreateGradientButton("📊 تصدير تقرير Excel / PDF (HTML/CSV)", "#4F46E5", "#EC4899");
            exportReportBtn.Margin = new Thickness(8, 0, 0, 0);
            exportReportBtn.Click += (_, _) =>
            {
                var dlg = new SaveFileDialog { Filter = "Excel CSV Report|*.csv|PDF Print HTML|*.html", FileName = "InstallerReport" };
                if (dlg.ShowDialog() == true)
                {
                    string report = $"Project,Version,Publisher,ScreensCount\n\"{_project.ProjectName}\",\"{_project.AppVersion}\",\"{_project.Publisher}\",{_project.Screens.Count}";
                    File.WriteAllText(dlg.FileName, report, Encoding.UTF8);
                    Log($"[تقرير] تم تصدير التقرير بنجاح: {dlg.FileName}");
                }
            };

            btnRow.Children.Add(addAssocBtn);
            btnRow.Children.Add(exportTemplateBtn);
            btnRow.Children.Add(importScriptBtn);
            btnRow.Children.Add(exportReportBtn);
            stack.Children.Add(btnRow);

            _logOutputBox = new TextBox
            {
                Height = 220,
                IsReadOnly = true,
                TextWrapping = TextWrapping.Wrap,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                Background = new SolidColorBrush(Color.FromRgb(15, 23, 42)),
                Foreground = new SolidColorBrush(Color.FromRgb(56, 189, 248)),
                FontFamily = new FontFamily("Consolas"),
                Padding = new Thickness(10)
            };
            stack.Children.Add(_logOutputBox);

            return stack;
        }

        private async Task ExecuteBuildAsync(IInstallerBuildEngine engine, string compilerPath)
        {
            Log($"[بدء البناء] المحرك: {engine.EngineName}...");
            var result = await engine.BuildAsync(_project, compilerPath, Log);
            Log(result.Success ? "✅ اكتمل بناء المثبت بنجاح!" : "⚠️ لم يكتمل البناء، تحقق من مسار المحرك في مجلد Tools.");
        }

        private void RefreshDesignerCanvas()
        {
            _designerCanvas?.RenderScreen(_activeScreen, _livePreviewToggle?.IsChecked == true);
        }

        private void ApplyTheme(int index)
        {
            var t = _themes[index];
            var bannerBrush = InteractiveScreenCanvas.CreateLinearBrush(t.HeaderStart, t.HeaderEnd);
            _headerBanner.Background = bannerBrush;
            _footerBanner.Background = bannerBrush;
            _rootGrid.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(t.BgMain));
        }

        private Border CreateOpaqueSectionTitle(string text)
        {
            return new Border
            {
                Background = InteractiveScreenCanvas.CreateLinearBrush("#1E3A8A", "#5B21B6"),
                BorderBrush = new SolidColorBrush(Color.FromRgb(96, 165, 250)),
                BorderThickness = new Thickness(1.2),
                CornerRadius = new CornerRadius(14),
                Padding = new Thickness(12, 6, 12, 6),
                Margin = new Thickness(0, 8, 0, 6),
                Child = new TextBlock { Text = text, Foreground = Brushes.White, FontSize = 13, FontWeight = FontWeights.Bold }
            };
        }

        private Button CreateGradientButton(string text, string startHex, string endHex)
        {
            return new Button
            {
                Content = text,
                Foreground = Brushes.White,
                Background = InteractiveScreenCanvas.CreateLinearBrush(startHex, endHex),
                BorderBrush = new SolidColorBrush(Color.FromArgb(140, 255, 255, 255)),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(14, 7, 14, 7),
                Cursor = Cursors.Hand,
                FontWeight = FontWeights.Bold
            };
        }

        private void AddLabeledInput(Panel parent, string label, string initialValue, Action<string> onChanged)
        {
            parent.Children.Add(new TextBlock { Text = label, Foreground = Brushes.White, Margin = new Thickness(0, 4, 0, 2) });
            var tb = new TextBox { Text = initialValue, Height = 30, Padding = new Thickness(6, 3, 6, 3) };
            tb.TextChanged += (_, _) => onChanged(tb.Text);
            parent.Children.Add(tb);
        }

        private void AddLabeledCombo(Panel parent, string label, IEnumerable<string> items, string current, Action<string> onChanged)
        {
            parent.Children.Add(new TextBlock { Text = label, Foreground = Brushes.White, Margin = new Thickness(0, 4, 0, 2) });
            var cb = new ComboBox { Height = 30, ItemsSource = items, SelectedItem = current };
            cb.SelectionChanged += (_, _) => { if (cb.SelectedItem is string s) onChanged(s); };
            parent.Children.Add(cb);
        }

        private void Log(string msg)
        {
            Dispatcher.Invoke(() =>
            {
                if (_logOutputBox != null)
                {
                    _logOutputBox.AppendText($"[{DateTime.Now:HH:mm:ss}] {msg}\n");
                    _logOutputBox.ScrollToEnd();
                }
            });
        }
    }
}
