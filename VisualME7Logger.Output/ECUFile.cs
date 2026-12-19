using System;
using System.Collections.Generic;
using System.Text;
using VisualME7Logger.Common;
using System.IO;
using System.Diagnostics;

namespace VisualME7Logger.Configuration
{
    public class ECUFile
    {
        public VersionInfo VersionInfo { get; private set; }
        public CommunicationInfo CommunicationInfo { get; private set; }
        public IdentificationInfo IdentificationInfo { get; private set; }
        public Measurements Measurements { get; private set; }

        public string FilePath { get; private set; }
        public string FileName { get { return Path.GetFileName(this.FilePath); } }

        public ECUFile(string filePath)
        {
            this.FilePath = filePath;
            VersionInfo = new VersionInfo();
            CommunicationInfo = new CommunicationInfo();
            IdentificationInfo = new IdentificationInfo();
            Measurements = new Measurements();
        }

        public void Open()
        {
            VersionInfo = null;
            CommunicationInfo = null;
            IdentificationInfo = null;
            Measurements = null;

            try
            {
                using (StreamReader sr = new StreamReader(this.FilePath, Encoding.Latin1))
                {
                    string line;
                    while ((line = sr.ReadLine()) != null)
                    {
                        if (VersionInfo == null && line == "[Version]")
                        {
                            VersionInfo = new VersionInfo();
                        }
                        else if (VersionInfo != null && !VersionInfo.Complete)
                        {
                            VersionInfo.ReadLine(line);
                        }
                        else if (CommunicationInfo == null && line == "[Communication]")
                        {
                            CommunicationInfo = new CommunicationInfo();
                        }
                        else if (CommunicationInfo != null && !CommunicationInfo.Complete)
                        {
                            CommunicationInfo.ReadLine(line);
                        }
                        else if (IdentificationInfo == null && line == "[Identification]")
                        {
                            IdentificationInfo = new IdentificationInfo();
                        }
                        else if (IdentificationInfo != null && !IdentificationInfo.Complete)
                        {
                            IdentificationInfo.ReadLine(line);
                        }
                        else if (Measurements == null && line == "[Measurements]")
                        {
                            Measurements = new Measurements();
                        }
                        else if (Measurements != null && !Measurements.Complete)
                        {
                            Measurements.ReadLine(line);
                        }
                    }
                }
            }
            catch { }

            if (VersionInfo == null)
            {
                VersionInfo = new VersionInfo();
            }
            if (CommunicationInfo == null)
            {
                CommunicationInfo = new CommunicationInfo();
            }
            if (IdentificationInfo == null)
            {
                IdentificationInfo = new IdentificationInfo();
            }
            if (Measurements == null)
            {
                Measurements = new Measurements();
            }
        }

        public void UpdateCommunicationInfo(string connect, string communicate, string logSpeed)
        {
            string text = File.ReadAllText(this.FilePath, Encoding.Latin1);
            string newline = text.Contains("\r\n") ? "\r\n" : "\n";
            string[] lines = text.Split(new string[] { "\r\n", "\n" }, StringSplitOptions.None);
            bool inComm = false;
            bool connectUpdated = false;
            bool communicateUpdated = false;
            bool logSpeedUpdated = false;

            for (int i = 0; i < lines.Length; ++i)
            {
                string line = lines[i];
                if (line == "[Communication]")
                {
                    inComm = true;
                    continue;
                }
                if (inComm && line.StartsWith("["))
                {
                    break;
                }
                if (!inComm)
                {
                    continue;
                }
                if (TryReplaceCommValue(line, "Connect", connect, out line))
                {
                    lines[i] = line;
                    connectUpdated = true;
                }
                else if (TryReplaceCommValue(line, "Communicate", communicate, out line))
                {
                    lines[i] = line;
                    communicateUpdated = true;
                }
                else if (TryReplaceCommValue(line, "LogSpeed", logSpeed, out line))
                {
                    lines[i] = line;
                    logSpeedUpdated = true;
                }
            }

            if (!connectUpdated || !communicateUpdated || !logSpeedUpdated)
            {
                throw new InvalidDataException("[Communication] settings failed to update properly in ecu file.");
            }

            File.WriteAllText(this.FilePath, string.Join(newline, lines), Encoding.Latin1);
            this.CommunicationInfo.Connect = connect;
            this.CommunicationInfo.Communicate = communicate;
            this.CommunicationInfo.LogSpeed = logSpeed;
        }

        static bool TryReplaceCommValue(string line, string key, string value, out string updated)
        {
            updated = line;
            int eq = line.IndexOf('=');
            if (eq < 0 || line.Substring(0, eq).Trim() != key)
            {
                return false;
            }
            string rest = line.Substring(eq + 1);
            int comment = rest.IndexOf(';');
            updated = line.Substring(0, eq + 1) + " " + value +
                (comment >= 0 ? " " + rest.Substring(comment).TrimStart() : string.Empty);
            return true;
        }

        public static ECUFile Create(string imageFilePath)
        {
            VisualME7Logger.Output.LoggerTools tools = VisualME7Logger.Output.LoggerTools.Resolve(
                VisualME7Logger.Output.AppPaths.LoggerHome);
            if (!tools.IsReady || string.IsNullOrEmpty(tools.InfoExe))
            {
                throw new Exception(tools.Error ?? "me7info.exe was not found.");
            }

            using (Process p = new Process())
            {
                if (tools.Kind == VisualME7Logger.Output.LoggerKind.Modern)
                {
                    p.StartInfo = new ProcessStartInfo(tools.InfoExe, "ecu \"" + imageFilePath + "\"");
                    p.StartInfo.WorkingDirectory = VisualME7Logger.Output.AppPaths.EcusDir;
                }
                else
                {
                    p.StartInfo = new ProcessStartInfo(tools.InfoExe, "\"" + imageFilePath + "\"");
                    p.StartInfo.WorkingDirectory = tools.WorkingDirectory;
                }
                p.StartInfo.UseShellExecute = false;
                p.StartInfo.CreateNoWindow = true;
                p.StartInfo.RedirectStandardOutput = true;
                p.StartInfo.RedirectStandardError = true;
                p.StartInfo.RedirectStandardInput = true;
                p.Start();
                p.WaitForExit(10000);

                if (p.ExitCode == 0)
                {
                    if (tools.Kind == VisualME7Logger.Output.LoggerKind.Modern)
                    {
                        string ecuPath = Path.Combine(VisualME7Logger.Output.AppPaths.EcusDir,
                            Path.GetFileNameWithoutExtension(imageFilePath) + ".ecu");
                        if (File.Exists(ecuPath))
                        {
                            return new ECUFile(ecuPath);
                        }
                    }
                    string line;
                    while ((line = p.StandardError.ReadLine()) != null)
                    {
                        if (line.StartsWith("written output to file "))
                        {
                            return new ECUFile(line.Replace("written output to file ", string.Empty));
                        }
                    }
                    string stdout = p.StandardOutput.ReadToEnd();
                    if (!string.IsNullOrWhiteSpace(stdout))
                    {
                        throw new Exception(stdout);
                    }
                }
                else
                {
                    throw new Exception(p.StandardError.ReadToEnd());
                }
            }
            throw new Exception("Unknown error occurred");
        }
    }

    public class ConfigFile
    {
        public Measurements Measurements { get; private set; }
        public string ECUCharacteristics { get; private set; }
        public short SamplesPerSecond { get; private set; }
        public string FilePath { get; set; }
        public List<string> Groups { get; private set; }

        public ConfigFile(string filePath)
        {
            this.FilePath = filePath;
            this.Measurements = new Measurements();
            this.Groups = new List<string>();
        }
        public ConfigFile(string filePath, string ecuCharacteristics)
            : this(filePath)
        {
            this.ECUCharacteristics = ecuCharacteristics;
        }
        public ConfigFile(string filePath, string ecuCharacteristics, Measurements measurements)
            : this(filePath, ecuCharacteristics)
        {
            this.Measurements = measurements;
        }

        public void Write()
        {
            using (StreamWriter writer = new StreamWriter(this.FilePath, false, Encoding.Latin1))
            {
                writer.WriteLine("ECUCharacteristics = {0}", ECUCharacteristics);
                if (SamplesPerSecond > 0)
                {
                    writer.WriteLine("SamplesPerSecond = {0}", SamplesPerSecond);
                }
                writer.WriteLine("");
                foreach (string group in Groups)
                {
                    writer.WriteLine("@{0}", group);
                }
                foreach (Measurement m in Measurements.Values)
                {
                    writer.WriteLine("{0};{1}; {2}",
                        m.Name.PadRight(16),
                        m.Alias.PadRight(37),
                        m.Comment);
                }
            }
        }

        public void Read()
        {
            this.Measurements = new Measurements();
            this.Groups = new List<string>();
            bool logVariables = false;
            bool sawChannels = false;
            try
            {
                using (StreamReader reader = new StreamReader(this.FilePath, Encoding.Latin1))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        if (string.IsNullOrWhiteSpace(line))
                        {
                            continue;
                        }
                        line = line.Trim();
                        if (line.StartsWith(";"))
                        {
                            continue;
                        }
                        if (line == "[LogVariables]")
                        {
                            logVariables = true;
                            continue;
                        }
                        if (line.StartsWith("["))
                        {
                            logVariables = false;
                            continue;
                        }
                        if (line.StartsWith("ECUCharacteristics"))
                        {
                            this.ECUCharacteristics = line.Split('=')[1].Trim();
                            continue;
                        }
                        if (line.StartsWith("SamplesPerSecond"))
                        {
                            try
                            {
                                this.SamplesPerSecond = short.Parse(line.Split('=')[1].Trim());
                            }
                            catch { }
                            continue;
                        }
                        if (line.StartsWith("@"))
                        {
                            string group = line.Substring(1).Trim();
                            if (group.Length > 0 && !this.Groups.Contains(group))
                            {
                                this.Groups.Add(group);
                            }
                            sawChannels = true;
                            continue;
                        }
                        if (logVariables || line.IndexOf('=') < 0)
                        {
                            this.Measurements.ReadLine(line);
                            sawChannels = true;
                        }
                    }
                }
            }
            catch { }

            if (!sawChannels)
            {
                this.Groups.Add("Typical");
            }
        }

        public string ResolveEcuPath()
        {
            if (string.IsNullOrWhiteSpace(ECUCharacteristics))
            {
                return null;
            }
            if (Path.IsPathRooted(ECUCharacteristics) && File.Exists(ECUCharacteristics))
            {
                return Path.GetFullPath(ECUCharacteristics);
            }
            string cfgDir = string.IsNullOrEmpty(FilePath) ? null : Path.GetDirectoryName(FilePath);
            if (!string.IsNullOrEmpty(cfgDir))
            {
                string besideCfg = Path.GetFullPath(Path.Combine(cfgDir, ECUCharacteristics));
                if (File.Exists(besideCfg))
                {
                    return besideCfg;
                }
            }
            string inEcus = Path.Combine(VisualME7Logger.Output.AppPaths.EcusDir, Path.GetFileName(ECUCharacteristics));
            if (File.Exists(inEcus))
            {
                return inEcus;
            }
            return null;
        }

        public static string RelativizeEcuPath(string cfgPath, string ecuPath)
        {
            if (string.IsNullOrEmpty(ecuPath))
            {
                return ecuPath;
            }
            string cfgDir = Path.GetDirectoryName(Path.GetFullPath(cfgPath));
            string fullEcu = Path.GetFullPath(ecuPath);
            if (string.IsNullOrEmpty(cfgDir))
            {
                return Path.GetFileName(fullEcu);
            }
            Uri cfgUri = new Uri(AppendSlash(cfgDir));
            Uri ecuUri = new Uri(fullEcu);
            string relative = Uri.UnescapeDataString(cfgUri.MakeRelativeUri(ecuUri).ToString()).Replace('/', Path.DirectorySeparatorChar);
            return string.IsNullOrEmpty(relative) ? Path.GetFileName(fullEcu) : relative;
        }

        static string AppendSlash(string dir)
        {
            if (dir.EndsWith(Path.DirectorySeparatorChar.ToString()) || dir.EndsWith(Path.AltDirectorySeparatorChar.ToString()))
            {
                return dir;
            }
            return dir + Path.DirectorySeparatorChar;
        }

        public void ExpandGroups(ECUFile ecuFile)
        {
            if (ecuFile == null)
            {
                return;
            }
            Dictionary<string, List<string>> groups = LoadGroups();
            foreach (string group in Groups)
            {
                List<string> names;
                if (!groups.TryGetValue(group, out names))
                {
                    continue;
                }
                if (names.Count == 1 && names[0] == "*")
                {
                    foreach (Measurement m in ecuFile.Measurements.Values)
                    {
                        AddChannel(m.Name);
                    }
                    continue;
                }
                foreach (string name in names)
                {
                    AddChannel(name);
                }
            }
        }

        void AddChannel(string name)
        {
            if (this.Measurements[name] == null)
            {
                Measurement m = new Measurement();
                m.Read(name);
                this.Measurements.AddMeasurement(m);
            }
        }

        static Dictionary<string, List<string>> LoadGroups()
        {
            Dictionary<string, List<string>> groups = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
            string path = FindGroupsYaml();
            if (path == null)
            {
                return groups;
            }
            string current = null;
            bool inGroups = false;
            bool inList = false;
            foreach (string raw in File.ReadAllLines(path))
            {
                string line = raw;
                int comment = line.IndexOf('#');
                if (comment >= 0)
                {
                    line = line.Substring(0, comment);
                }
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }
                if (!char.IsWhiteSpace(raw[0]) && raw.TrimEnd().EndsWith(":"))
                {
                    inGroups = raw.Trim() == "groups:";
                    current = null;
                    inList = false;
                    continue;
                }
                if (!inGroups)
                {
                    continue;
                }
                string trimmed = line.Trim();
                if (trimmed.StartsWith("- "))
                {
                    if (current != null)
                    {
                        groups[current].Add(Unquote(trimmed.Substring(2).Trim().TrimEnd(',')));
                    }
                    continue;
                }
                int colon = trimmed.IndexOf(':');
                if (colon > 0 && !trimmed.StartsWith("["))
                {
                    current = trimmed.Substring(0, colon).Trim();
                    groups[current] = new List<string>();
                    string rest = trimmed.Substring(colon + 1).Trim();
                    inList = rest.StartsWith("[") && !rest.Contains("]");
                    AddListItems(groups[current], rest);
                    continue;
                }
                if (inList && current != null)
                {
                    AddListItems(groups[current], trimmed);
                    if (trimmed.Contains("]"))
                    {
                        inList = false;
                    }
                }
            }
            return groups;
        }

        static void AddListItems(List<string> names, string text)
        {
            text = text.Trim().TrimStart('[').TrimEnd(']').Trim();
            if (text.Length == 0)
            {
                return;
            }
            foreach (string part in text.Split(','))
            {
                string name = Unquote(part.Trim());
                if (name.Length > 0)
                {
                    names.Add(name);
                }
            }
        }

        static string Unquote(string value)
        {
            if (value.Length >= 2 && value[0] == '"' && value[value.Length - 1] == '"')
            {
                return value.Substring(1, value.Length - 2);
            }
            return value;
        }

        static string FindGroupsYaml()
        {
            VisualME7Logger.Output.LoggerTools tools = VisualME7Logger.Output.LoggerTools.Resolve(
                VisualME7Logger.Output.AppPaths.LoggerHome);
            string[] roots = new string[]
            {
                tools.Home,
                tools.LoggerExe == null ? null : Path.GetDirectoryName(tools.LoggerExe),
                VisualME7Logger.Output.AppPaths.SuggestedLoggerHome
            };
            foreach (string root in roots)
            {
                if (string.IsNullOrEmpty(root))
                {
                    continue;
                }
                string[] candidates = new string[]
                {
                    Path.Combine(root, "config", "groups.yaml"),
                    Path.Combine(root, "build", "config", "groups.yaml")
                };
                foreach (string candidate in candidates)
                {
                    if (File.Exists(candidate))
                    {
                        return candidate;
                    }
                }
            }
            return null;
        }
    }

    public class Measurements
    {
        private List<Measurement> measurements = new List<Measurement>();
        private Dictionary<string, Measurement> measurementsByName = new Dictionary<string, Measurement>();
        public IEnumerable<Measurement> Values
        {
            get { return this.measurements; }
        }
        public Measurement this[string name]
        {
            get
            {
                if (this.measurementsByName.ContainsKey(name))
                {
                    return measurementsByName[name];
                }
                return null;
            }
        }

        internal bool Complete { get; private set; }
        internal void ReadLine(string line)
        {
            if (!string.IsNullOrWhiteSpace(line) &&
                !line.TrimStart().StartsWith(";"))
            {
                Measurement m = new Measurement();
                if (m.Read(line))
                {
                    this.AddMeasurement(m);
                }
            }
        }

        public void AddMeasurement(Measurement m)
        {
            this.measurements.Add(m);
            this.measurementsByName[m.Name] = m;
        }
    }

    public class Measurement
    {
        public string Name { get; private set; }
        public string Alias { get; private set; }
        public string Address { get; private set; }
        public short Size { get; private set; }
        public string BitMask { get; private set; }
        public string Unit { get; private set; }
        public bool Signed { get; private set; }
        public bool Inverse { get; private set; }
        public decimal Factor { get; private set; }
        public decimal Offset { get; private set; }
        public string Comment { get; private set; }

        public bool Selected { get; set; }

        internal bool Read(string line)
        {
            string[] parts = line.Split(',');
            if (parts.Length >= 11)
            {
                Name = parts[0].Trim();
                Alias = parts[1].Trim().Replace("{", "").Replace("}", "");
                Address = parts[2].Trim();
                try { Size = short.Parse(parts[3].Trim()); }
                catch { }
                BitMask = parts[4].Trim();
                Unit = parts[5].Trim().Replace("{", "").Replace("}", "");
                Signed = parts[6].Trim() == "1";
                Inverse = parts[7].Trim() == "1";
                try { Factor = decimal.Parse(parts[8].Trim(), VisualME7Logger.Log.ME7LoggerLog.CultureInfo); }
                catch { }
                try { Offset = decimal.Parse(parts[9].Trim(), VisualME7Logger.Log.ME7LoggerLog.CultureInfo); }
                catch { }
                Comment = parts[10].Trim().Replace("{", "").Replace("}", "");
                return true;
            }
            else
            {
                this.Name = line;
                if (Name.IndexOf(" ") > -1)
                    this.Name = Name.Substring(0, Name.IndexOf(" "));
                return true;
            }
        }

        public override string ToString()
        {
            if (!string.IsNullOrEmpty(Alias))
            {
                return string.Format("{0} - ({1})",
                    this.Alias,
                    this.Name);
            }

            return string.Format("{0}",
                this.Name);
        }
    }

    public class VersionInfo
    {
        public string Version { get; private set; }

        internal bool Complete { get; private set; }
        internal void ReadLine(string line)
        {
            string[] parts = line.Split('=');
            if (parts.Length == 2)
            {
                parts[0] = parts[0].Trim();
                parts[1] = parts[1].Trim().Trim('"');
                if (parts[0] == "Version")
                {
                    Version = parts[1];
                    this.Complete = true;
                }
                return;
            }
            throw new Exception("Invalid line for [Version]");
        }
    }
}
