// Adds building and convoy names to the Espionage screen's "Producing" rows (CSpyProductionEntry.Create). args: in out refdir...
using Mono.Cecil; using Mono.Cecil.Cil; using System; using System.Linq;
var res=new DefaultAssemblyResolver(); foreach(var d in args.Skip(2)) res.AddSearchDirectory(d);
var m=ModuleDefinition.ReadModule(args[0],new ReaderParameters{AssemblyResolver=res,InMemory=true});
Console.WriteLine($"attrs {m.Attributes} mvid {m.Mvid}");
var t=m.GetType("OpenHOI3.Screens.CSpyProductionEntry");
var create=t.Methods.Single(x=>x.Name=="Create"); var set=t.Methods.Single(x=>x.Name=="Set");
var con=create.Parameters[1].ParameterType; var cd=con.Resolve();
MethodReference Imp(TypeDefinition d,string n,int k=0)=>m.ImportReference(d.Methods.Single(x=>x.Name==n&&x.Parameters.Count==k));
var getB=Imp(cd,"get_Building"); var bt=getB.Resolve().ReturnType.Resolve(); 
TypeDefinition kt=bt; while(!kt.Methods.Any(x=>x.Name=="get_Key")) kt=kt.BaseType.Resolve();
var ctx=create.Parameters[0].ParameterType; var getL=ctx.Resolve().Methods.Single(x=>x.Name=="get_Localisation");
var loc=Imp(getL.ReturnType.Resolve(),"Localise",1);
var h=new MethodDefinition("Named",MethodAttributes.Private|MethodAttributes.Static|MethodAttributes.HideBySig,t);
h.Parameters.Add(new("row",ParameterAttributes.None,t)); h.Parameters.Add(new("context",ParameterAttributes.None,ctx)); h.Parameters.Add(new("construction",ParameterAttributes.None,con));
var kv=new VariableDefinition(m.TypeSystem.String); h.Body.Variables.Add(kv); h.Body.InitLocals=true;
var g=h.Body.GetILProcessor(); var conv=g.Create(OpCodes.Ldarg_2); var show=g.Create(OpCodes.Ldarg_0); var end=g.Create(OpCodes.Ldarg_0); var esc=g.Create(OpCodes.Ldstr,"CC_ESCORT"); var st=g.Create(OpCodes.Stloc,kv);
// a building: CBuildQueueText.BuildingName(context.Localisation.Localise, state, construction), as the production screen's own line; the box cuts it with "..."
var view=m.GetType("OpenHOI3.Screens.CEspionageView"); var getS=view.Methods.Single(x=>x.Name=="get_State"); var stT=getS.ReturnType;
var func=(MethodReference)m.GetTypes().SelectMany(x=>x.Methods).Where(x=>x.HasBody).SelectMany(x=>x.Body.Instructions).First(i=>i.OpCode==OpCodes.Newobj&&((MethodReference)i.Operand).DeclaringType.FullName=="System.Func`2<System.String,System.String>").Operand;
var bn=(MethodReference)m.GetType("OpenHOI3.Screens.CBuildQueueEntry").Methods.Where(x=>x.HasBody).SelectMany(x=>x.Body.Instructions).First(i=>i.Operand is MethodReference r&&r.Name=="BuildingName").Operand;
h.Parameters.Add(new("state",ParameterAttributes.None,stT)); create.Parameters.Add(new("state",ParameterAttributes.None,stT));
g.Emit(OpCodes.Ldarg_2); g.Emit(OpCodes.Callvirt,getB); g.Emit(OpCodes.Brfalse,conv);
g.Emit(OpCodes.Ldarg_0); g.Emit(OpCodes.Ldstr,"unit_name"); g.Emit(OpCodes.Ldarg_1); g.Emit(OpCodes.Callvirt,getL); g.Emit(OpCodes.Ldftn,loc); g.Emit(OpCodes.Newobj,func); g.Emit(OpCodes.Ldarg_3); g.Emit(OpCodes.Ldarg_2); g.Emit(OpCodes.Call,bn); g.Emit(OpCodes.Call,set); g.Emit(OpCodes.Br,end);
g.Append(conv); g.Emit(OpCodes.Callvirt,Imp(cd,"get_IsConvoy")); g.Emit(OpCodes.Brfalse,end);
g.Emit(OpCodes.Ldarg_2); g.Emit(OpCodes.Callvirt,Imp(cd,"get_IsEscorts")); g.Emit(OpCodes.Brtrue,esc);
g.Emit(OpCodes.Ldstr,"CC_CONVOY"); g.Emit(OpCodes.Br,st); g.Append(esc); g.Append(st);
g.Append(show); g.Emit(OpCodes.Ldstr,"unit_name"); g.Emit(OpCodes.Ldarg_1); g.Emit(OpCodes.Callvirt,getL); g.Emit(OpCodes.Ldloc,kv); g.Emit(OpCodes.Callvirt,loc); g.Emit(OpCodes.Call,set);
g.Append(end); g.Emit(OpCodes.Ret); t.Methods.Add(h);
var il=create.Body.GetILProcessor(); var nw=create.Body.Instructions.Single(i=>i.OpCode==OpCodes.Newobj);
var a=il.Create(OpCodes.Ldarg_0); var b=il.Create(OpCodes.Ldarg_1); var c=il.Create(OpCodes.Call,h); var st2=il.Create(OpCodes.Ldarg_2);
il.InsertAfter(nw,a); il.InsertAfter(a,b); il.InsertAfter(b,st2); il.InsertAfter(st2,c);
int sites=0; foreach(var x in m.GetTypes().SelectMany(x=>x.Methods).Where(x=>x.HasBody).ToList()) foreach(var i in x.Body.Instructions.Where(i=>i.Operand==create).ToList()){
 if(x.DeclaringType!=view||x.IsStatic) throw new Exception("unexpected caller "+x); var p=x.Body.GetILProcessor(); p.InsertBefore(i,p.Create(OpCodes.Ldarg_0)); p.InsertBefore(i,p.Create(OpCodes.Call,getS)); sites++; Console.WriteLine("caller "+x); }
if(sites!=1) throw new Exception("callers: "+sites);
m.Attributes=(m.Attributes|ModuleAttributes.ILOnly)&~(ModuleAttributes)4; 
m.Write(args[1]); foreach(var i in create.Body.Instructions)Console.WriteLine(i); foreach(var i in h.Body.Instructions)Console.WriteLine(i);
