using TsDssConverter.Core;

namespace TsDssConverter.Tray;

/// <summary>
/// ALL texts of the user interface, in Dutch, French and English, in one place so they are easy to change.
/// The three versions of a text always sit next to each other: nl, fr, en. The language is chosen by
/// <see cref="Localizer"/>. (Error messages of the conversion itself are in Core\Messages.cs.)
/// </summary>
internal static class Strings
{
    private static string T(string dutch, string french, string english) => Localizer.T(dutch, french, english);

    // ---- Names that are the same in every language ----
    public const string AppName = "TsDssConverter";
    public const string BannerSubtitle = "Automatic nesting job transfer from TOPSOLID to DUIVESTEIN"; // English in every language, like DssLabelTemplate's banner
    public const string DeveloperCredit = "Dev.: Daan Verhoost";
    public const string CompanyName = "ROGIERS NV/SA";
    public const string CompanyUrl = "https://www.rogiers.be/";
    public const string CreditSeparator = " | ";  // between the credit and the app version, top right
    public const string UserGuideUrl = "https://github.com/Ruu-D/TsDssConverter"; // opened by the user-guide icon

    /// <summary>At the top right of the settings window, after the credit, e.g. "App version: 1.0.0".</summary>
    public static string AppVersion(string version) => T(
        $"App-versie: {version}",
        $"Version app : {version}",
        $"App version: {version}");

    /// <summary>The tooltip of the user-guide icon right after the app version.</summary>
    public static string UserGuideTooltip => T(
        "Gebruikershandleiding (opent de website)",
        "Guide d'utilisation (ouvre le site web)",
        "User guide (opens the website)");

    // ---- Language box: its title has all three languages, so it can be found in any language ----
    public const string LanguageTitle = "Taal / Langue / Language";
    public const string LanguageDutch = "Dutch - Nederlands";
    public const string LanguageFrench = "French - Français";
    public const string LanguageEnglish = "English - Engels";

    // ---- Tray menu ----
    public static string MenuSettings => T("Instellingen…", "Paramètres…", "Settings…");
    public static string MenuScanNow => T("Nu scannen", "Analyser maintenant", "Scan now");
    public static string MenuPause => T("Pauzeren", "Suspendre", "Pause");
    public static string MenuResume => T("Hervatten", "Reprendre", "Resume");
    public static string MenuOpenLogFolder => T("Open logmap", "Ouvrir le dossier des journaux", "Open log folder");
    public static string MenuOpenMaterials => T("Open materiaaltabel", "Ouvrir table des matériaux", "Open materials table");
    public static string MenuExit => T("Afsluiten", "Quitter", "Exit");

    // ---- Demo menu (only with the --demo switch) ----
    public static string MenuDemoOk => T("Demo: conversie OK", "Démo : conversion OK", "Demo: conversion OK");
    public static string MenuDemoBusy => T("Demo: bezig", "Démo : en cours", "Demo: busy");
    public static string MenuDemoError => T("Demo: conversie mislukt", "Démo : conversion échouée", "Demo: conversion failed");
    public static string DemoOkMessage => T("3 platen, 12 labels", "3 panneaux, 12 étiquettes", "3 sheets, 12 labels");
    public static string DemoErrorMessage => T(
        "Materiaal 'White_18' staat niet in materials.csv.\r\nMateriaal 'White_9' staat niet in materials.csv.",
        "Le matériau 'White_18' ne figure pas dans materials.csv.\r\nLe matériau 'White_9' ne figure pas dans materials.csv.",
        "Material 'White_18' is not in materials.csv.\r\nMaterial 'White_9' is not in materials.csv.");

    // ---- Tray tooltip ----
    public static string TooltipNothingYet => T(
        "TsDssConverter - nog geen conversies",
        "TsDssConverter - aucune conversion pour l'instant",
        "TsDssConverter - no conversions yet");

    public static string TooltipLast(string project, bool success, DateTime time)
    {
        string result = success ? "OK" : T("FOUT", "ERREUR", "ERROR");
        return T(
            $"Laatste: {project} {result} {time:HH:mm}",
            $"Dernière : {project} {result} {time:HH:mm}",
            $"Last: {project} {result} {time:HH:mm}");
    }

    public static string TooltipPausedSuffix => T(" (gepauzeerd)", " (suspendu)", " (paused)");

    // ---- Balloon (only on errors) ----
    public static string BalloonErrorTitle(string project) => T(
        $"Conversie mislukt: {project}",
        $"Conversion échouée : {project}",
        $"Conversion failed: {project}");

    public static string BalloonSettingsTitle => T("Instellingen", "Paramètres", "Settings");

    public static string BalloonFolderTitle => T(
        "TopSolid-exportmap niet bereikbaar",
        "Dossier d'export TopSolid inaccessible",
        "TopSolid export folder not reachable");

    /// <summary>In the list of conversions, for a problem that is not about one project.</summary>
    public const string NoProject = "-";

    // ---- Settings window ----
    public static string WindowTitle => T(
        "TsDssConverter - Instellingen", "TsDssConverter - Paramètres", "TsDssConverter - Settings");

    public static string StartWithWindows => T("Start met Windows", "Démarrer avec Windows", "Start with Windows");

    public static string ExportFolder => T(
        "TopSolid-exportmap (XLSX en CNC-programma's .xcs)",
        "Dossier d'export TopSolid (XLSX et programmes CNC .xcs)",
        "TopSolid export folder (XLSX and CNC programs .xcs)");

    public static string BatchFolder => T(
        "Duivestein-batchmap (XML, opdrachten)",
        "Dossier des commandes Duivestein (XML)",
        "Duivestein batch folder (XML, jobs)");

    public static string LabelFolder => T(
        "Duivestein-labelmap (CSV)",
        "Dossier des étiquettes Duivestein (CSV)",
        "Duivestein label folder (CSV)");

    public static string Browse => T("Bladeren…", "Parcourir…", "Browse…");

    // The button under a folder that opens the file with the column names (columns-li.txt / columns-lp.txt).
    // "Config" is the same in every language, like the names above.
    public const string ConfigButton = "Config";

    public static string ColumnsInfoHint => T(
        "Kolomnamen in -LI.xlsx (label-info) aanpassen als TopSolid ze anders noemt",
        "Modifier les noms de colonnes de -LI.xlsx (infos étiquettes) si TopSolid les nomme autrement",
        "Edit the column names in -LI.xlsx (label info) if TopSolid names them differently");

    public static string ColumnsPositionHint => T(
        "Kolomnamen in -LP.xlsx (labelpositie) aanpassen als TopSolid ze anders noemt",
        "Modifier les noms de colonnes de -LP.xlsx (position des étiquettes) si TopSolid les nomme autrement",
        "Edit the column names in -LP.xlsx (label position) if TopSolid names them differently");

    public static string ColumnsLabelHint => T(
        "Namen van de 10 extra beschrijvingskolommen (DESC1 – DESC10) in het label-CSV aanpassen",
        "Modifier les noms des 10 colonnes de description supplémentaires (DESC1 – DESC10) du CSV des étiquettes",
        "Edit the names of the 10 extra description columns (DESC1 – DESC10) in the label CSV");

    // The round button at the right end of the blue bar that opens materials.csv (2.0.0-alpha.4, Daan: it replaces the grey
    // "Open materiaaltabel" button under the Config buttons; the tray menu keeps its own text).
    public static string MaterialsButton => T("Materiaallijst", "Liste des matériaux", "Material list");

    /// <summary>The button next to the title of the list of conversions: opens the folder with the log files.</summary>
    public static string OpenLogButton => T("Open logmap", "Ouvrir logs", "Open log");

    /// <summary>The button left of "Open log": puts the failed projects back in the export folder to convert them again.</summary>
    public static string RetryFailedButton => T("Herstart mislukte", "Réessayez échoué", "Retry failed");

    /// <summary>The button left of "Retry failed": empties the list of conversions in the window (the log files keep everything).</summary>
    public static string ClearHistoryButton => T("Conversielijst wissen", "Effacer la liste", "Clear conversion list");

    // ---- Retry failed: what the user is told (only when there is something to say; a success is silent) ----
    public static string RetryNothingFound => T(
        "Er zijn geen mislukte projecten om opnieuw te proberen.",
        "Il n'y a aucun projet échoué à réessayer.",
        "There are no failed projects to retry.");

    public static string RetryBlocked(IEnumerable<string> projects) => T(
        "Niet opnieuw gestart: in de TopSolid-exportmap staan al bestanden met dezelfde naam voor: " + string.Join(", ", projects) +
        ". Verwijder of verplaats die eerst.",
        "Non relancé : le dossier d'export TopSolid contient déjà des fichiers portant le même nom pour : " + string.Join(", ", projects) +
        ". Supprimez-les ou déplacez-les d'abord.",
        "Not restarted: the TopSolid export folder already has files with the same name for: " + string.Join(", ", projects) +
        ". Remove or move those first.");

    public static string RetryProblem(string reason) => T(
        $"Mislukte projecten konden niet opnieuw worden gestart: {reason}",
        $"Les projets échoués n'ont pas pu être relancés : {reason}",
        $"The failed projects could not be restarted: {reason}");

    public static string LogRetryMovedBack(string project) => T(
        $"Herstart mislukt project: {project} (bestanden teruggezet in de exportmap).",
        $"Projet échoué relancé : {project} (fichiers remis dans le dossier d'export).",
        $"Retrying failed project: {project} (files put back in the export folder).");

    public static string LogRetryBlocked(string project) => T(
        $"Niet opnieuw gestart: {project} (er staan al bestanden met dezelfde naam in de exportmap).",
        $"Non relancé : {project} (des fichiers du même nom sont déjà dans le dossier d'export).",
        $"Not restarted: {project} (files with the same name are already in the export folder).");

    public static string LogRetryNothing => T(
        "Herstart mislukte: geen mislukte projecten gevonden.",
        "Réessayez échoué : aucun projet échoué trouvé.",
        "Retry failed: no failed projects found.");

    public static string FolderNotReachable => T(
        "Map niet bereikbaar. De instelling wordt toch bewaard.",
        "Dossier inaccessible. Le paramètre est quand même enregistré.",
        "Folder not reachable. The setting is saved anyway.");

    public static string LabelZeroPoint => T(
        "Nulpunt etiket nesting (vanuit welke hoek Duivestein meet)",
        "Point zéro étiquette nesting (le coin à partir duquel Duivestein mesure)",
        "Nesting label zero point (which corner Duivestein measures from)");

    // The four items of the reference-corner box, matching DSSClient's own "Oriëntatie" drop-down (Dutch names
    // are theirs exactly, so the customer recognises them). Choosing a corner sets FlipX / FlipY together.
    public static string ReferenceCornerBottomLeft => T("Linksonder", "Bas gauche", "Bottom-left");
    public static string ReferenceCornerTopLeft => T("Linksboven", "Haut gauche", "Top-left");
    public static string ReferenceCornerBottomRight => T("Rechtsonder", "Bas droite", "Bottom-right");
    public static string ReferenceCornerTopRight => T("Rechtsboven", "Haut droite", "Top-right");

    // The checkbox next to the reference corner, matching DSSClient's own "Gedraaid" checkbox: the batch XML's
    // per-plan Rotation node (0 or 90).
    public static string PlanRotated => T(
        "Gedraaid (plan-rotatie = 90°)",
        "Tourné (rotation du plan = 90°)",
        "Rotated (plan rotation = 90°)");

    public static string Save => T("Opslaan", "Enregistrer", "Save");
    public static string Cancel => T("Annuleren", "Annuler", "Cancel");

    // ---- The "Magic parameters" popup (2.0.1, Daan): the settings that are not in the window itself ----
    // The title is the same in every language, like "Config" (Daan's name for it).
    public const string MagicParametersTitle = "Magic parameters";

    /// <summary>The tooltip of the cog at the top right that opens the popup.</summary>
    public static string MagicParametersTooltip => T(
        "Magic parameters (geavanceerde instellingen)",
        "Magic parameters (paramètres avancés)",
        "Magic parameters (advanced settings)");

    public static string RescanCaption => T("Scaninterval", "Intervalle d'analyse", "Scan interval");

    public static string RescanHint => T(
        $"Hoe vaak de exportmap opnieuw wordt nagekeken, ook als Windows geen wijziging meldt ({AppSettings.MinRescanSeconds} – {AppSettings.MaxRescanSeconds} seconden).",
        $"La fréquence à laquelle le dossier d'export est vérifié, même si Windows ne signale aucun changement ({AppSettings.MinRescanSeconds} – {AppSettings.MaxRescanSeconds} secondes).",
        $"How often the export folder is checked again, also when Windows reports no change ({AppSettings.MinRescanSeconds} – {AppSettings.MaxRescanSeconds} seconds).");

    public static string Seconds => T("seconden", "secondes", "seconds");

    public static string TriggerCaption => T(
        "Wachten op het trigger-bestand (-TR.xlsx)",
        "Attendre le fichier déclencheur (-TR.xlsx)",
        "Wait for the trigger file (-TR.xlsx)");

    public static string TriggerHint => T(
        "Aan: pas converteren als TopSolid -TR.xlsx schrijft. Uit: converteren zodra -LI en -LP 10 s ongewijzigd zijn.",
        "Activé : convertir seulement quand TopSolid écrit -TR.xlsx. Désactivé : convertir dès que -LI et -LP n'ont pas changé pendant 10 s.",
        "On: convert only when TopSolid writes -TR.xlsx. Off: convert as soon as -LI and -LP have not changed for 10 s.");

    public static string CncExtensionCaption => T(
        "Extensie van de CNC-programma's", "Extension des programmes CNC", "Extension of the CNC programs");

    public static string CncExtensionHint => T(
        "De programma's die TopSolid per plaat schrijft, bv. MELA_BLANC_18#01.xcs.",
        "Les programmes que TopSolid écrit pour chaque panneau, p. ex. MELA_BLANC_18#01.xcs.",
        "The programs TopSolid writes for every sheet, e.g. MELA_BLANC_18#01.xcs.");

    public static string CncPrefixCaption => T(
        "Begin van het CNC-pad in de batch-XML",
        "Début du chemin CNC dans le XML",
        "Start of the CNC path in the batch XML");

    public static string CncPrefixHint => T(
        @"Vervangt de exportmap in de XML, bv. \\server\topsolid\Export\. Leeg laten als de machine de Z:-schijf kent.",
        @"Remplace le dossier d'export dans le XML, p. ex. \\server\topsolid\Export\. Laisser vide si la machine connaît le lecteur Z:.",
        @"Replaces the export folder in the XML, e.g. \\server\topsolid\Export\. Leave empty when the machine knows the Z: drive.");

    public static string CncPrefixPlaceholder => T("leeg = exportmap", "vide = dossier d'export", "empty = export folder");

    public static string CsvEncodingCaption => T(
        "Tekencodering van het label-CSV", "Encodage du CSV des étiquettes", "Character encoding of the label CSV");

    public static string CsvEncodingHint => T(
        "Hoe Duivestein de labelbestanden inleest. utf-8 is getest en werkt.",
        "Comment Duivestein lit les fichiers d'étiquettes. utf-8 est testé et fonctionne.",
        "How Duivestein reads the label files. utf-8 is tested and works.");

    public static string NoSpacesCaption => T(
        "Geen spaties in paden", "Pas d'espaces dans les chemins", "No spaces in paths");

    public static string NoSpacesHint => T(
        "Aan: een job wordt geweigerd (naar _Fout) als een pad in de batch-XML (labelbestanden, CNC-programma's) of de XML zelf een spatie bevat.",
        "Activé : un job est refusé (vers _Erreur) si un chemin dans le XML (fichiers d'étiquettes, programmes CNC) ou le XML lui-même contient un espace.",
        "On: a job is refused (to _Error) when a path in the batch XML (label files, CNC programs) or the XML itself contains a space.");

    public static string EncodingUtf8 => T("utf-8 (zonder BOM)", "utf-8 (sans BOM)", "utf-8 (without BOM)");
    public const string EncodingAnsi = "windows-1252 (ANSI)"; // the same in every language

    /// <summary>Above the path of settings.json at the bottom left of the popup.</summary>
    public static string SavedIn => T("Wordt bewaard in", "Enregistré dans", "Saved in");

    // ---- The safety net for unexpected errors (2.1.1, Program.CatchUnexpectedErrors) ----
    public static string LogUnexpectedError(string details) => T(
        $"Onverwachte fout (het programma werkt verder): {details}",
        $"Erreur inattendue (le programme continue) : {details}",
        $"Unexpected error (the program goes on): {details}");

    public static string LogUnexpectedErrorProgramStops(string details) => T(
        $"Onverwachte fout, het programma stopt: {details}",
        $"Erreur inattendue, le programme s'arrête : {details}",
        $"Unexpected error, the program stops: {details}");

    public static string LogMagicParametersSaved => T(
        "Magic parameters opgeslagen.", "Magic parameters enregistrés.", "Magic parameters saved.");

    // ---- History list ----
    public static string HistoryTitle => T("Laatste conversies", "Dernières conversions", "Last conversions");
    public static string HistoryTime => T("Tijd", "Heure", "Time");
    public static string HistoryProject => T("Project", "Projet", "Project");
    public static string HistoryResult => T("Resultaat", "Résultat", "Result");
    public static string HistoryMessage => T("Melding", "Message", "Message");
    public static string HistoryEmpty => T("Nog geen conversies.", "Aucune conversion pour l'instant.", "No conversions yet.");
    public static string ResultOk => "OK";
    public static string ResultError => T("Fout", "Erreur", "Error");

    // ---- 2.0.0, the Maestro skin: the title of the folders panel and the two tiles ----
    public static string FoldersTitle => T("Mappen", "Dossiers", "Folders");

    // The "v" before the title folds the folders panel up to one line (and ">" opens it again): the tooltip of that sign,
    // and the names before the three folders on the folded line.
    public static string FoldFolders => T("Mappen inklappen", "Replier les dossiers", "Fold the folders");
    public static string UnfoldFolders => T("Mappen uitklappen", "Déplier les dossiers", "Unfold the folders");
    public const string FoldedExport = "TopSolid";
    public static string FoldedBatch => T("Batch", "Commandes", "Batch");
    public static string FoldedLabels => T("Labels", "Étiquettes", "Labels");

    public static string StatusTitle => T("Status", "État", "Status");
    public static string StatusActive => T("Actief", "Actif", "Active");
    public static string StatusBusy => T("Bezig", "En cours", "Busy");
    public static string StatusPaused => T("Gepauzeerd", "Suspendu", "Paused");
    public static string StatusError => T("Fout", "Erreur", "Error");

    /// <summary>The Status tile while it watches: the export folder ...</summary>
    public static string StatusWatching(string folder) => T($"Bewaakt {folder}", $"Surveille {folder}", $"Watching {folder}");

    /// <summary>... and how often it looks.</summary>
    public static string StatusRescan(int seconds) => T(
        $"elke {seconds} s en bij wijziging",
        $"toutes les {seconds} s et en direct",
        $"every {seconds} s and on changes");

    public static string StatusBusyLine => T(
        "Bezig met converteren",
        "Conversion en cours",
        "A project is being converted");

    public static string StatusPausedLine1 => T("Er wordt niets geconverteerd", "Rien n'est converti", "Nothing is converted");
    public static string StatusPausedLine2 => T("Hervatten om verder te gaan", "Reprendre pour continuer", "Resume to continue");

    public static string StatusErrorLine1 => T("Zie de laatste conversies", "Voir les dernières conversions", "See the last conversions");

    public static string StatusErrorLine2 => T(
        $"Opgelost? {RetryFailedButton}",
        $"Corrigé ? {RetryFailedButton}",
        $"Once fixed: {RetryFailedButton}");

    public static string LastConversionTitle => T("Laatste conversie", "Dernière conversion", "Last conversion");

    /// <summary>The big value of the "Last conversion" tile, e.g. "14:32 OK" or "14:32 Fout".</summary>
    public static string LastConversionValue(DateTime time, bool success) => $"{time:HH:mm} {(success ? ResultOk : ResultError)}";

    /// <summary>The big value of the "Last conversion" tile while the list is empty.</summary>
    public const string NothingYetValue = "–";

    // ---- Messages in dialogs ----
    public static string FillAllFolders => T(
        "Vul alle drie de mappen in.",
        "Remplissez les trois dossiers.",
        "Fill in all three folders.");

    public static string SaveFailed(string reason) => T(
        $"De instellingen konden niet worden opgeslagen: {reason}",
        $"Les paramètres n'ont pas pu être enregistrés : {reason}",
        $"The settings could not be saved: {reason}");

    public static string StartWithWindowsFailed(string reason) => T(
        $"'Start met Windows' kon niet worden aangepast: {reason}",
        $"« Démarrer avec Windows » n'a pas pu être modifié : {reason}",
        $"'Start with Windows' could not be changed: {reason}");

    public static string DataFolderFailed(string folder, string reason) => T(
        $"De map {folder} kan niet worden aangemaakt of gebruikt ({reason}).\n\n" +
        "Maak de map zelf aan en geef alle gebruikers schrijfrechten, of vraag het aan de IT-afdeling.",
        $"Le dossier {folder} ne peut pas être créé ou utilisé ({reason}).\n\n" +
        "Créez le dossier vous-même et donnez à tous les utilisateurs les droits d'écriture, ou demandez-le au service informatique.",
        $"The folder {folder} cannot be created or used ({reason}).\n\n" +
        "Create the folder yourself and give all users write permission, or ask the IT department.");

    public static string CannotOpenFolder(string reason) => T(
        $"De map kon niet worden geopend: {reason}",
        $"Le dossier n'a pas pu être ouvert : {reason}",
        $"The folder could not be opened: {reason}");

    public static string CannotOpenFile(string reason) => T(
        $"Het bestand kon niet worden geopend: {reason}",
        $"Le fichier n'a pas pu être ouvert : {reason}",
        $"The file could not be opened: {reason}");

    public static string CannotOpenLink(string reason) => T(
        $"De website kon niet worden geopend: {reason}",
        $"Le site web n'a pas pu être ouvert : {reason}",
        $"The website could not be opened: {reason}");

    // ---- Log lines ----
    public static string LogStarted(string version, string folder) => T(
        $"{AppName} {version} gestart. Gegevensmap: {folder}",
        $"{AppName} {version} démarré. Dossier de données : {folder}",
        $"{AppName} {version} started. Data folder: {folder}");

    public static string LogExiting => T("Afgesloten door de gebruiker.", "Fermé par l'utilisateur.", "Closed by the user.");
    public static string LogSettingsSaved => T("Instellingen opgeslagen.", "Paramètres enregistrés.", "Settings saved.");

    public static string LogSettingsReloaded => T(
        "settings.json werd buiten het programma gewijzigd: de nieuwe instellingen worden gebruikt.",
        "settings.json a été modifié en dehors du programme : les nouveaux paramètres sont utilisés.",
        "settings.json was changed outside the program: the new settings are used.");

    /// <summary>settings.json was edited by hand and now has a mistake (balloon, log).</summary>
    public static string SettingsReloadFailed(string path, string reason) => T(
        $"settings.json werd gewijzigd maar bevat een fout ({reason}). De vorige instellingen blijven in gebruik tot het bestand verbeterd is: {path}",
        $"settings.json a été modifié mais contient une erreur ({reason}). Les paramètres précédents restent utilisés jusqu'à ce que le fichier soit corrigé : {path}",
        $"settings.json was changed but contains a mistake ({reason}). The previous settings stay in use until the file is fixed: {path}");
    public static string LogPaused => T("Gepauzeerd.", "Suspendu.", "Paused.");
    public static string LogResumed => T("Hervat.", "Repris.", "Resumed.");
    public static string LogScanNow => T("Nu scannen gevraagd.", "Analyse immédiate demandée.", "Scan now requested.");

    public static string LogLanguageChanged(string code) => T(
        $"Taal gewijzigd naar: {code}",
        $"Langue changée en : {code}",
        $"Language changed to: {code}");

    public static string LogResult(string project, string message) => T(
        $"Conversie {project}: {message}",
        $"Conversion {project} : {message}",
        $"Conversion {project}: {message}");
}
