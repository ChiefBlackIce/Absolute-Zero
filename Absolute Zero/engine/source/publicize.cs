// makes a copy of the library with everything public, only to compile CLostGenerals.cs against. args: in out
using Mono.Cecil; using System.Linq; var m=ModuleDefinition.ReadModule(args[0]); foreach(var t in m.GetTypes()){ if(t.IsNested) t.IsNestedPublic=true; else t.IsPublic=true; foreach(var x in t.Methods) x.IsPublic=true; }
m.Attributes=(m.Attributes|ModuleAttributes.ILOnly)&~(ModuleAttributes)4; m.Write(args[1]);
