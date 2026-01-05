// Decompiled with JetBrains decompiler
// Type: Global.JS.Evaluator
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.CodeDom.Compiler;
using System.Reflection;

#nullable disable
namespace Global.JS;

public static class Evaluator
{
  private const string J_SCRIPT_SOURCE = "package Evaluator\n                {\n                    class Evaluator\n                    {\n                        public function Eval(expr : String) : String\n                        {\n                            return eval(expr, \"unsafe\");\n                        }\n                    }\n                }";
  private static Assembly _assembly;
  private static readonly object _syncObj = new object();

  public static string Eval(string jscode)
  {
    Type type;
    lock (Evaluator._syncObj)
    {
      if (Evaluator._assembly == (Assembly) null)
        Evaluator._assembly = CodeDomProvider.CreateProvider("JScript").CompileAssemblyFromSource(new CompilerParameters()
        {
          CompilerOptions = "/t:library",
          GenerateInMemory = true
        }, "package Evaluator\n                {\n                    class Evaluator\n                    {\n                        public function Eval(expr : String) : String\n                        {\n                            return eval(expr, \"unsafe\");\n                        }\n                    }\n                }").CompiledAssembly;
      type = Evaluator._assembly.GetType("Evaluator.Evaluator");
    }
    object instance = Activator.CreateInstance(type);
    return type.InvokeMember(nameof (Eval), BindingFlags.InvokeMethod, (Binder) null, instance, new object[1]
    {
      (object) jscode
    }).ToString();
  }
}
