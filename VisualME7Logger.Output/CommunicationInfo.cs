using System;
using System.Collections.Generic;
using System.Linq;

namespace VisualME7Logger.Common
{
    public class CommunicationInfo
    {
        public string Connect { get; internal set; }
        private List<string> connectPossibleValues = new List<string>();
        public IEnumerable<string> ConnectPossibleValues { get { return connectPossibleValues; } }

        public string Communicate { get; internal set; }
        private List<string> communicatePossibleValues = new List<string>();
        public IEnumerable<string> CommunicatePossibleValues { get { return communicatePossibleValues; } }

        public string LogSpeed { get; internal set; }
        private List<string> logSpeedPossibleValues = new List<string>();
        public IEnumerable<string> LogSpeedPossibleValues { get { return logSpeedPossibleValues; } }

        public short SamplesPerSecond { get; private set; }
        public DateTime LogStarted { get; private set; }
        internal CommunicationInfo()
        {
            Connect = string.Empty;
            Communicate = string.Empty;
            LogSpeed = string.Empty;
            SamplesPerSecond = 0;
            LogStarted = DateTime.MinValue;
        }

        internal bool Complete { get; private set; }
        internal void ReadLine(string line, bool fromLog = false)
        {
            if (fromLog)
            {
                string[] parts = line.Split(':');
                if (parts.Length >= 2)
                {
                    parts[0] = parts[0].Trim();
                    parts[1] = parts[1].Trim();
                    if (parts[0] == "Logging with")
                    {
                        try
                        {
                            SamplesPerSecond = short.Parse(parts[1].Substring(0, 2).Trim());
                        }
                        catch { }
                    }
                    else if (parts[0] == "Used speed is")
                    {
                        LogSpeed = parts[1];
                    }
                    else if (parts[0] == "Used mode is")
                    {
                        Communicate = parts[1];
                    }
                    else if (parts[0] == "Log started at")
                    {
                        DateTime started;
                        if (DateTime.TryParse(line.Replace("Log started at:", "").Trim(), out started))
                            LogStarted = started;
                        Complete = true;
                    }
                }
            }
            else
            {
                string[] parts = line.Split(';')[0].Split('=');
                if (parts.Length == 2)
                {
                    parts[0] = parts[0].Trim();
                    parts[1] = parts[1].Trim();

                    string[] possibleValues = new string[0];
                    string[] split = line.Split(';');
                    if (split.Length == 2)
                    {
                        split = split[1].Split(':');
                        if (split.Length == 2)
                        {
                            possibleValues = split[1].Trim().Split(new string[] { ", " }, StringSplitOptions.RemoveEmptyEntries);
                        }
                    }

                    if (parts[0] == "Connect")
                    {
                        Connect = parts[1];
                        connectPossibleValues = possibleValues.ToList();
                    }
                    else if (parts[0] == "Communicate")
                    {
                        Communicate = parts[1];
                        communicatePossibleValues = possibleValues.ToList();
                    }
                    else if (parts[0] == "LogSpeed")
                    {
                        LogSpeed = parts[1];
                        logSpeedPossibleValues = possibleValues.ToList();
                        this.Complete = true;
                    }

                    return;
                }
                throw new Exception("Invalid line for [Communication]");
            }
        }
    }
}
