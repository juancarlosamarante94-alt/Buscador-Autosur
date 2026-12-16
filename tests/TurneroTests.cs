using System;using System.Collections.Generic;using System.Drawing;using System.Drawing.Printing;using System.Linq;using System.Reflection;using System.Windows.Forms;using AutosurBuscador;
class TurneroTests {
 static IEnumerable<Control> Walk(Control c){foreach(Control child in c.Controls){yield return child;foreach(var nested in Walk(child))yield return nested;}}
 static object Get(object o,string n){return o.GetType().GetField(n,BindingFlags.Instance|BindingFlags.NonPublic).GetValue(o);}
 static void Set(object o,string n,object v){o.GetType().GetField(n,BindingFlags.Instance|BindingFlags.NonPublic).SetValue(o,v);}
 static void Rows(TurneroPage page,List<Appointment> rows){Set(page,"turns",rows);page.GetType().GetMethod("ShowRows",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(page,null);Application.DoEvents();}
 static List<Appointment> Sample(int count){var rows=new List<Appointment>();for(int i=0;i<count;i++)rows.Add(new Appointment{Fecha="15/10/26",Hora=(8+i/6).ToString("00")+":"+(i%6*10).ToString("00"),Cliente="CLIENTE DE EJEMPLO "+(i+1).ToString("00"),Telefono="Teléfono de ejemplo",Modelo="Renault Kangoo",Patente="DEMO"+i.ToString("00"),Chasis="VIN DE EJEMPLO",Motor="K4M",Servicio="Service de 20.000 km y control general."});return rows;}
 static void Capture(Form form,string file){using(var bmp=new Bitmap(form.Width,form.Height)){form.DrawToBitmap(bmp,new Rectangle(0,0,bmp.Width,bmp.Height));bmp.Save(file);}}
 static bool PrintPage(TurneroPage page,string save,float dpi=100,int printableHeight=1109){using(var bmp=new Bitmap(827,1169)){bmp.SetResolution(dpi,dpi);using(var graphics=Graphics.FromImage(bmp)){graphics.Clear(Color.White);graphics.PageUnit=GraphicsUnit.Pixel;var settings=new PageSettings{PaperSize=new PaperSize("A4",827,1169),Margins=new Margins(30,30,30,30),Landscape=false};var args=new PrintPageEventArgs(graphics,new Rectangle(30,30,767,printableHeight),new Rectangle(0,0,827,1169),settings);page.GetType().GetMethod("PrintPage",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(page,new object[]{null,args});if(save!=null)bmp.Save(save);return args.HasMorePages;}}}
 [STAThread]static void Main(){Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
 using(var main=new MainForm()){var all=Walk(main).ToArray();var page=all.OfType<TurneroPage>().Single();var tabs=all.OfType<TabControl>().First();if(tabs.TabPages.Count!=4||tabs.TabPages[0].Text!="Vehiculos"||tabs.TabPages[1].Text!="Clientes"||tabs.TabPages[2].Text!="Turnero"||tabs.TabPages[3].Text!="Agenda"||all.OfType<AgendaPage>().Count()!=1)throw new Exception("Cambió la estructura de App taller");if((string)typeof(UpdateManager).GetField("ApiUrl",BindingFlags.NonPublic|BindingFlags.Static).GetRawConstantValue()!="https://api.github.com/repos/juancarlosamarante94-alt/Buscador-Autosur/releases/latest")throw new Exception("Actualizador apunta a otra app");Console.WriteLine("OK App taller conserva sus tres pestañas, agrega Agenda y mantiene su repositorio de actualización");tabs.SelectedTab=all.OfType<TabPage>().Single(x=>x.Text=="Turnero");main.Size=new Size(1100,760);main.Show();Application.DoEvents();Rows(page,Sample(60));
 var grid=(DataGridView)Get(page,"grid");var status=(Label)Get(page,"status");status.Text="60 turnos de demostración. Desplazamiento nativo con barras y teclado.\nFecha y hora fijas. Alto de cada turno impreso: 32 mm.";if(grid.ScrollBars!=ScrollBars.Both)throw new Exception("Faltan barras nativas");
 if(!grid.Controls.OfType<HScrollBar>().Any(x=>x.Visible)||!grid.Controls.OfType<VScrollBar>().Any(x=>x.Visible))throw new Exception("Las barras no son visibles con muchas filas y columnas");
 if(grid.RectangleToScreen(grid.ClientRectangle).Top<status.RectangleToScreen(status.ClientRectangle).Bottom)throw new Exception("La grilla queda debajo de los controles");
 grid.CurrentCell=grid.Rows[59].Cells[8];grid.Focus();Application.DoEvents();if(grid.FirstDisplayedScrollingRowIndex<=0||grid.HorizontalScrollingOffset<=0||!grid.Rows[59].Displayed)throw new Exception("No se puede navegar hasta el último turno y Servicio");
 if(!grid.Columns[0].Frozen||!grid.Columns[1].Frozen)throw new Exception("Fecha y hora no permanecen visibles");Console.WriteLine("OK navegación hasta último turno y última columna; barras visibles sin superposición");
 Capture(main,"turnero-pantalla.png");grid.CurrentCell=grid.Rows[0].Cells[0];
 Rows(page,Sample(23));var height=(NumericUpDown)Get(page,"rowHeight");if(height.Value!=32)throw new Exception("La altura inicial no es 32 mm");
 Set(page,"printIndex",0);bool more=PrintPage(page,"turnero-impresion.png");int first=(int)Get(page,"printIndex");if(!more||first<6||first>8)throw new Exception("Las filas no tienen la altura esperada: "+first+" en A4");Console.WriteLine("OK filas altas de 32 mm, "+first+" turnos por primera página A4 vertical");
 int pages=1,count=first;while(more){int before=(int)Get(page,"printIndex");more=PrintPage(page,null);count+=more?(int)Get(page,"printIndex")-before:23-before;if(++pages>10)throw new Exception("Paginación sin avance");}if(count!=23||(int)Get(page,"printIndex")!=0)throw new Exception("Se omitieron turnos o no se reinició la impresión");Console.WriteLine("OK 23 turnos impresos una vez en "+pages+" páginas");
 page.GetType().GetMethod("ShowPreview",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(page,null);Application.DoEvents();
 var preview=(TurneroPreviewWindow)Get(page,"previewWindow");if(preview==null||!preview.Visible||!main.Enabled)throw new Exception("La vista previa bloquea la aplicación");
 var previewControls=Walk(preview).ToArray();var pageLabel=previewControls.OfType<Label>().Single(x=>x.Text.StartsWith("Página "));if(pageLabel.Text!="Página 1 / 3")throw new Exception("Páginas de vista previa incorrectas: "+pageLabel.Text);
 previewControls.OfType<Button>().Single(x=>x.Text=="Siguiente").PerformClick();Application.DoEvents();if(pageLabel.Text!="Página 2 / 3")throw new Exception("No navega en la vista previa");
 Capture(preview,"turnero-vista-previa.png");previewControls.OfType<Button>().Single(x=>x.Text=="Cerrar vista previa").PerformClick();Application.DoEvents();if(!preview.IsDisposed||!main.Enabled||main.IsDisposed||Get(page,"previewWindow")!=null)throw new Exception("Cerrar vista previa no devuelve la aplicación");Console.WriteLine("OK vista previa independiente; navegar y cerrar sin bloquear la app");
 page.GetType().GetMethod("ShowPreview",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(page,null);Application.DoEvents();preview=(TurneroPreviewWindow)Get(page,"previewWindow");Message message=Message.Create(IntPtr.Zero,0,IntPtr.Zero,IntPtr.Zero);var keyArgs=new object[]{message,Keys.Escape};var handled=typeof(TurneroPreviewWindow).GetMethod("ProcessCmdKey",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(preview,keyArgs);Application.DoEvents();if(!(bool)handled||!preview.IsDisposed||!main.Enabled)throw new Exception("Esc no cierra la vista previa");Console.WriteLine("OK reabrir y cerrar con Esc sin salir de la aplicación");
 Rows(page,Sample(2));Set(page,"printIndex",0);bool overflow=PrintPage(page,null,600,180);if(!overflow||(int)Get(page,"printIndex")!=1)throw new Exception("La paginación no avanza en una página pequeña a 600 DPI");Console.WriteLine("OK avance garantizado por página; evita vista previa infinita");Rows(page,Sample(23));Set(page,"printIndex",0);

 height.Value=45;Set(page,"printIndex",0);PrintPage(page,null);int taller=(int)Get(page,"printIndex");if(taller<=0||taller>=first)throw new Exception("Cambiar la altura no aumenta las filas");Console.WriteLine("OK altura ajustable de 45 mm: "+taller+" turnos por página");
 height.Value=32;var longRows=Sample(4);longRows[0].Modelo="MODELO DEMO CON DESCRIPCION EXTENSA 1.6 MT 2026 Y DETALLE DE VERSION EN VARIAS LINEAS PARA VERIFICAR IMPRESION COMPLETA";longRows[0].Cliente="CLIENTE FICTICIO CON NOMBRE EXTENSO PARA VERIFICAR TODAS LAS LINEAS DE LA CABECERA";Rows(page,longRows);Set(page,"printIndex",0);PrintPage(page,"turnero-cabeceras-largas.png");Set(page,"printIndex",0);var longPreview=(List<Bitmap>)page.GetType().GetMethod("PreviewPages",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(page,null);if(longPreview.Count==0)throw new Exception("No genera vista previa de cabeceras largas");foreach(var image in longPreview)image.Dispose();Console.WriteLine("OK Turnero: vista previa e impresion con cabeceras largas y geometria compartida con Agenda");TurneroPdfFixture.Verify(page);Rows(page,new List<Appointment>());if(Walk(page).OfType<Button>().Where(x=>x.Text=="Vista previa"||x.Text=="Imprimir turnero"||x.Text=="Exportar PDF").Any(x=>x.Enabled))throw new Exception("Permite imprimir sin turnos");Console.WriteLine("OK no imprime una agenda vacía");main.Close();}
 Console.WriteLine("Pruebas del turnero aprobadas.");}
}


static class TurneroPdfFixture {
 static string Esc(string text){return text.Replace("\\","\\\\").Replace("(","\\(").Replace(")","\\)");}
 static void Text(System.Text.StringBuilder page,double scale,double x,double y,string value){page.AppendFormat(System.Globalization.CultureInfo.InvariantCulture,"BT /F1 {0:0.###} Tf 1 0 0 1 {1:0.###} {2:0.###} Tm ({3}) Tj ET\n",7*scale,x*scale,(842-y)*scale,Esc(value));}
 static void Header(System.Text.StringBuilder page,double scale,bool date){if(date)Text(page,scale,20,30,"Viernes, 16 de octubre de 2026");string[] headings={"Turno","Asesor","Cliente","Vehiculo","Servicios","Accion"};double[] x={20,68,172,318,400,520};for(int i=0;i<x.Length;i++)Text(page,scale,x[i],80,headings[i]);}
 static void Row(System.Text.StringBuilder page,double scale,double y,string time,string name,int id,bool nissan){Text(page,scale,20,y,time);Text(page,scale,68,y,"ASESOR");string[] names=name.Split('|');for(int i=0;i<names.Length;i++)Text(page,scale,172,y+i*10,names[i]);double clientEnd=y+names.Length*10;Text(page,scale,172,clientEnd+3,"correo@ejemplo.invalid");Text(page,scale,172,clientEnd+15,"11111111"+id.ToString("00"));Text(page,scale,172,clientEnd+27,"RECORDAR");Text(page,scale,172,clientEnd+37,"TURNO HECHO");
 Text(page,scale,318,y,nissan?"NISSAN FRONTIER":"RENAULT KANGOO");Text(page,scale,318,y+10,"EXPRESS 1.6 2025");Text(page,scale,318,y+22,"AA"+id.ToString("000")+"AA");Text(page,scale,318,y+34,"Numero de chasis");Text(page,scale,318,y+44,"del vehiculo");Text(page,scale,318,y+54,new String('A',15)+id.ToString("00"));Text(page,scale,318,y+66,"30000 km/ml.");
 Text(page,scale,400,y,"SERVICIO DE 30.000 KM");Text(page,scale,400,y+12,"$406.710 + FILTRO DE");Text(page,scale,400,y+24,"COMBUSTIBLE");Text(page,scale,476,y+24,"$35.000 +");Text(page,scale,400,y+36,"INFORME DE CALCULADORES.");
 Text(page,scale,520,y,"Avisar Auto Listo");Text(page,scale,520,y+12,"Cancelar turno");}
 static string Document(string[] streams,double[] scales){var objects=new List<string>{"<< /Type /Catalog /Pages 2 0 R >>","<< /Type /Pages /Kids [4 0 R 6 0 R] /Count 2 >>","<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica /Encoding /WinAnsiEncoding >>"};for(int i=0;i<streams.Length;i++){objects.Add(String.Format(System.Globalization.CultureInfo.InvariantCulture,"<< /Type /Page /Parent 2 0 R /MediaBox [0 0 {0:0.###} {1:0.###}] /Resources << /Font << /F1 3 0 R >> >> /Contents {2} 0 R >>",595*scales[i],842*scales[i],5+i*2));objects.Add("<< /Length "+System.Text.Encoding.ASCII.GetByteCount(streams[i])+" >>\nstream\n"+streams[i]+"endstream");}var pdf=new System.Text.StringBuilder("%PDF-1.4\n");var offsets=new List<int>();for(int i=0;i<objects.Count;i++){offsets.Add(pdf.Length);pdf.Append(i+1).Append(" 0 obj\n").Append(objects[i]).Append("\nendobj\n");}int xref=pdf.Length;pdf.Append("xref\n0 ").Append(objects.Count+1).Append("\n0000000000 65535 f \n");foreach(int offset in offsets)pdf.Append(offset.ToString("0000000000")).Append(" 00000 n \n");pdf.Append("trailer\n<< /Size ").Append(objects.Count+1).Append(" /Root 1 0 R >>\nstartxref\n").Append(xref).Append("\n%%EOF\n");return pdf.ToString();}
 static void VerifyActionExclusion(TurneroPage page){
  // Heading is centered to the right of its controls. Unknown action contents
  // deliberately use service-like words, so keyword stripping cannot pass.
  foreach(bool compatible in new[]{false,true}){
   var first=new System.Text.StringBuilder();var second=new System.Text.StringBuilder();Header(first,1,true);Header(second,1.2,false);
   Row(first,1,100,"08:15","CLIENTE ALFA",1,false);Row(second,1.2,140,"09:00","CLIENTE BETA",2,false);
   Text(first,1,520,148,"TEXTO AJENO AL SERVICIO");Text(second,1.2,520,190,"OTRO TEXTO DE ACCION");
   string p1=first.ToString().Replace("1 0 0 1 520 762 Tm (Accion)","1 0 0 1 560 762 Tm (Accion)");
   string p2=second.ToString().Replace("1 0 0 1 624 914.4 Tm (Accion)","1 0 0 1 672 914.4 Tm (Accion)");
   if(compatible){p1=p1.Replace("1 0 0 1 20 742 Tm (08:15)","1 0 0 1 5 742 Tm (08:15)");p2=p2.Replace("1 0 0 1 24 842.4 Tm (09:00)","1 0 0 1 6 842.4 Tm (09:00)");}
   string path=System.IO.Path.Combine(System.IO.Path.GetTempPath(),"TurneroActions_"+Guid.NewGuid().ToString("N")+".pdf");
   try{System.IO.File.WriteAllText(path,Document(new[]{p1,p2},new[]{1d,1.2d}),System.Text.Encoding.ASCII);
    string method=compatible?"ExtractByVehicle":"ExtractAdaptive";
    var rows=(List<Appointment>)page.GetType().GetMethod(method,BindingFlags.NonPublic|BindingFlags.Instance).Invoke(page,new object[]{path});
    if(rows.Count!=2)throw new Exception("Exclusión Acción omitió turnos en "+method);
    foreach(var row in rows){
     if(row.Servicio.Contains("Avisar")||row.Servicio.Contains("Cancelar")||row.Servicio.Contains("AJENO")||row.Servicio.Contains("ACCION"))throw new Exception("Columna Acción incluida como servicio en "+method+": "+row.Servicio);
     if(!row.Servicio.Contains("$35.000")||!row.Servicio.Contains("INFORME DE CALCULADORES."))throw new Exception("La exclusión recortó el servicio real en "+method);
    }
   }finally{System.IO.File.Delete(path);}
  }
  Console.WriteLine("OK columna Acción completa excluida con encabezado centrado: ambos lectores, dos escalas y texto arbitrario; conserva servicio e importes");
 }
 static void VerifyMissingHeaders(TurneroPage page){
  var first=new System.Text.StringBuilder();var second=new System.Text.StringBuilder();
  Text(first,1,20,30,"Viernes, 16 de octubre de 2026");
  Row(first,1,100,"08:15","ALFA APELLIDO",1,false);
  Row(second,1.2,140,"09:00","BETA APELLIDO",2,false);
  Row(second,1.2,330,"10:00","OTRO CLIENTE",90,true);
  // A wide page with unchanged content coordinates reproduces the failed
  // assumption that column scale equals page width divided by 595.
  string pdf=Document(new[]{first.ToString(),second.ToString()},new[]{1d,1.2d})
   .Replace("/MediaBox [0 0 595 842]","/MediaBox [0 0 842 842]")
   .Replace("/MediaBox [0 0 714 1010.4]","/MediaBox [0 0 1010.4 1010.4]");
  string path=System.IO.Path.Combine(System.IO.Path.GetTempPath(),"TurneroHeaderless_"+Guid.NewGuid().ToString("N")+".pdf");
  try{
   System.IO.File.WriteAllText(path,pdf,System.Text.Encoding.ASCII);
   var rows=(List<Appointment>)page.GetType().GetMethod("Extract",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(page,new object[]{path});
   if(rows.Count!=2)throw new Exception("No recupera agenda sin encabezados en hoja ancha: "+rows.Count);
   for(int i=0;i<rows.Count;i++){
    if(rows[i].Cliente!=(i==0?"ALFA APELLIDO":"BETA APELLIDO")||rows[i].Telefono!="11111111"+(i+1).ToString("00")||rows[i].Patente!="AA"+(i+1).ToString("000")+"AA")throw new Exception("Datos recortados en agenda sin encabezados");
    if(!rows[i].Servicio.Contains("$35.000")||rows[i].Servicio.Contains("Avisar")||rows[i].Servicio.Contains("Cancelar"))throw new Exception("Servicios o Acción incorrectos en agenda sin encabezados");
   }
   var glyphRows=(List<Appointment>)page.GetType().GetMethod("ExtractVehicleWords",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(page,new object[]{path,true});
   if(glyphRows.Count!=2||glyphRows[0].Patente!="AA001AA"||glyphRows[0].Telefono!="1111111101")throw new Exception("Falla respaldo de letras individuales: "+glyphRows.Count+" filas; "+String.Join(" / ",glyphRows.Select(a=>a.Hora+" "+a.Patente+" "+a.Telefono).ToArray()));
   // Brand and model can arrive as one PDF word.
   string joined=pdf.Replace("(RENAULT KANGOO)","(RENAULTKANGOO)");
   System.IO.File.WriteAllText(path,joined,System.Text.Encoding.ASCII);
   rows=(List<Appointment>)page.GetType().GetMethod("Extract",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(page,new object[]{path});
   if(rows.Count!=2||!rows[0].Modelo.Contains("KANGOO"))throw new Exception("No lee marca y modelo unidos");
   Console.WriteLine("OK agenda original sin encabezados; hoja ancha y contenido a distintas escalas; Renault, teléfonos, servicio y exclusión Acción");
   Console.WriteLine("OK lectura de respaldo desde letras; reconoce marca y modelo unidos");
   System.IO.File.WriteAllText(path,pdf.Replace("(RENAULT KANGOO)","(NISSAN FRONTIER)"),System.Text.Encoding.ASCII);
   rows=(List<Appointment>)page.GetType().GetMethod("Extract",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(page,new object[]{path});
   if(rows.Count!=0)throw new Exception("Una agenda de Nissan genera Renault");
   Console.WriteLine("OK agenda sin Renault devuelve cero sin falso error de columnas");

  }finally{System.IO.File.Delete(path);}
 }
 public static void Verify(TurneroPage page){VerifyMissingHeaders(page);VerifyActionExclusion(page);
 var p1=new System.Text.StringBuilder();Header(p1,1,true);Row(p1,1,100,"08:15","ALFA APELLIDO",1,false);Text(p1,1,400,278,"DEBE ENTREGARSE AL MEDIODIA");
 Row(p1,1,310,"08:30","BETA DOS|SEGUNDO APELLIDO",2,false);Row(p1,1,430,"08:30","CLIENTE NISSAN",90,true);Row(p1,1,540,"08:30","Gamma Apellido",3,false);Row(p1,1,670,"08:45","DELTA APELLIDO",4,false);Text(p1,1,505,832,"Ver capacidad del taller");
 var p2=new System.Text.StringBuilder();Header(p2,1.2,false);Text(p2,1.2,400,100,"CONTINUA SERVICIO EN OTRA PAGINA");Row(p2,1.2,140,"09:00","EMPRESA ONDA|COLOR S.R.L. 30-12345678-9",5,false);Row(p2,1.2,330,"09:00","EPSILON APELLIDO",6,false);Row(p2,1.2,520,"09:00","ZETA APELLIDO|OTRO APELLIDO",7,false);Text(p2,1.2,20,650,"09:15");Text(p2,1.2,68,650,"ASESOR");Text(p2,1.2,520,650,"Cambiar a Disponible");Row(p2,1.2,710,"14:00","CLIENTE NISSAN",91,true);Text(p2,1.2,505,832,"Ver capacidad del taller");
 string path=System.IO.Path.Combine(System.IO.Path.GetTempPath(),"TurneroSynthetic_"+Guid.NewGuid().ToString("N")+".pdf");try{System.IO.File.WriteAllText(path,Document(new[]{p1.ToString(),p2.ToString()},new[]{1d,1.2d}),System.Text.Encoding.ASCII);var rows=(List<Appointment>)page.GetType().GetMethod("Extract",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(page,new object[]{path});
 if(rows.Count!=7)throw new Exception("No detecta los siete turnos Renault del PDF sintético: "+rows.Count);string[] expected={"ALFA APELLIDO","BETA DOS SEGUNDO APELLIDO","Gamma Apellido","DELTA APELLIDO","EMPRESA ONDA COLOR S.R.L. 30-12345678-9","EPSILON APELLIDO","ZETA APELLIDO OTRO APELLIDO"};for(int i=0;i<rows.Count;i++){var row=rows[i];if(row.Cliente!=expected[i])throw new Exception("Nombre recortado: "+row.Cliente+" esperado "+expected[i]);if(row.Telefono!="11111111"+(i+1).ToString("00"))throw new Exception("Teléfono perdido o CUIT confundido: "+row.Telefono);if(row.Fecha!="16/10/26"||row.Patente!="AA"+(i+1).ToString("000")+"AA"||row.Chasis!=new String('A',15)+(i+1).ToString("00"))throw new Exception("Fecha, patente o VIN incompleto");if(!row.Servicio.Contains("$35.000")||!row.Servicio.Contains("INFORME DE CALCULADORES."))throw new Exception("Servicio recortado: "+row.Servicio);if(row.Servicio.Contains("Avisar")||row.Servicio.Contains("Cancelar")||row.Servicio.Contains("capacidad"))throw new Exception("Acciones mezcladas con servicio");}
 if(!rows[0].Servicio.Contains("DEBE ENTREGARSE AL MEDIODIA"))throw new Exception("Corta servicios a altura fija");if(!rows[3].Servicio.Contains("CONTINUA SERVICIO EN OTRA PAGINA"))throw new Exception("Pierde continuación entre páginas");Console.WriteLine("OK lectura real de PDF: siete Renault; excluye dos Nissan y un horario vacío");Console.WriteLine("OK nombres completos, teléfonos separados de CUIT, modelos, patente, VIN, precios y notas");Console.WriteLine("OK columnas desde encabezados, cambio de escala y continuación entre páginas sin recorte fijo");
 // Reproduce clocks outside the heading-derived column: 1.3.6 returned zero.
 var shifted1=p1.ToString().Replace("1 0 0 1 20 742 Tm (08:15)","1 0 0 1 5 742 Tm (08:15)");
 // Move all clock positions while leaving headings intact.
 shifted1=System.Text.RegularExpressions.Regex.Replace(shifted1,@"1 0 0 1 20 ([0-9.]+) Tm \((\d{2}:\d{2})\)","1 0 0 1 5 $1 Tm ($2)");
 string shifted2=System.Text.RegularExpressions.Regex.Replace(p2.ToString(),@"1 0 0 1 24 ([0-9.]+) Tm \((\d{2}:\d{2})\)","1 0 0 1 6 $1 Tm ($2)");
 System.IO.File.WriteAllText(path,Document(new[]{shifted1,shifted2},new[]{1d,1.2d}),System.Text.Encoding.ASCII);
 var adaptive=(List<Appointment>)page.GetType().GetMethod("ExtractAdaptive",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(page,new object[]{path});
 if(adaptive.Count!=0)throw new Exception("La prueba no reproduce la regresión de encabezado/reloj");
 rows=(List<Appointment>)page.GetType().GetMethod("Extract",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(page,new object[]{path});
 if(rows.Count!=7)throw new Exception("El lector compatible no recupera los siete turnos: "+rows.Count);
 for(int i=0;i<rows.Count;i++){if(rows[i].Cliente!=expected[i]||rows[i].Telefono!="11111111"+(i+1).ToString("00")||rows[i].Patente!="AA"+(i+1).ToString("000")+"AA"||rows[i].Chasis!=new String('A',15)+(i+1).ToString("00"))throw new Exception("El lector compatible perdió datos en turno "+i);if(!rows[i].Servicio.Contains("$35.000")||rows[i].Servicio.Contains("Avisar"))throw new Exception("Límites de servicios incorrectos en compatibilidad");}
 Console.WriteLine("OK regresión 1.3.6 reproducida: lector por reloj devuelve cero; recuperación por vehículo devuelve siete sin Nissan ni duplicados");

 }finally{System.IO.File.Delete(path);}
 }
}

