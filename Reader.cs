// SPDX-License-Identifier: GPL-3.0-or-later
// Derived from HEXMOD Oil Fix 0.12.4, source/A2l.cs.
// 2026-12-19: isolated lexer and block reader; changed namespace and class declaration.
using System;
using System.IO;
using System.Text;
using System.Linq;
using System.Collections.Generic;
using System.Globalization;

namespace HexmodA2l {
 // Deliberately bounded subset of ASAM MCD-2 MC. No includes or executable formulas.
 public static partial class A2l {
  class Token {public string Text;public bool Quoted;}
  class Node {
   public string Kind;public List<Token> T=new List<Token>();public List<Node> Children=new List<Node>();
   public string At(int i){if(i>=T.Count)throw new IOException("Niekompletny blok "+Kind);return T[i].Text;}
   public int Key(string key,int from=0){for(int i=from;i<T.Count;i++)if(!T[i].Quoted&&T[i].Text==key)return i;return -1;}
   public string Field(string key,string fallback,int from=0){int i=Key(key,from);return i<0?fallback:At(i+1);}
  }
  class Lexer {
   string s;int p;public Lexer(string text){s=text;}
   public Token Next(){
    while(p<s.Length){
     if(Char.IsWhiteSpace(s[p])||s[p]=='\uFEFF'){p++;continue;}
     if(p+1<s.Length&&s[p]=='/'&&s[p+1]=='*'){int e=s.IndexOf("*/",p+2,StringComparison.Ordinal);if(e<0)throw new IOException("Niezamknięty komentarz A2L.");p=e+2;continue;}
     if(p+1<s.Length&&s[p]=='/'&&s[p+1]=='/'){while(p<s.Length&&s[p]!='\n')p++;continue;}
     bool quoted=s[p]=='"';StringBuilder b=new StringBuilder();
     if(quoted){p++;bool closed=false;while(p<s.Length){char c=s[p++];if(c=='"'){closed=true;break;}if(c=='\\'&&p<s.Length&&(s[p]=='"'||s[p]=='\\'))c=s[p++];b.Append(c);if(b.Length>65536)throw new IOException("Za długi tekst A2L.");}if(!closed)throw new IOException("Niezamknięty tekst A2L.");}
     else {while(p<s.Length&&!Char.IsWhiteSpace(s[p])){if(p+1<s.Length&&s[p]=='/'&&(s[p+1]=='*'||s[p+1]=='/'))break;b.Append(s[p++]);if(b.Length>65536)throw new IOException("Za długi token A2L.");}}
     string value=b.ToString();if(!quoted&&value=="/include")throw new IOException("Zewnętrzne /include A2L nie są obsługiwane. Użyj samodzielnego pliku A2L.");return new Token{Text=value,Quoted=quoted};
    }return null;
   }
  }
  static Token Need(Lexer l){Token t=l.Next();if(t==null)throw new IOException("Nieoczekiwany koniec A2L.");return t;}
  static Node Block(Lexer l,string kind,int depth,bool keep){
   if(depth>64)throw new IOException("Za duże zagnieżdżenie A2L.");Node n=new Node{Kind=kind};
   while(true){Token t=Need(l);if(!t.Quoted&&t.Text=="/end"){if(Need(l).Text!=kind)throw new IOException("Niezgodne zamknięcie bloku A2L.");return n;}
    if(!t.Quoted&&t.Text=="/begin"){Node child=Block(l,Need(l).Text,depth+1,keep);if(keep)n.Children.Add(child);}
    else if(keep){n.T.Add(t);if(n.T.Count>65536)throw new IOException("Za duży blok A2L.");}
   }
  }
 }
}
