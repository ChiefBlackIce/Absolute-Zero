// Raises the building mark limit (const Pips in CBuildingMemberEntry) from 10 to 20. args: in out refdir
using Mono.Cecil; using Mono.Cecil.Cil; using System; using System.Linq;
var res=new DefaultAssemblyResolver(); res.AddSearchDirectory(args[2]);
var m=ModuleDefinition.ReadModule(args[0],new ReaderParameters{AssemblyResolver=res,InMemory=true});
var t=m.GetType("OpenHOI3.Screens.CBuildingMemberEntry"); int n=0;
foreach(var x in t.Methods.Where(x=>x.HasBody)) foreach(var i in x.Body.Instructions) if(i.OpCode==OpCodes.Ldc_I4_S&&(sbyte)i.Operand==10){ Console.WriteLine(x.Name+" "+i+" next "+i.Next); i.Operand=(sbyte)20; n++; }
if(n!=3) throw new Exception("expected 3 places, found "+n);
m.Attributes=(m.Attributes|ModuleAttributes.ILOnly)&~(ModuleAttributes)4; m.Write(args[1]);
