require 'liquid'
puts "liquid #{Liquid::VERSION}"
[["Hello hello HELLO","hello"],["HELLO","hello"],["hello Hello","hello"],["abc",""],["abc",nil],[nil,"a"],["Škoda škoda","škoda"]].each { |t,m|
 puts [t,m].inspect+" "+Liquid::Template.parse("{{t|replace_first: m, '#'}}|{{t|remove_first: m}}|{{t|remove_last: m}}").render('t'=>t,'m'=>m) }
