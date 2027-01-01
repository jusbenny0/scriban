using Scriban; using Scriban.Functions; using Scriban.Parsing; using Scriban.Runtime;
void P(string k, string v) => Console.WriteLine($"{k} => [{v}]");
string[] native = {
 "{{ 'HELLO' | string.replace_first 'hello' 'bye' }}", "{{ 'Hello hello' | string.replace_first 'hello' 'bye' }}",
 "{{ 'hello HELLO' | string.replace_first 'hello' 'bye' true }}", "{{ 'hello HELLO' | string.replace_first 'hello' 'bye' fromEnd: true }}",
 "{{ 'Hello hello' | string.remove_first 'hello' }}", "{{ 'hello Hello' | string.remove_last 'hello' }}" };
foreach (var t in native) P("native  " + t, Template.Parse(t).Render());
P("C# ReplaceFirst HELLO", StringFunctions.ReplaceFirst("HELLO", "hello", "bye"));
P("C# ReplaceFirst fromEnd", StringFunctions.ReplaceFirst("hello HELLO", "hello", "bye", true));
P("C# RemoveLast", StringFunctions.RemoveLast("hello HELLO", "hello")!);
string[] liquid = {
 "{{ 'HELLO' | replace_first: 'hello', 'bye' }}", "{{ 'Hello hello' | replace_first: 'hello', 'bye' }}", "{{ 'hello HELLO' | replace_first: 'hello', 'bye', true }}",
 "{{ 'HELLO' | remove_first: 'hello' }}", "{{ 'Hello hello' | remove_first: 'hello' }}" };
foreach (var t in liquid) {
  P("liquid  " + t, Template.ParseLiquid(t).Render());
  var c = Template.ParseLiquid(t, parserOptions: new ParserOptions { LiquidFunctionsToScriban = true });
  P("  translated, Liquid context", c.Render());
  P("  text " + c.ToText(), Template.Parse(c.ToText()).Render());
}
var ctx = new LiquidTemplateContext { TemplateLoader = new L() };
P("liquid  include", Template.ParseLiquid("{% include 'x' %}").Render(ctx));
class L : ITemplateLoader {
  public string GetPath(TemplateContext c, SourceSpan s, string n) => n;
  public string Load(TemplateContext c, SourceSpan s, string p) => "{{ 'Hello hello' | replace_first: 'hello', 'bye' }}";
  public ValueTask<string> LoadAsync(TemplateContext c, SourceSpan s, string p) => new(Load(c, s, p));
}
