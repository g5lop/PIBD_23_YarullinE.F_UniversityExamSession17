using System;
using System.Collections.Generic;
using System.IO;
using PdfSharp.Fonts;

namespace WinFormsApp1.Builders
{
    public class WindowsFontResolver : IFontResolver
    {
        private static readonly string FontsDir =
            Environment.GetFolderPath(Environment.SpecialFolder.Fonts);

        private static readonly Dictionary<string, string[]> Map = new(StringComparer.OrdinalIgnoreCase)
        {
            ["arial"] = new[] { "arial.ttf", "arialbd.ttf", "ariali.ttf", "arialbi.ttf" },
            ["times new roman"] = new[] { "times.ttf", "timesbd.ttf", "timesi.ttf", "timesbi.ttf" },
            ["courier new"] = new[] { "cour.ttf", "courbd.ttf", "couri.ttf", "courbi.ttf" },
            ["verdana"] = new[] { "verdana.ttf", "verdanab.ttf", "verdanai.ttf", "verdanaz.ttf" },
            ["symbol"] = new[] { "symbol.ttf", "symbol.ttf", "symbol.ttf", "symbol.ttf" },
            ["lucida console"] = new[] { "lucon.ttf", "lucon.ttf", "lucon.ttf", "lucon.ttf" },
        };

        public FontResolverInfo? ResolveTypeface(string familyName, bool isBold, bool isItalic)
        {
            if (!Map.TryGetValue(familyName, out var files))
                files = Map["arial"]; 

            var fileName = isBold && isItalic ? files[3]
                         : isBold ? files[1]
                         : isItalic ? files[2]
                         : files[0];

            if (!File.Exists(Path.Combine(FontsDir, fileName)))
                fileName = "arial.ttf";

            return new FontResolverInfo(fileName);
        }

        public byte[]? GetFont(string faceName)
        {
            var path = Path.Combine(FontsDir, faceName);
            return File.Exists(path) ? File.ReadAllBytes(path) : null;
        }
    }
}