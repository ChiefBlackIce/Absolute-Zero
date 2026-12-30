// Puts CLostGenerals (compiled from CLostGenerals.cs) into OpenHOI3.Sim and calls it. args: in out CLostGenerals.dll refdir...
using Mono.Cecil; using Mono.Cecil.Cil; using System; using System.Collections.Generic; using System.Linq;
var res=new DefaultAssemblyResolver(); foreach(var d in args.Skip(3)) res.AddSearchDirectory(d);
var m=ModuleDefinition.ReadModule(args[0],new ReaderParameters{AssemblyResolver=res,InMemory=true}); var g=ModuleDefinition.ReadModule(args[2],new ReaderParameters{AssemblyResolver=res});
Console.WriteLine($"mvid {m.Mvid}"); var src=g.GetType("OpenHOI3.Sim.Combat.CLostGenerals"); if(src.NestedTypes.Count>0) throw new Exception("nested types");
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
void First(MethodDefinition into,string call,params int[] a){ var il=into.Body.GetILProcessor(); var at=into.Body.Instructions[0]; foreach(var k in a) il.InsertBefore(at,il.Create(OpCodes.Ldarg,into.Parameters[k])); il.InsertBefore(at,il.Create(OpCodes.Call,D(call))); Console.WriteLine(into.Name+": "+string.Join(", ",a.Select(k=>into.Parameters[k].ParameterType.Name+" "+into.Parameters[k].Name))+" -> "+D(call)); }
var cr=m.GetType("OpenHOI3.Sim.Combat.CCombatRetreat"); First(cr.Methods.Single(x=>x.Name=="Retreat"),"NoteRetreat",0,1,2); First(cr.Methods.Single(x=>x.Name=="Shatter"),"NoteShatter",0,2);
First(m.GetType("OpenHOI3.Sim.StrategicWarfare.CWarfareTally").Methods.Single(x=>x.Name=="UnitLost"),"NoteKiller",0,1,2);
var rem=cr.Methods.Single(x=>x.Name=="RemoveFromGame"); var set=m.GetType("OpenHOI3.Sim.Leaders.CLeaders").Methods.Single(x=>x.Name=="SetLeader");
var rl=rem.Body.GetILProcessor(); var call=rem.Body.Instructions.Single(i=>i.Operand==set); var z2=call.Previous; var z1=z2.Previous; var nul=z1.Previous; if(nul.OpCode!=OpCodes.Ldnull||z1.OpCode!=OpCodes.Ldc_I4_0||z2.OpCode!=OpCodes.Ldc_I4_0) throw new Exception("unexpected code");
rl.Replace(nul,rl.Create(OpCodes.Ldarg_2)); rl.Remove(z1); rl.Remove(z2); rl.Replace(call,rl.Create(OpCodes.Call,D("LoseLeader")));
m.Attributes=(m.Attributes|ModuleAttributes.ILOnly)&~(ModuleAttributes)4; m.Write(args[1]); 
var chk=ModuleDefinition.ReadModule(args[1]); Console.WriteLine("references: "+string.Join(" ",chk.AssemblyReferences.Select(a=>a.Name)));
