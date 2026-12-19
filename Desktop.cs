#if DESKTOP
// SPDX-License-Identifier: GPL-3.0-or-later
using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HexmodA2l {
 sealed class Desktop : Form {
  readonly Color ink=Color.FromArgb(15,23,37), panel=Color.FromArgb(29,43,64), mint=Color.FromArgb(94,235,203);
  readonly DataGridView table=new DataGridView();
  readonly Label status=new Label();
  readonly FlowLayoutPanel bar=new FlowLayoutPanel();
  readonly Button export=new Button();
  readonly string[] paths=new string[2];
  List<string[]> rows, allRows;
  readonly TextBox query=new TextBox();
  readonly ComboBox kind=new ComboBox();
  readonly FlowLayoutPanel filters=new FlowLayoutPanel();
  static readonly string[] states={"","ADDED","REMOVED","CHANGED"};

  bool pl=System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName=="pl";
  string T(string en,string pol){return pl?pol:en;}

  [STAThread] static void Main(string[] args){
   Application.EnableVisualStyles();
   using(var window=new Desktop()){
    if(args.Length==1 && (args[0]=="--preview" || args[0]=="--self-test")){
     if(args[0]=="--preview")window.Show();
     window.paths[0]="demo-v1.a2l";window.paths[1]="demo-v2.a2l";
     window.Display(A2l.Inspect(window.paths));
     window.query.Text="ecu";
     if(window.rows.Count!=8)throw new Exception("Module mismatch");
     window.kind.SelectedIndex=1;
     if(window.rows.Count!=2)throw new Exception("Added mismatch");
     window.kind.SelectedIndex=2;
     if(window.rows.Count!=2)throw new Exception("Removed mismatch");
     window.kind.SelectedIndex=3;
     window.query.Text="vehicle";
     if(window.rows.Count!=1 || window.rows[0][2]!="VehicleSpeed")throw new Exception("Filter mismatch");
     using(var writer=new StringWriter()){
      A2l.Write(writer,window.rows,"csv");
      if(writer.ToString().Contains("AirMass") || !writer.ToString().Contains("VehicleSpeed"))throw new Exception("Export mismatch");
     }
     window.query.Text="no-match";if(window.export.Enabled)throw new Exception("Empty export");
     window.query.Clear();window.kind.SelectedIndex=0;
     if(window.rows.Count!=8)throw new Exception("Reset mismatch");
     if(args[0]=="--self-test")return;
     Application.DoEvents();
     using(var bmp=new Bitmap(window.Width,window.Height)){
      window.DrawToBitmap(bmp,new Rectangle(Point.Empty,window.Size));
      bmp.Save("preview.png",System.Drawing.Imaging.ImageFormat.Png);
     }
     return;
    }
    Application.Run(window);
   }
  }

  Desktop(){
   Text="HEXMOD  /  A2L Compare  1.0.0 beta 2";
   Font=new Font("Segoe UI",10); BackColor=ink; ForeColor=Color.White;
   ClientSize=new Size(930,555); MinimumSize=new Size(820,390);
   StartPosition=FormStartPosition.CenterScreen;
   var head=new Label{Text="  HEXMOD    /    A2L Compare",ForeColor=mint,Font=new Font(Font.FontFamily,18,FontStyle.Bold),Dock=DockStyle.Top,Height=68,TextAlign=ContentAlignment.MiddleLeft};
   bar.Dock=DockStyle.Top;bar.Height=60;bar.Padding=new Padding(10,4,0,0);
   Add(new Button(),T("1   Base file","1   Plik bazowy"),delegate{Pick(0);});
   Add(new Button(),T("2   Compare with","2   Porównaj z"),delegate{Pick(1);});
   Add(new Button(),T("Clear","Wyczyść"),delegate{paths[0]=paths[1]=null;ResetView();});
   Add(export,T("Export report","Zapisz raport"),Save);
   export.BackColor=mint;export.ForeColor=ink;
   table.Dock=DockStyle.Fill;table.ReadOnly=true;table.AllowUserToAddRows=false;
   table.AllowUserToDeleteRows=false;table.RowHeadersVisible=false;table.VirtualMode=true;
   table.BackgroundColor=ink;table.BorderStyle=BorderStyle.None;table.GridColor=panel;
   table.EnableHeadersVisualStyles=false;table.ColumnHeadersHeight=40;table.RowTemplate.Height=35;
   table.ColumnHeadersDefaultCellStyle.BackColor=panel;table.ColumnHeadersDefaultCellStyle.ForeColor=Color.White;
   table.DefaultCellStyle.BackColor=ink;table.DefaultCellStyle.ForeColor=Color.White;
   table.DefaultCellStyle.SelectionBackColor=Color.FromArgb(31,83,106);
   table.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;
   foreach(string title in new[]{"Status",T("Module","Moduł"),T("Characteristic","Nazwa mapy"),T("Before","Przed"),T("After","Po")}){
    int i=table.Columns.Add(title,title);
    table.Columns[i].SortMode=DataGridViewColumnSortMode.NotSortable;
    table.Columns[i].FillWeight=i==2?140:i==1?70:110;
   }
   table.CellValueNeeded+=(s,e)=>{if(rows!=null && e.RowIndex>=0 && e.RowIndex<rows.Count)e.Value=rows[e.RowIndex][e.ColumnIndex];};
   table.CellFormatting+=(s,e)=>{
    if(e.ColumnIndex!=0 || e.Value==null)return;
    string code=e.Value.ToString();
    e.CellStyle.ForeColor=code=="ADDED"?mint:code=="REMOVED"?Color.LightSalmon:Color.LightSkyBlue;
    if(pl)e.Value=code=="ADDED"?"Dodano":code=="REMOVED"?"Usunięto":code=="CHANGED"?"Zmiana":"Pozycja";
   };
   status.Dock=DockStyle.Bottom;status.Height=48;status.TextAlign=ContentAlignment.MiddleLeft;
   status.AutoEllipsis=true;status.ForeColor=mint;
   filters.Dock=DockStyle.Top;filters.Height=44;filters.Padding=new Padding(10,0,0,0);
   var label=new Label{Text=T("Module or map","Moduł lub mapa"),AutoSize=true,Margin=new Padding(3,6,6,0)};
   query.AccessibleName=label.Text;query.Width=280;query.BackColor=panel;query.ForeColor=Color.White;
   kind.ForeColor=Color.Black;kind.BackColor=Color.White;kind.AccessibleName="Status";kind.Width=160;kind.DropDownStyle=ComboBoxStyle.DropDownList;
   kind.Items.AddRange(pl?new[]{"Wszystkie","Dodano","Usunięto","Zmiana"}:new[]{"All","Added","Removed","Changed"});
   kind.SelectedIndex=0;
   query.TextChanged+=delegate{ApplyFilters();};
   kind.SelectedIndexChanged+=delegate{ApplyFilters();};
   filters.Controls.Add(label);filters.Controls.Add(query);filters.Controls.Add(kind);
   Controls.Add(table);Controls.Add(status);Controls.Add(filters);Controls.Add(bar);Controls.Add(head);
   ResetView();
  }
  void Add(Button b,string title,EventHandler click){
   b.Text=title;b.FlatStyle=FlatStyle.Flat;b.FlatAppearance.BorderSize=0;
   b.BackColor=panel;b.Size=new Size(165,38);b.Click+=click;bar.Controls.Add(b);
  }
  void ResetView(){
   allRows=null;filters.Enabled=false;query.Clear();kind.SelectedIndex=0;
   table.RowCount=0;rows=null;export.Enabled=false;bar.Controls[1].Enabled=false;
   status.Text=T("   Select a base A2L to list its characteristics.","   Wybierz bazowy A2L, aby wyświetlić mapy.");
  }
  async void Pick(int index){
   using(var dialog=new OpenFileDialog{Filter="A2L (*.a2l)|*.a2l"}){
    if(dialog.ShowDialog(this)!=DialogResult.OK)return;
    paths[index]=dialog.FileName;if(index==0)paths[1]=null;
   }
   ResetView();bar.Enabled=false;status.Text=T("   Reading…","   Odczyt…");
   try{
    var files=index==0?new[]{paths[0]}:(string[])paths.Clone();
    var data=await Task.Run(()=>A2l.Inspect(files));
    if(!IsDisposed)Display(data);
   }catch(Exception e){if(!IsDisposed){ResetView();MessageBox.Show(this,e.Message,Text);}}
   finally{if(!IsDisposed)bar.Enabled=true;}
  }
  void Display(List<string[]> data){
   allRows=data;filters.Enabled=true;kind.Enabled=paths[1]!=null;
   ApplyFilters();
  }
  void ApplyFilters(){
   if(allRows==null)return;
   string term=query.Text.Trim();
   string code=states[kind.SelectedIndex];
   rows=allRows.FindAll(r=>(code=="" || r[0]==code) &&
      (r[1].IndexOf(term,StringComparison.OrdinalIgnoreCase)>=0 ||
       r[2].IndexOf(term,StringComparison.OrdinalIgnoreCase)>=0));
   table.RowCount=rows.Count;table.ClearSelection();table.Invalidate();
   bar.Controls[1].Enabled=true;export.Enabled=rows.Count>0;
   status.Text="   "+Path.GetFileName(paths[0])+(paths[1]==null?"": "   →   "+Path.GetFileName(paths[1]))+"     •     "+(paths[1]==null?T("Entries","Pozycje"):T("Differences","Różnice"))+"  "+rows.Count+" / "+allRows.Count;
  }
  void Save(object sender,EventArgs args){
   using(var dialog=new SaveFileDialog{Filter="HTML|*.html|CSV|*.csv|JSON|*.json|TSV|*.tsv",OverwritePrompt=false}){
    if(dialog.ShowDialog(this)!=DialogResult.OK)return;
    try{
     using(var file=new FileStream(dialog.FileName,FileMode.CreateNew,FileAccess.Write))
     using(var output=new StreamWriter(file))A2l.Write(output,rows,new[]{"html","csv","json","tsv"}[dialog.FilterIndex-1]);
    }catch(Exception e){MessageBox.Show(this,e.Message,Text);}
   }
  }
 }
}
#endif

