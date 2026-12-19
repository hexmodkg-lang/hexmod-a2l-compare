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
   if (new FileInfo(path).Length > 64 * 1024 * 1024)
    throw new IOException("Input exceeds 64 MiB.");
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

  public static List<string[]> Inspect(string[] args) {
    var rows = new List<string[]>();
    var a = Read(args[0]);
    var b = args.Length == 2 ? Read(args[1]) : a;
    var keys = new SortedSet<string>(a.Keys, StringComparer.Ordinal);
    keys.UnionWith(b.Keys);
    foreach (string key in keys) {
     string left, right;
     a.TryGetValue(key, out left);
     b.TryGetValue(key, out right);
     if (args.Length == 2 && left == right) continue;
     string status = args.Length == 1 ? "LIST" : left == null ? "ADDED" :
       right == null ? "REMOVED" : "CHANGED";
      rows.Add(new [] {status, key.Split('\t')[0], key.Split('\t')[1],
                      left ?? "", args.Length == 1 ? "" : right ?? ""});
    }
    return rows;
  }

  static readonly string[] Fields = {"status","module","characteristic","before","after"};
  public static void Write(TextWriter output, List<string[]> rows, string format) {
    if (format == "json") output.WriteLine("[");
    else if (format == "html")
     output.WriteLine("<!doctype html><meta charset=utf-8><title>HEXMOD A2L Compare</title><style>body{background:#101927;color:#edf5ff;font:16px sans-serif;margin:4%}table{border-collapse:collapse;width:100%}td,th{text-align:left;padding:10px;border-bottom:1px solid #456}th{color:#59e6cf}</style><h1>HEXMOD A2L Compare</h1><table><tr><th>"+string.Join("</th><th>",Fields)+"</th></tr>");
    else if (format=="csv" || format=="tsv")
     output.WriteLine(string.Join(format=="csv"?",":"\t",Fields));
    else throw new ArgumentException("Expected tsv, json, csv or html");
    // All values are restricted identifiers, fixed statuses or formatted addresses.
    for (int i=0;i<rows.Count;i++) {
     var row=rows[i];
     if (format=="html") output.WriteLine("<tr><td>"+string.Join("</td><td>",Array.ConvertAll(row,System.Net.WebUtility.HtmlEncode))+"</td></tr>");
     else if (format=="json") {
      var parts=new string[Fields.Length];
      for(int j=0;j<parts.Length;j++) parts[j]="\""+Fields[j]+"\":\""+row[j]+"\"";
      output.WriteLine("{"+string.Join(",",parts)+"}"+(i+1<rows.Count?",":""));
     } else output.WriteLine(string.Join(format=="csv"?",":"\t",row));
    }
    if (format=="html") output.WriteLine("</table>");
    if (format=="json") output.WriteLine("]");
  }

  public static int Main(string[] args) {
    string format="tsv";
    if(args.Length>=2 && args[0]=="--format"){
     format=args[1];
     var files=new string[args.Length-2]; Array.Copy(args,2,files,0,files.Length); args=files;
    }
    if(args.Length<1 || args.Length>2){
     Console.Error.WriteLine("Usage: A2lCompare [--format tsv|csv|json|html] before.a2l [after.a2l]");
     return 2;
    }
    try {
     Write(Console.Out,Inspect(args),format);
    return 0;
   } catch (Exception e) {
    Console.Error.WriteLine(e.Message);
    return 2;
   }
  }
 }
}
