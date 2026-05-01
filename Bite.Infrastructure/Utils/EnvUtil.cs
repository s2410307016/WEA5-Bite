using System;
using System.Collections.Generic;
using System.Text;

namespace BITE.Infrastructure.Utils;

public static class EnvUtil
{
    public static string Get(string key, string path)
    {
        var lines = File.ReadAllLines(path);

        foreach (var line in lines)
        {
            if (line.StartsWith($"{key}="))
            {
                return line.Substring(key.Length + 1).Trim();
            }
        }

        throw new Exception($"Key '{key}' not found in {path}");
    }
}