require 'liquid'
puts "liquid #{Liquid::VERSION}"
["{{ 'HELLO' | replace_first: 'hello', 'bye' }}", "{{ 'Hello hello' | replace_first: 'hello', 'bye' }}", "{{ 'HELLO' | remove_first: 'hello' }}", "{{ 'Hello hello' | remove_first: 'hello' }}"].each { |t| puts "#{t} => [#{Liquid::Template.parse(t).render}]" }
