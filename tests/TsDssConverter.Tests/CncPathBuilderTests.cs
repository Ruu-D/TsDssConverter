using TsDssConverter.Core;

namespace TsDssConverter.Tests;

/// <summary>
/// TopSolid names the CNC program of a sheet after the sheet only (MELA_BLANC_18#01.xcs, Melamine_18#01.xcs) and writes it
/// in a folder named after the project, {export}\{project}\ (since 1.1.2). After the conversion the programs of a job are
/// MOVED to {export}\CNC\{project}\, so two jobs with the same material never overwrite each other's files, and the export
/// folder only holds what is not converted yet. Since 2.1.1 a program directly in the export folder (where older exports
/// wrote it) is never used.
/// </summary>
public class CncPathBuilderTests
{
    // ---------------------------------------------------------------- the paths

    [Theory]
    [InlineData(@"Z:\TopSolid\Export\", "DAAN_ROGIERS-P2026.09", "Melamine_18#01", @"Z:\TopSolid\Export\CNC\DAAN_ROGIERS-P2026.09\Melamine_18#01.xcs")]
    [InlineData(@"Z:\TopSolid\Export", "P-20", "SP_M_030_8#02", @"Z:\TopSolid\Export\CNC\P-20\SP_M_030_8#02.xcs")]   // with or without the last backslash
    [InlineData(@"D:\x\", "Job", "White_18#01", @"D:\x\CNC\Job\White_18#01.xcs")]
    public void AConvertedProgram_IsInTheProjectFolder_UnderCnc(string exportFolder, string project, string sheetName, string expected)
    {
        var settings = new ConverterSettings { TopSolidExportPath = exportFolder };

        Assert.Equal(expected, CncPathBuilder.Build(settings, project, sheetName));
        Assert.Equal(expected, CncPathBuilder.BuildLocalPath(settings, project, sheetName));
    }

    [Fact]
    public void TopSolidWritesTheProgram_InAFolderNamedAfterTheProject_NamedAfterTheSheet()
    {
        var settings = new ConverterSettings { TopSolidExportPath = @"Z:\TopSolid\Export\" };

        Assert.Equal(@"Z:\TopSolid\Export\P2026-Cuisine-ROGIERS", CncPathBuilder.BuildSourceFolder(settings, "P2026-Cuisine-ROGIERS"));
        Assert.Equal(@"Z:\TopSolid\Export\P2026-Cuisine-ROGIERS\MELA_BLANC_18#01.xcs",
            CncPathBuilder.BuildSourcePath(settings, "P2026-Cuisine-ROGIERS", "MELA_BLANC_18#01"));
    }

    [Fact]
    public void ThePrefixInTheXml_ReplacesTheExportFolder_ButNeverThePathOnThisPc()
    {
        var settings = new ConverterSettings
        {
            TopSolidExportPath = @"Z:\TopSolid\Export\",
            CncPathPrefixInXml = @"\\server\topsolid\Export\",
        };

        Assert.Equal(@"\\server\topsolid\Export\CNC\P-20\Melamine_18#01.xcs", CncPathBuilder.Build(settings, "P-20", "Melamine_18#01"));
        Assert.Equal(@"Z:\TopSolid\Export\CNC\P-20\Melamine_18#01.xcs", CncPathBuilder.BuildLocalPath(settings, "P-20", "Melamine_18#01"));
        Assert.Equal(@"Z:\TopSolid\Export\P-20\Melamine_18#01.xcs", CncPathBuilder.BuildSourcePath(settings, "P-20", "Melamine_18#01"));
    }

    [Fact]
    public void TheExtension_IsASetting()
    {
        var settings = new ConverterSettings { TopSolidExportPath = @"Z:\Export", CncExtension = ".cnc" };

        Assert.Equal(@"Z:\Export\CNC\Job\White_9#01.cnc", CncPathBuilder.Build(settings, "Job", "White_9#01"));
        Assert.Equal(@"Z:\Export\Job\White_9#01.cnc", CncPathBuilder.BuildSourcePath(settings, "Job", "White_9#01"));
    }

    // ---------------------------------------------------------------- moving the programs

    private const string Project = "DAAN_ROGIERS-P2026.09";
    private static readonly string[] Sheets = { "Melamine_18#01", "Melamine_18#02", "Melamine_08#01" };

    private static Batch BatchWithTheThreeSheets()
    {
        var batch = new Batch { Name = Project };
        var plan18 = new Plan { PlanName = "001" };
        plan18.Sheets.Add(new Sheet { Name = Sheets[0] });
        plan18.Sheets.Add(new Sheet { Name = Sheets[1] });
        var plan08 = new Plan { PlanName = "002" };
        plan08.Sheets.Add(new Sheet { Name = Sheets[2] });
        batch.Plans.Add(plan18);
        batch.Plans.Add(plan08);
        return batch;
    }

    /// <summary>An export folder with the three programs where TopSolid writes them: {export}\{project}\.</summary>
    private static string ExportWithAllPrograms(TempFolder folder)
    {
        string export = Directory.CreateDirectory(folder.File("export")).FullName;
        string source = Directory.CreateDirectory(Path.Combine(export, Project)).FullName;
        foreach (string sheet in Sheets)
        {
            File.WriteAllText(Path.Combine(source, sheet + ".xcs"), "cnc of " + sheet);
        }

        return export;
    }

    private static string SourceFolder(string export) => Path.Combine(export, Project);

    private static string ProjectFolder(string export, string project = Project) => Path.Combine(export, "CNC", project);

    [Fact]
    public void TheProgramsOfTheJob_AreMovedToTheProjectFolder_AndTheFolderOfTheExportIsRemoved()
    {
        using var folder = new TempFolder();
        string export = ExportWithAllPrograms(folder);
        var settings = new ConverterSettings { TopSolidExportPath = export };

        var warnings = CncMover.MoveToProjectFolder(BatchWithTheThreeSheets(), settings);

        Assert.Empty(warnings);
        Assert.False(Directory.Exists(SourceFolder(export)));          // the export folder only holds what is not converted
        Assert.Equal(3, Directory.GetFiles(ProjectFolder(export), "*.xcs").Length);
        Assert.Equal("cnc of Melamine_18#02", File.ReadAllText(Path.Combine(ProjectFolder(export), "Melamine_18#02.xcs")));
    }

    [Fact]
    public void TheFolderOfTheExport_StaysWhenSomethingElseIsInIt()
    {
        using var folder = new TempFolder();
        string export = ExportWithAllPrograms(folder);
        string other = Path.Combine(SourceFolder(export), "Old_18#09.xcs");   // not a sheet of this batch
        File.WriteAllText(other, "left over from an earlier export");
        var settings = new ConverterSettings { TopSolidExportPath = export };

        CncMover.MoveToProjectFolder(BatchWithTheThreeSheets(), settings);

        Assert.True(File.Exists(other));
        Assert.Equal(3, Directory.GetFiles(ProjectFolder(export), "*.xcs").Length);
    }

    [Fact]
    public void AProgramThatIsNotThere_IsAWarning_AndTheOthersAreStillMoved()
    {
        using var folder = new TempFolder();
        string export = ExportWithAllPrograms(folder);
        File.Delete(Path.Combine(SourceFolder(export), "Melamine_18#02.xcs"));
        var settings = new ConverterSettings { TopSolidExportPath = export };

        var warnings = CncMover.MoveToProjectFolder(BatchWithTheThreeSheets(), settings);

        string warning = Assert.Single(warnings);
        Assert.Contains("CNC-programma niet gevonden", warning);
        Assert.Contains(Path.Combine(SourceFolder(export), "Melamine_18#02.xcs"), warning);   // where TopSolid writes it
        Assert.Equal(2, Directory.GetFiles(ProjectFolder(export), "*.xcs").Length);
    }

    [Fact]
    public void AProgramOnlyDirectlyInTheExportFolder_IsNeverUsed_ItIsAWarning_AndStaysWhereItIs()
    {
        // The flaw of the old place (until 2.1.0): an older job's program with the same sheet name, left directly in the
        // export folder, would have been moved into this job without a word, and the machine would have cut it.
        using var folder = new TempFolder();
        string export = ExportWithAllPrograms(folder);
        File.Delete(Path.Combine(SourceFolder(export), "Melamine_08#01.xcs"));
        string loose = Path.Combine(export, "Melamine_08#01.xcs");
        File.WriteAllText(loose, "a program of an older job");
        var settings = new ConverterSettings { TopSolidExportPath = export };

        var warnings = CncMover.MoveToProjectFolder(BatchWithTheThreeSheets(), settings);

        string warning = Assert.Single(warnings);
        Assert.Contains(Path.Combine(SourceFolder(export), "Melamine_08#01.xcs"), warning);
        Assert.Equal("a program of an older job", File.ReadAllText(loose));                   // not touched
        Assert.False(File.Exists(Path.Combine(ProjectFolder(export), "Melamine_08#01.xcs")));  // and not used
    }

    [Fact]
    public void ALooseProgramWithTheSameName_IsNotTouched_TheOneInTheFolderOfTheExportIsUsed()
    {
        using var folder = new TempFolder();
        string export = ExportWithAllPrograms(folder);
        string loose = Path.Combine(export, "Melamine_18#01.xcs");
        File.WriteAllText(loose, "an older export of another job");
        var settings = new ConverterSettings { TopSolidExportPath = export };

        CncMover.MoveToProjectFolder(BatchWithTheThreeSheets(), settings);

        Assert.Equal("cnc of Melamine_18#01", File.ReadAllText(Path.Combine(ProjectFolder(export), "Melamine_18#01.xcs")));
        Assert.True(File.Exists(loose));
    }

    [Fact]
    public void ASecondAttempt_AfterAnEarlierOneStoppedHalfway_MovesWhatIsLeft_WithoutWarnings()
    {
        using var folder = new TempFolder();
        string export = ExportWithAllPrograms(folder);
        var settings = new ConverterSettings { TopSolidExportPath = export };

        // Attempt one moved only the first sheet (the rest failed, for example a network problem).
        Directory.CreateDirectory(ProjectFolder(export));
        File.Move(Path.Combine(SourceFolder(export), "Melamine_18#01.xcs"), Path.Combine(ProjectFolder(export), "Melamine_18#01.xcs"));

        var warnings = CncMover.MoveToProjectFolder(BatchWithTheThreeSheets(), settings);

        Assert.Empty(warnings);
        Assert.False(Directory.Exists(SourceFolder(export)));
        Assert.Equal(3, Directory.GetFiles(ProjectFolder(export), "*.xcs").Length);
    }

    [Fact]
    public void AnExportFolderThatIsNotReachable_IsOneWarning_AndNothingIsCreated()
    {
        using var folder = new TempFolder();
        var settings = new ConverterSettings { TopSolidExportPath = folder.File("not-there") };

        var warnings = CncMover.MoveToProjectFolder(BatchWithTheThreeSheets(), settings);

        Assert.Single(warnings);
        Assert.Contains("niet bereikbaar", warnings[0]);
        Assert.False(Directory.Exists(folder.File("not-there")));
    }

    [Fact]
    public void TwoJobsWithTheSameSheetNames_InTheirOwnExportFolders_NeverMeet()
    {
        using var folder = new TempFolder();
        string export = Directory.CreateDirectory(folder.File("export")).FullName;
        var settings = new ConverterSettings { TopSolidExportPath = export };
        var batchOne = new Batch { Name = "Customer-One" };
        var batchTwo = new Batch { Name = "Customer-Two" };
        foreach (var batch in new[] { batchOne, batchTwo })
        {
            var plan = new Plan { PlanName = "001" };
            plan.Sheets.Add(new Sheet { Name = "MELA_BLANC_18#01" });
            batch.Plans.Add(plan);
            Directory.CreateDirectory(Path.Combine(export, batch.Name));
            File.WriteAllText(Path.Combine(export, batch.Name, "MELA_BLANC_18#01.xcs"), "program of " + batch.Name);
        }

        CncMover.MoveToProjectFolder(batchTwo, settings);
        CncMover.MoveToProjectFolder(batchOne, settings);

        Assert.Equal("program of Customer-One", File.ReadAllText(Path.Combine(ProjectFolder(export, "Customer-One"), "MELA_BLANC_18#01.xcs")));
        Assert.Equal("program of Customer-Two", File.ReadAllText(Path.Combine(ProjectFolder(export, "Customer-Two"), "MELA_BLANC_18#01.xcs")));
    }

    // ---------------------------------------------------------------- the whole conversion

    private static ConversionResult ConvertSample(string export, string outFolder)
    {
        return new Converter().Convert(
            TestPaths.InfoFile, TestPaths.PositionFile, TestPaths.MaterialsFile, outFolder, outFolder,
            new ConverterSettings { TopSolidExportPath = export }, TestPaths.GoldenPlanDate);
    }

    [Fact]
    public void TheConversion_MovesThePrograms_AndTheXmlPointsToThem()
    {
        using var folder = new TempFolder();
        string export = ExportWithAllPrograms(folder);
        string outFolder = Directory.CreateDirectory(folder.File("out")).FullName;

        var result = ConvertSample(export, outFolder);

        Assert.Empty(result.Warnings);
        Assert.False(Directory.Exists(SourceFolder(export)));

        var xml = System.Xml.Linq.XDocument.Load(Path.Combine(outFolder, Project + ".xml"));
        string[] cncPaths = xml.Descendants("CNCFilename").Select(e => e.Value).ToArray();
        Assert.Equal(3, cncPaths.Length);
        Assert.All(cncPaths, path => Assert.True(File.Exists(path), "the XML points to a file that is not there: " + path));
        Assert.All(cncPaths, path => Assert.Equal(ProjectFolder(export), Path.GetDirectoryName(path)));
    }

    [Fact]
    public void ABatchXmlThatIsAlreadyThere_RefusesTheJob_AndLeavesTheProgramsAsTheyWere()
    {
        using var folder = new TempFolder();
        string export = ExportWithAllPrograms(folder);
        string outFolder = Directory.CreateDirectory(folder.File("out")).FullName;
        File.WriteAllText(Path.Combine(outFolder, Project + ".xml"), "an earlier job");

        var error = Assert.Throws<ConversionException>(() => ConvertSample(export, outFolder));

        Assert.False(error.IsTemporary);
        Assert.Contains("Batch al aanwezig", error.Message);
        Assert.Contains(Project + ".xml", error.Message);
        Assert.Equal(3, Directory.GetFiles(SourceFolder(export)).Length);
        Assert.False(Directory.Exists(Path.Combine(export, "CNC")));
    }

    [Fact]
    public void ALabelCsvOfTheBatchThatIsAlreadyThere_RefusesTheJob_AndLeavesEverythingAsItWas()
    {
        // DSSClient moves the batch XML to its archive once it has read it, but the label CSVs stay (Daan, 2026-12-25). A
        // later export with the same project name must not overwrite the labels (or programs) of a job still in the warehouse.
        using var folder = new TempFolder();
        string export = ExportWithAllPrograms(folder);
        string outFolder = Directory.CreateDirectory(folder.File("out")).FullName;
        string earlierLabels = Path.Combine(outFolder, Project + "_002.csv");
        File.WriteAllText(earlierLabels, "labels of the earlier job");

        var error = Assert.Throws<ConversionException>(() => ConvertSample(export, outFolder));

        Assert.False(error.IsTemporary);                                       // the job goes to _Fout
        Assert.Contains("Batch al aanwezig", error.Message);
        Assert.Contains(Project + "_002.csv", error.Message);
        Assert.Equal("labels of the earlier job", File.ReadAllText(earlierLabels));
        Assert.Single(Directory.GetFiles(outFolder));                          // nothing written
        Assert.Equal(3, Directory.GetFiles(SourceFolder(export)).Length);      // no program moved
        Assert.False(Directory.Exists(Path.Combine(export, "CNC")));
    }

    [Fact]
    public void WhenWritingFailsHalfway_TheLabelCsvsAlreadyPutInPlaceAreRemoved_SoANewAttemptIsNotRefused()
    {
        using var folder = new TempFolder();
        string outFolder = Directory.CreateDirectory(folder.File("out")).FullName;
        string xmlPath = Path.Combine(outFolder, "Job.xml");
        var labelFiles = new List<PendingFile>
        {
            new() { Path = Path.Combine(outFolder, "Job_001.csv"), Content = new byte[] { 1 } },
            new() { Path = Path.Combine(outFolder, "Job_002.csv"), Content = new byte[] { 2 } },
        };

        // Only the LAST step fails: a folder named Job.xml stands where the XML must go, so the label CSVs are already
        // renamed into place when the XML cannot be (a file cannot be renamed onto a folder).
        Directory.CreateDirectory(xmlPath);

        Exception? error = Record.Exception(() => OutputWriter.Write(outFolder, outFolder, labelFiles,
            new PendingFile { Path = xmlPath, Content = new byte[] { 3 } }, "Job"));

        Assert.True(error is IOException || error is UnauthorizedAccessException, "unexpected: " + error);
        Assert.Empty(Directory.GetFiles(outFolder)); // no label CSV and no .tmp left
    }
}
