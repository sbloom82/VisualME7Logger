using System.Collections.Generic;
using System.IO;
using System.Text;

namespace VisualME7Logger.Common
{
    static class TextFile
    {
        static readonly Encoding Utf8Strict = new UTF8Encoding(false, true);
        static readonly Encoding Utf8 = new UTF8Encoding(false, false);
        static readonly Encoding Latin1 = Encoding.Latin1;

        public static Encoding Utf8NoBom { get { return Utf8; } }

        public static string ReadAllText(string path)
        {
            return Decode(File.ReadAllBytes(path));
        }

        public static string[] ReadAllLines(string path)
        {
            var lines = new List<string>();
            using (var sr = new StringReader(ReadAllText(path)))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    lines.Add(line);
                }
            }
            return lines.ToArray();
        }

        public static StreamReader OpenRead(string path)
        {
            return OpenRead(new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read));
        }

        public static StreamReader OpenRead(FileStream fs)
        {
            return new StreamReader(fs, EncodingOf(fs));
        }

        static string Decode(byte[] b)
        {
            int i = BomLen(b);
            try { return Utf8Strict.GetString(b, i, b.Length - i); }
            catch (DecoderFallbackException) { return Latin1.GetString(b, i, b.Length - i); }
        }

        static Encoding EncodingOf(FileStream fs)
        {
            long pos = fs.Position;
            fs.Position = 0;
            byte[] b = new byte[fs.Length];
            int n = 0;
            while (n < b.Length)
            {
                int r = fs.Read(b, n, b.Length - n);
                if (r == 0) break;
                n += r;
            }
            fs.Position = pos;
            int i = BomLen(b);
            try
            {
                Utf8Strict.GetString(b, i, n - i);
                return Utf8;
            }
            catch (DecoderFallbackException)
            {
                return Latin1;
            }
        }

        static int BomLen(byte[] b)
        {
            return b.Length >= 3 && b[0] == 0xef && b[1] == 0xbb && b[2] == 0xbf ? 3 : 0;
        }
    }
}
