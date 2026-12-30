// Gives the general and encirclement messages a Goto to their province: adds them to CMessageGotos.Provinces in OpenHOI3.Interface.dll. args: in out refdir
using Mono.Cecil; using Mono.Cecil.Cil; using System; using System.Linq;
var res=new DefaultAssemblyResolver(); res.AddSearchDirectory(args[2]); var m=ModuleDefinition.ReadModule(args[0],new ReaderParameters{AssemblyResolver=res,InMemory=true});
var t=m.GetType("OpenHOI3.Interface.Messages.CMessageGotos"); var f=t.Fields.Single(x=>x.Name=="Provinces"); var c=t.Methods.Single(x=>x.Name==".cctor"); var il=c.Body.GetILProcessor();
var add=(MethodReference)c.Body.Instructions.First(i=>i.Operand is MethodReference r&&r.Name=="Add"&&r.DeclaringType.Name.StartsWith("HashSet")).Operand; var ret=c.Body.Instructions.Single(i=>i.OpCode==OpCodes.Ret);
foreach(var n in new[]{"OUR_GENERAL_LOST","ENEMY_GENERAL_LOST","OUR_UNITS_ENCIRCLED","ENEMY_UNITS_ENCIRCLED"}){ if(c.Body.Instructions.Any(i=>i.Operand as string==n)) throw new Exception("already there "+n);
 foreach(var i in new[]{il.Create(OpCodes.Ldsfld,f),il.Create(OpCodes.Ldstr,n),il.Create(OpCodes.Callvirt,add),il.Create(OpCodes.Pop)}) il.InsertBefore(ret,i); }
m.Attributes=(m.Attributes|ModuleAttributes.ILOnly)&~(ModuleAttributes)4; m.Write(args[1]); Console.WriteLine("ok");
