
using System.Collections.Generic;
using System.Text.RegularExpressions;
namespace SnacklishTranslationConverter
{
    public static class Rules
    {
        public static Dictionary<Regex, Regex> rules = new Dictionary<Regex, Regex>()
        {
                //Bite
                { new Regex(@"[bcdfghjklmnpqrstvwxz](ight|ite)"), new Regex("bite")}, // consonant + ight or ite, replace with "bite"
    
                //Chocolate
                { new Regex(@"(ck|x)\b"), new Regex("$&olate" )}, //append "olate" to ending ck or x
                { new Regex(@"\b(co|cl|go)"), new Regex("cho$&")}, //prepend cho to starting co, cl, or go
                { new Regex(@"\bo"), new Regex("choco")}, //starting o to choco
    
                //Treat
                { new Regex(@"t\b"), new Regex("$&reat" )}, //append "reat" to words ending with t
                { new Regex(@"ts\b"), new Regex("treats" )}, //if the word ends with "ts", replace with "treats"
                { new Regex(@"tr"), new Regex("treat" )}, //if "tr" is found in a word, replace with "treat"  
    
                //Satisfaction
                { new Regex(" /\bs"), new Regex("sati$&" )}, //if the word starts with an s, prepend "sati"
                { new Regex(@"\b[fpwln]"), new Regex("satis$&")}, //if the word begins with a f, p, w, l, n, prepend "satis"
                { new Regex(@"\b[bcdfghjklmnpqrstvwxz]is"), new Regex("satis")}, //if the word begins with any consonant followed by "is", replace with "satis" (miserable => satiserable)
    
                //Delicious
                { new Regex(@"[aeiouyr]\b"), new Regex("$&licious" )}, //if the word ends with any vocal or r, append "licious"
                { new Regex(@"es\b"), new Regex("elicious" )}, //if the word ends in es, replace with "elicious"
    
                //Satisfaction
                { new Regex(@"[ts]\b"), new Regex("$&isfaction" )}, //if the word ends in t or s, append "isfaction"
                { new Regex(@"er\b"), new Regex("isfaction" )}, //if the word ends in er, replace with "isfaction"
                { new Regex(@"\b[bcdfghjklmnpqrstvwxz]ark\b"), new Regex("satis$&tion" )}, //if the word is made up of a consonant followed by "ark" (i.e. dark), prepend "sati" and append "tion".
                { new Regex(@"ve\b"), new Regex("visfaction" )}, //if the word ends in ve, replace with "visfaction"
    
                //Indulge
                { new Regex(@"\bin"), new Regex("indulg" )}, //starting in to indulg
                { new Regex(@"\bd"), new Regex("induld" )}, //starting d to induld
                { new Regex(@"in\b"), new Regex("indulge" )}, //ending in to indulge
    
                //Candy
                { new Regex(@"\bany"), new Regex("candy" )}, //starting any to candy
    
                //Eat
                { new Regex(@"ing\b"), new Regex("eat" )}, //ending ing to eat
                { new Regex(@"\bext"), new Regex("eats" )}, //starting ext to eat
    
                //Bar
                { new Regex(@"\b(b[e]?|pre|[cdfghjklmnopqrstvwxz]ar)"), new Regex("bar" )}, //starting b/be/pre and car/dar/far/etc... to bar
    
                //Chomp
                { new Regex(@"\b(comp|sop?|o?p)"), new Regex("chomp")}, //starting p/op/sop/comp to chomp
    
                //Crunch
                { new Regex(@"\bcont"), new Regex("crunch" )}, //starting cont to crunch
    
                //Peanut
                { new Regex(@"p\b"), new Regex("peanut" )}, //ending p to peanut
    
                //Delectable
                { new Regex(@"\bbl?"), new Regex("delecta$&" )}, //prepend delecta to starting b/bl
                { new Regex(@"(ds?|l)\b"), new Regex("delectable" )}, //ending d(s) or l to delectable
    
                //Snack
                { new Regex(@"\b[bcdfghjklmnpqrstwxz]?[ae](ck|k|c|g|t)"), new Regex("snack" )}, //starting optional consonant + a/e + ck/k/c/g/t to snack
                { new Regex(@"\b[k]"), new Regex("snack" )}, //starting k to snack
    
                //Caramel
                { new Regex(@"\bl"), new Regex("caramel" )}, //starting l to caramel
                { new Regex(@"l\b"), new Regex("lamel" )}, //ending l to lamel
                { new Regex(@"\b[bcdfghjklmnpqrstvwxz]?(a|e|i)(l|n)"), new Regex("caram$1$2" )}, //optional starting consonant + a/e/i + l/n, prepend "caram". Examples: always/caramalways, well/caramell, million/caramillion
                { new Regex(@"med\b"), new Regex("meled" )}, //ending med to meled, sounds more related to marmalade than caramel though
    
                //Hunger
                { new Regex(@"\bre"), new Regex("hungry" )}, //starting re to hungry
                { new Regex(@"\b(r|gr)"), new Regex("hunger" )}, //starting r or gr to hunger
    
                //Yum
                { new Regex(@"\b(m|hun|hum)"), new Regex("yum" )}, //starting m, hun, or hum to yum
                { new Regex(@"(em|eam)"), new Regex("eyum")}, //em or eam to eyum
    
                //Fill
                { new Regex(@"\b[bcdfghjklmnpqrstvwxz]{0,3}(al+|il+|el+)"), new Regex("fill" )}, //replace up to three initial consonants and the following al, il, or el (with any number of l's) with fill
                { new Regex(@"ls\b"), new Regex("fills" )}, //if the word ends in ls, replace with fills
    
                //Nougat
                { new Regex(@"\bt"), new Regex("nougat" )}, //starting t to nougat
                { new Regex(@"\bg"), new Regex("noug" )}, //starting g to to noug
                { new Regex(@"n\b"), new Regex("nougat" )}, //ending n to nougat
                { new Regex(@"\b[bcdfghjklmnpqrstvwxz]ag"), new Regex("noug" )}, //starting consonant + ag to noug
                { new Regex(@"\bar"), new Regex("nougar" )}, //starting ar to nougar
                { new Regex(@"\\Bnu\\B"), new Regex("nougat" )}, //middling nu to nougat
    
                //Chew
                { new Regex(@"\bus"), new Regex("chews" )}, //replace starting "us" with "chews"
                { new Regex(@"\bw"), new Regex("chew" )}, //starting w to chew
                { new Regex(@"\bup"), new Regex("chewp" )}, //starting up to chewp
                { new Regex(@"\btr"), new Regex("chewr" )}, //replace starting "tr" with "chewr"
                { new Regex(@"\bun"), new Regex("chewn" )}, //starting un to chewn
                { new Regex(@"tur"), new Regex("chewer" )}, //replace "tur" with "chewer"
                { new Regex(@"[c^](do|ru|tw|hu|qu|tu|eu)"), new Regex("chew")}, //replace do, ru, tw, hu, qu, tu, eu, with chew
    
                //Chow
                { new Regex(@"[bcdfghjklmnpqrstvwxz](ow|aw)"), new Regex("chow")}, //replace any consonant + aw or ow with chow
    
                //Nuts
                { new Regex(@"net|not"), new Regex("nut")}, //net/not to nut
                { new Regex(@"ous"), new Regex("nuts")}, //ous/nt nut
                { new Regex(@"nt\b"), new Regex("nut")}, //ending nt to nut
                { new Regex(@"nt"), new Regex("nutt")}, //nt to nutt
                { new Regex(@"\bun"), new Regex("nut")}, //starting un to nut
                { new Regex(@"t\b"), new Regex("nut")}, //ending t to nut
        };
    }
}
