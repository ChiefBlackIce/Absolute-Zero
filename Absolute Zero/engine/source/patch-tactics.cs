// Puts CTacticRules into OpenHOI3.Sim.dll and calls it from CCombatTactics.Weight, CCombatCondition.Holds and, in OpenHOI3.Content.dll, CCombatConditionReader.ReadGroup.
// args: Sim in, Sim out, CTacticRules.dll, refdir, Content in, Content out. Then crossgen2 as in patch 6. Works on the shipped DLLs of both engines.
using Mono.Cecil; using Mono.Cecil.Cil; using System; using System.Collections.Generic; using System.Linq;
var res=new DefaultAssemblyResolver(); foreach(var d in args.Skip(3).Take(1)) res.AddSearchDirectory(d);
var m=ModuleDefinition.ReadModule(args[0],new ReaderParameters{AssemblyResolver=res,InMemory=true}); var g=ModuleDefinition.ReadModule(args[2],new ReaderParameters{AssemblyResolver=res});
Console.WriteLine($"mvid {m.Mvid}"); var src=g.GetType("OpenHOI3.Sim.Combat.CTacticRules"); if(src.NestedTypes.Count>0) throw new Exception("nested types");
var dst=new TypeDefinition(src.Namespace,src.Name,src.Attributes,m.TypeSystem.Object); m.Types.Add(dst);
// references to OpenHOI3.Sim become the library's own types, everything else an import
TypeReference T(TypeReference t){ switch(t){ case GenericInstanceType gi: { var n=new GenericInstanceType(T(gi.ElementType)); foreach(var a in gi.GenericArguments) n.GenericArguments.Add(T(a)); return n; } case ArrayType a: return new ArrayType(T(a.ElementType),a.Rank); case ByReferenceType b: return new ByReferenceType(T(b.ElementType)); case RequiredModifierType q: return new RequiredModifierType(T(q.ModifierType),T(q.ElementType)); case GenericParameter: return t; }
  if(t.FullName==src.FullName) return dst; if(t.Scope.Name.StartsWith("OpenHOI3.Sim")) return m.GetType(t.FullName)??throw new Exception("no type "+t); return m.ImportReference(t); }
MethodReference M(MethodReference r){ if(r is GenericInstanceMethod gm){ var n=new GenericInstanceMethod(M(gm.ElementMethod)); foreach(var a in gm.GenericArguments) n.GenericArguments.Add(T(a)); return n; }
  if(r.DeclaringType.FullName==src.FullName) return dst.Methods.Single(x=>x.Name==r.Name);
  if(r.DeclaringType is not GenericInstanceType && r.DeclaringType.Scope.Name.StartsWith("OpenHOI3.Sim")) return m.GetType(r.DeclaringType.FullName).Methods.Single(x=>x.Name==r.Name&&x.Parameters.Select(p=>p.ParameterType.FullName).SequenceEqual(r.Parameters.Select(p=>p.ParameterType.FullName)));
  var e=new MethodReference(r.Name,m.TypeSystem.Void,T(r.DeclaringType)){HasThis=r.HasThis,ExplicitThis=r.ExplicitThis,CallingConvention=r.CallingConvention}; if(r.DeclaringType is not GenericInstanceType) return m.ImportReference(r);
  e.ReturnType=Q(r.ReturnType,e); foreach(var p in r.Parameters) e.Parameters.Add(new(Q(p.ParameterType,e))); return e; }
// a signature on a generic type keeps that type's own !0, !1
TypeReference Q(TypeReference t,MethodReference e)=>t switch{ GenericParameter=>t, GenericInstanceType gi=>QG(gi,e), ArrayType a=>new ArrayType(Q(a.ElementType,e)), ByReferenceType b=>new ByReferenceType(Q(b.ElementType,e)), _=>T(t)};
TypeReference QG(GenericInstanceType gi,MethodReference e){ var n=new GenericInstanceType(T(gi.ElementType)); foreach(var a in gi.GenericArguments) n.GenericArguments.Add(Q(a,e)); return n; }
foreach(var f in src.Fields) dst.Fields.Add(new FieldDefinition(f.Name,f.Attributes,T(f.FieldType)));
foreach(var x in src.Methods){ var n=new MethodDefinition(x.Name,x.Attributes,T(x.ReturnType)); foreach(var p in x.Parameters) n.Parameters.Add(new(p.Name,p.Attributes,T(p.ParameterType))); dst.Methods.Add(n); }
foreach(var x in src.Methods){ var n=dst.Methods.Single(y=>y.Name==x.Name); var b=n.Body; b.InitLocals=x.Body.InitLocals; if(x.Body.HasExceptionHandlers) throw new Exception("handlers");
  foreach(var v in x.Body.Variables) b.Variables.Add(new(T(v.VariableType))); var map=new Dictionary<Instruction,Instruction>(); foreach(var i in x.Body.Instructions){ var c=Instruction.Create(OpCodes.Nop); map[i]=c; b.Instructions.Add(c); }
  foreach(var i in x.Body.Instructions){ var c=map[i]; c.OpCode=i.OpCode; c.Operand=i.Operand switch{ null=>null, Instruction t=>map[t], Instruction[] ts=>ts.Select(t=>map[t]).ToArray(), VariableDefinition v=>b.Variables[v.Index], ParameterDefinition p=>n.Parameters[p.Index], MethodReference r=>M(r), FieldReference f=>f.DeclaringType.FullName==src.FullName?dst.Fields.Single(z=>z.Name==f.Name):f.DeclaringType is GenericInstanceType?new FieldReference(f.Name,f.FieldType,T(f.DeclaringType)):throw new Exception("field "+f), TypeReference t=>T(t), string or sbyte or int or long=>i.Operand, _=>throw new Exception("operand "+i)}; } }
MethodDefinition D(string n)=>dst.Methods.Single(x=>x.Name==n);
// Weight: everything from the aggressiveness on is replaced
var w=m.GetType("OpenHOI3.Sim.Combat.CCombatTactics").Methods.Single(x=>x.Name=="Weight"); var wi=w.Body.Instructions; var wl=w.Body.GetILProcessor();
var at=wi.Single(i=>i.Operand is ParameterDefinition p&&p.Name=="aggressiveness"); int k=wi.IndexOf(at); if(wi[k-1].OpCode!=OpCodes.Stloc_1) throw new Exception("weight local");
while(wi.Count>k+1) wi.RemoveAt(k+1);
at.OpCode=OpCodes.Ldarg_0; at.Operand=null; 
foreach(var i in new[]{wl.Create(OpCodes.Ldarg_3),wl.Create(OpCodes.Ldarg,w.Parameters.Single(p=>p.Name=="aggressiveness")),wl.Create(OpCodes.Ldloc_1),wl.Create(OpCodes.Call,D("Weigh")),wl.Create(OpCodes.Ret)}) wl.Append(i);
// Pick: both sides' aggression comes from CTacticRules.Aggression
var pk=m.GetType("OpenHOI3.Sim.Combat.CCombatTactics").Methods.Single(x=>x.Name=="Pick").Body.Instructions.Where(i=>i.Operand is MethodReference q&&q.Name=="Aggressiveness"&&q.DeclaringType.Name=="CCombatTactics").ToList();
if(pk.Count!=2) throw new Exception("pick "+pk.Count); foreach(var i in pk) i.Operand=D("Aggression");
// Holds: the new kind first
var cond=m.GetType("OpenHOI3.Sim.Combat.CCombatCondition"); var h=cond.Methods.Single(x=>x.Name=="Holds"); var hl=h.Body.GetILProcessor(); var h0=h.Body.Instructions[0]; MethodDefinition G(string n)=>cond.Methods.Single(x=>x.Name==n);
foreach(var i in new[]{hl.Create(OpCodes.Ldarg_0),hl.Create(OpCodes.Call,G("get_Kind")),hl.Create(OpCodes.Ldc_I4,17),hl.Create(OpCodes.Bne_Un,h0),hl.Create(OpCodes.Ldarg_3),hl.Create(OpCodes.Call,D("IsMobile")),hl.Create(OpCodes.Ldarg_0),hl.Create(OpCodes.Call,G("get_Wanted")),hl.Create(OpCodes.Ceq),hl.Create(OpCodes.Ret)}) hl.InsertBefore(h0,i);
var en=m.GetType("OpenHOI3.Sim.Combat.ECombatCondition"); if(en.Fields.Where(f=>f.HasConstant).Max(f=>(int)f.Constant)!=16) throw new Exception("enum");
en.Fields.Add(new FieldDefinition("HasMobileUnit",en.Fields.Last().Attributes,en){Constant=17});
m.Attributes=(m.Attributes|ModuleAttributes.ILOnly)&~(ModuleAttributes)4; m.Write(args[1]);
var cm=ModuleDefinition.ReadModule(args[4],new ReaderParameters{AssemblyResolver=res,InMemory=true}); var rg=cm.GetType("OpenHOI3.Content.Definitions.CCombatConditionReader").Methods.Single(x=>x.Name=="ReadGroup"); var ri=rg.Body.Instructions; var rl=rg.Body.GetILProcessor();
int z=ri.IndexOf(ri.First(i=>i.Operand is MethodReference q&&q.Name=="ToLowerInvariant"))+1; if(ri[z].OpCode!=OpCodes.Stloc_3||ri[z+1].OpCode!=OpCodes.Ldloc_2) throw new Exception("key local");
var next=(Instruction)ri.First(i=>i.OpCode==OpCodes.Brfalse).Operand; var before=ri[z+1]; var gv=ri.Select(i=>i.Operand).OfType<MethodReference>().First(q=>q.Name=="get_Value"&&q.DeclaringType.Name=="ClausewitzNode");
var simRef=cm.AssemblyReferences.Single(a=>a.Name=="OpenHOI3.Sim"); var ct=cm.GetTypeReferences().Single(t=>t.Name=="CCombatCondition");
var read=new MethodReference("Read",cm.TypeSystem.Boolean,new TypeReference("OpenHOI3.Sim.Combat","CTacticRules",cm,simRef)); read.Parameters.Add(new(ct)); read.Parameters.Add(new(cm.TypeSystem.String)); read.Parameters.Add(new(cm.TypeSystem.String));
foreach(var i in new[]{rl.Create(OpCodes.Ldloc_0),rl.Create(OpCodes.Ldloc_3),rl.Create(OpCodes.Ldloc_2),rl.Create(OpCodes.Callvirt,gv),rl.Create(OpCodes.Call,read),rl.Create(OpCodes.Brtrue,next)}) rl.InsertBefore(before,i);
cm.Attributes=(cm.Attributes|ModuleAttributes.ILOnly)&~(ModuleAttributes)4; cm.Write(args[5]); Console.WriteLine("ok");
