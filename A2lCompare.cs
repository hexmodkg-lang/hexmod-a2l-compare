// SPDX-License-Identifier: GPL-3.0-or-later
using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;

namespace HexmodA2l {
 public static partial class A2l {
  static string Name(Node n, int index) {
   string value = n.At(index);
   if (n.T[index].Quoted || !Regex.IsMatch(value, @"\A[A-Za-z_][A-Za-z0-9_.\[\]-]*\z"))
    throw new IOException("Unsupported identifier in " + n.Kind);
   return value;
  }

  static SortedDictionary<string,string> Read(string path) {
   if (new FileInfo(path).Length > 16 * 1024 * 1024)
    throw new IOException("Input exceeds 16 MiB.");
   var lexer = new Lexer(File.ReadAllText(path, new UTF8Encoding(false, true)));
   var rows = new SortedDictionary<string,string>(StringComparer.Ordinal);
   var modules = new HashSet<string>();
   bool project = false;
   Token t;
   while ((t = lexer.Next()) != null) {
    if (!t.Quoted && (t.Text == "ASAP2_VERSION" || t.Text == "A2ML_VERSION")) {
     Need(lexer); Need(lexer); continue;
    }
    if (project || t.Quoted || t.Text != "/begin" || Need(lexer).Text != "PROJECT")
     throw new IOException("Expected one PROJECT.");
    project = true;
    foreach (Node module in Block(lexer, "PROJECT", 1, true).Children) {
     if (module.Kind != "MODULE") continue;
     string id = Name(module, 0);
     if (!modules.Add(id)) throw new IOException("Duplicate MODULE: " + id);
     foreach (Node n in module.Children) {
      if (n.Kind != "CHARACTERISTIC") continue;
      string key = id + "\t" + Name(n, 0);
      string kind = Name(n, 2);
      string raw = n.At(3);
      bool hex = raw.StartsWith("0x", StringComparison.OrdinalIgnoreCase);
      uint address;
      if (n.T[3].Quoted || !uint.TryParse(hex ? raw.Substring(2) : raw,
          hex ? NumberStyles.AllowHexSpecifier : NumberStyles.None,
          CultureInfo.InvariantCulture, out address))
       throw new IOException("Invalid address: " + key);
      if (n.Field("ECU_ADDRESS_EXTENSION","0",9) != "0")
       throw new IOException("Extended address: " + key);
      if (rows.ContainsKey(key)) throw new IOException("Duplicate CHARACTERISTIC: " + key);
      rows.Add(key, kind + "@0x" + address.ToString("X8"));
     }
    }
   }
   if (modules.Count == 0) throw new IOException("Missing MODULE.");
   return rows;
  }

  public static int Main(string[] args) {
   if (args.Length < 1 || args.Length > 2) {
    Console.Error.WriteLine("Usage: A2lCompare before.a2l [after.a2l]");
    return 2;
   }
   try {
    var a = Read(args[0]);
    var b = args.Length == 2 ? Read(args[1]) : a;
    var keys = new SortedSet<string>(a.Keys, StringComparer.Ordinal);
    keys.UnionWith(b.Keys);
    Console.WriteLine("status\tmodule\tcharacteristic\tbefore\tafter");
    foreach (string key in keys) {
     string left, right;
     a.TryGetValue(key, out left);
     b.TryGetValue(key, out right);
     if (args.Length == 2 && left == right) continue;
     string status = args.Length == 1 ? "LIST" : left == null ? "ADDED" :
       right == null ? "REMOVED" : "CHANGED";
     Console.WriteLine(status + "\t" + key + "\t" + left + "\t" +
         (args.Length == 1 ? "" : right));
    }
    return 0;
   } catch (Exception e) {
    Console.Error.WriteLine(e.Message);
    return 2;
   }
  }
 }
}
