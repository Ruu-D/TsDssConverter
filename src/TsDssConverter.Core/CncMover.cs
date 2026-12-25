namespace TsDssConverter.Core;

/// <summary>
/// Moves the CNC programs of one job out of the export folder into their own folder,
/// {export}\CNC\{project}\ (see <see cref="CncPathBuilder"/> for why). Nothing is ever deleted or copied twice:
/// a program that is already in the project folder (an earlier attempt that stopped halfway) is simply left there.
///
/// TopSolid writes the programs in {export}\{project}\ (since 1.1.2), and ONLY that place is used. Until 2.1.0 a program
/// that was not there was also taken from directly in the export folder (where older exports wrote it), but a program with
/// the same sheet name left there by an older job would then have been used for this job without a word: since 2.1.1
/// (Daan) a program directly in the export folder is never touched.
/// </summary>
public static class CncMover
{
    /// <returns>Warnings: programs that are not there (yet), or one warning when the export folder is not reachable.</returns>
    public static List<string> MoveToProjectFolder(Batch batch, ConverterSettings settings)
    {
        var warnings = new List<string>();

        if (!Directory.Exists(settings.TopSolidExportPath))
        {
            // One warning is clearer than one per sheet.
            warnings.Add(Messages.CncFolderNotReachable(settings.TopSolidExportPath));
            return warnings;
        }

        var toMove = new List<(string Source, string Target)>();

        // Step 1: look at everything first, then move.
        foreach (var plan in batch.Plans)
        {
            foreach (var sheet in plan.Sheets)
            {
                string source = CncPathBuilder.BuildSourcePath(settings, batch.Name, sheet.Name);
                string target = CncPathBuilder.BuildLocalPath(settings, batch.Name, sheet.Name);

                if (File.Exists(source))
                {
                    toMove.Add((source, target));
                }
                else if (!File.Exists(target))
                {
                    warnings.Add(Messages.CncFileNotFound(source));
                }
                // else: already in CNC\{project}\ (an earlier attempt that stopped halfway), nothing to do.
            }
        }

        // Step 2: move. A failure here (IOException) is a temporary problem; a second attempt moves what is left.
        foreach (var (source, target) in toMove)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            File.Move(source, target, overwrite: true);
        }

        RemoveSourceFolderIfEmpty(CncPathBuilder.BuildSourceFolder(settings, batch.Name));

        return warnings;
    }

    /// <summary>
    /// The folder TopSolid made for the project is removed when all its programs are moved, so the export folder only holds
    /// what is not converted yet. Only when it is really empty: anything else in it stays. Never a reason to fail the job.
    /// </summary>
    private static void RemoveSourceFolderIfEmpty(string folder)
    {
        try
        {
            if (Directory.Exists(folder) && !Directory.EnumerateFileSystemEntries(folder).Any())
            {
                Directory.Delete(folder, recursive: false);
            }
        }
        catch (IOException)
        {
            // Left for next time: it is only tidying up.
        }
        catch (UnauthorizedAccessException)
        {
        }
    }
}
