using System;
using System.Reflection;

namespace ProjectZ.Base
{
    public class ObjActivator
    {
        public delegate T ObjectActivator<T>(params object[] args);

        public static ObjectActivator<T> GetActivator<T>(ConstructorInfo ctor)
        {
            // On regular .NET, Expression.Lambda.Compile() generates native code for the
            // constructor call. On NativeAOT, dynamic code generation is not available so
            // the runtime falls back to the LINQ expression interpreter (LightLambda →
            // Interpreter → NewInstruction → ctor.Invoke), which adds overhead and turns
            // constructor exceptions into hard-to-diagnose TargetInvocationExceptions.
            //
            // Call ctor.Invoke() directly instead. This avoids the LINQ expression
            // machinery entirely and is equivalent to what the interpreter does anyway.
            // Constructor parameter conversion (from object[]) is handled by ctor.Invoke.
            return (args) => (T)ctor.Invoke(args);
        }
    }
}
