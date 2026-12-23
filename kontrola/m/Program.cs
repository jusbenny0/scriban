using System; using System.Globalization; using System.Linq; using System.Text; using Scriban;
Console.OutputEncoding = new UTF8Encoding(false);
string Esc(string s) => string.Concat(s.Select(c => c < 128 && c > 31 ? c.ToString() : "\\u" + ((int)c).ToString("x4")));
var rows = new (string t, string m)[] {
  ("Hello hello HELLO","hello"),("HELLO","hello"),("hello Hello","hello"),("abc","" ),("abc",null),(null,"a"),("","a"),
  ("abc","xyz"),("ab","abc"),("a a a","a"),("aaa","aa"),
  ("Škoda škoda","škoda"),("Iİıi","i"),("Iİıi","ı"),("Iİıi","I"),("straße STRASSE","ss"),("ẞß","ß"),
  ("café café","café"),("café café","café"),("café","e"),("a­b ab","ab"),("abc","\0"),("Aarhus aarhus","a"),("chata","c"),("K k K","k"),("𐐀𐐨","𐐨") };
foreach (var cn in new[]{"","en-US","tr-TR","cs-CZ","da-DK"}) {
  CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(cn);
  foreach (var (t,m) in rows) {
    string R(string tpl, bool liq=false) { try { var p = liq ? Template.ParseLiquid(tpl) : Template.Parse(tpl); if (p.HasErrors) return "PARSE " + p.Messages; return Esc(p.Render(new { t, m })); } catch (Exception e) { return "EX " + e.GetType().Name; } }
    Console.WriteLine($"[{cn}] {(t==null?"null":Esc(t))} / {(m==null?"null":Esc(m))} | rf={R("{{t|string.replace_first m '#'}}")} rfe={R("{{t|string.replace_first m '#' true}}")} remf={R("{{t|string.remove_first m}}")} reml={R("{{t|string.remove_last m}}")} Lrf={R("{{t|replace_first: m, '#'}}",true)} Lremf={R("{{t|remove_first: m}}",true)} | rep={R("{{t|string.replace m '#'}}")} rem={R("{{t|string.remove m}}")} con={R("{{t|string.contains m}}")}");
  }
}
