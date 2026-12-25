using System.Text;

namespace TsDssConverter.Core;

/// <summary>
/// Everything that is stored in settings.json. The first block is what the settings window shows; the "advanced" block
/// is shown in the "Magic parameters" popup (the cog at the top right of the window, since 2.0.1) and can still be edited
/// in settings.json by hand. "Start with Windows" is NOT here: that checkbox shows the real state of the registry.
/// </summary>
public class AppSettings
{
    // ---- Settings window ----
    public string TopSolidExportPath { get; set; } = @"Z:\TopSolid\Export\";
    public string BatchFolder { get; set; } = @"Z:\Duivestein\Batch";
    public string LabelFolder { get; set; } = @"Z:\Duivestein\Label";
    public bool FlipX { get; set; } = false;
    public bool FlipY { get; set; } = false;

    /// <summary>The batch XML's per-plan Rotation node (DSSClient's "Gedraaid"): 90 when true, 0 when false.</summary>
    public bool PlanRotated { get; set; } = false;

    /// <summary>Language of the whole interface: "nl" (Dutch, the default), "fr" or "en".</summary>
    public string Language { get; set; } = "nl";

    /// <summary>
    /// True: the folders panel of the window is folded up to one line, so the list of conversions gets more room
    /// (2.0.0, Daan). Saved at once when the user folds or unfolds it, and used again after a restart.
    /// </summary>
    public bool FoldersFolded { get; set; } = false;

    // ---- Advanced: the "Magic parameters" popup (and settings.json) ----
    public string CncExtension { get; set; } = ".xcs";
    public string CncPathPrefixInXml { get; set; } = "";
    public string CsvEncoding { get; set; } = "utf-8";
    public int RescanSeconds { get; set; } = 30;
    public bool RequireTriggerFile { get; set; } = true;

    /// <summary>
    /// True: a path in the batch XML (label files, CNC programs) or the XML itself may not contain a space; such a job is
    /// refused (2.1.0, Daan). Off by default: spaces were always accepted.
    /// </summary>
    public bool DoNotAllowSpaces { get; set; } = false;

    /// <summary>The allowed range of <see cref="RescanSeconds"/> (the popup's number box uses it too).</summary>
    public const int MinRescanSeconds = 5;
    public const int MaxRescanSeconds = 3600;

    /// <summary>A separate copy, so the settings window can change values without touching the ones in use.</summary>
    public AppSettings Clone()
    {
        return (AppSettings)MemberwiseClone(); // all values are numbers, booleans or text: a shallow copy is a full copy
    }

    /// <summary>
    /// Takes the settings that the settings window shows (the first block above) from <paramref name="window"/>; the
    /// advanced settings stay as they are. Used when saving: the window wins for what it shows, settings.json wins for
    /// what is only in the file. A new setting must be added here when it gets a place in the window (a test checks
    /// that every setting is either here or known as advanced).
    /// </summary>
    public void CopyWindowSettingsFrom(AppSettings window)
    {
        TopSolidExportPath = window.TopSolidExportPath;
        BatchFolder = window.BatchFolder;
        LabelFolder = window.LabelFolder;
        FlipX = window.FlipX;
        FlipY = window.FlipY;
        PlanRotated = window.PlanRotated;
        Language = window.Language;
        FoldersFolded = window.FoldersFolded;
    }

    /// <summary>
    /// Takes the advanced settings (the second block above) from <paramref name="popup"/>; the window's settings stay as
    /// they are. Used when the "Magic parameters" popup is saved: it changes only its own values in settings.json.
    /// A test checks that this copies exactly the advanced settings.
    /// </summary>
    public void CopyAdvancedSettingsFrom(AppSettings popup)
    {
        CncExtension = popup.CncExtension;
        CncPathPrefixInXml = popup.CncPathPrefixInXml;
        CsvEncoding = popup.CsvEncoding;
        RescanSeconds = popup.RescanSeconds;
        RequireTriggerFile = popup.RequireTriggerFile;
        DoNotAllowSpaces = popup.DoNotAllowSpaces;
    }

    /// <summary>The part of the settings that the conversion itself needs.</summary>
    public ConverterSettings ToConverterSettings()
    {
        return new ConverterSettings
        {
            FlipX = FlipX,
            FlipY = FlipY,
            PlanRotated = PlanRotated,
            TopSolidExportPath = TopSolidExportPath,
            CncExtension = CncExtension,
            CncPathPrefixInXml = CncPathPrefixInXml,
            CsvEncoding = CsvEncoding,
            DoNotAllowSpaces = DoNotAllowSpaces,
        };
    }

    /// <summary>
    /// Repairs values that would break the program (empty folder, "xcs" without dot, unknown encoding, ...).
    /// Returns a note (in the selected language) for every repair, so the user can be told. Nothing is thrown.
    /// </summary>
    public List<string> Normalize()
    {
        var defaults = new AppSettings();
        var notes = new List<string>();

        // A hand-edited settings.json can contain null or "" where text is expected.
        TopSolidExportPath = FixEmpty(TopSolidExportPath, defaults.TopSolidExportPath, nameof(TopSolidExportPath), notes);
        BatchFolder = FixEmpty(BatchFolder, defaults.BatchFolder, nameof(BatchFolder), notes);
        LabelFolder = FixEmpty(LabelFolder, defaults.LabelFolder, nameof(LabelFolder), notes);
        CncExtension = FixEmpty(CncExtension, defaults.CncExtension, nameof(CncExtension), notes);
        CsvEncoding = FixEmpty(CsvEncoding, defaults.CsvEncoding, nameof(CsvEncoding), notes);
        CncPathPrefixInXml ??= ""; // empty is allowed here: "not used"

        CncExtension = CncExtension.Trim();
        if (!CncExtension.StartsWith('.'))
        {
            CncExtension = "." + CncExtension;
        }

        if (RescanSeconds < MinRescanSeconds || RescanSeconds > MaxRescanSeconds)
        {
            notes.Add(Messages.SettingReset(nameof(RescanSeconds), Messages.ReasonOutOfRange(RescanSeconds, MinRescanSeconds, MaxRescanSeconds)));
            RescanSeconds = defaults.RescanSeconds;
        }

        if (!IsKnownEncoding(CsvEncoding))
        {
            notes.Add(Messages.SettingReset(nameof(CsvEncoding), Messages.ReasonUnknownEncoding(CsvEncoding)));
            CsvEncoding = defaults.CsvEncoding;
        }

        // "FR " and "fr" are both fine; store the clean code. Anything unknown becomes Dutch.
        if (Localizer.TryParse(Language, out AppLanguage language))
        {
            Language = Localizer.ToCode(language);
        }
        else
        {
            notes.Add(Messages.SettingReset(nameof(Language), Messages.ReasonUnknownLanguage(Language ?? "")));
            Language = defaults.Language;
        }

        return notes;
    }

    private static string FixEmpty(string? value, string defaultValue, string settingName, List<string> notes)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            notes.Add(Messages.SettingReset(settingName, Messages.ReasonEmpty));
            return defaultValue;
        }

        return value.Trim();
    }

    private static bool IsKnownEncoding(string name)
    {
        try
        {
            new ConverterSettings { CsvEncoding = name }.GetCsvEncoding();
            return true;
        }
        catch (ArgumentException)
        {
            return false; // Encoding.GetEncoding does not know this name
        }
    }
}
