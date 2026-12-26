using System;
using System.IO;
using System.Linq;
using System.Reflection;

using UnityEngine;
using UnityEngine.Rendering;

namespace Starter
{
    public class Mod
    {
        public static byte[] bytes;
        public static object shit;
        public static Type shit2;
        public static MethodInfo fileType;
        public static MethodInfo load;
        public static MethodInfo getTypeAss;
        public static Type mod;
        public static void OnLoad()
        {
            var ass = Type.GetType("System.Reflection.Assembly");
            load = ass.GetMethods(BindingFlags.Public | BindingFlags.Static).Where(method => method.Name == "Load").Where(method => method.GetParameters()[0].ParameterType.Name == "Byte[]").First();
            getTypeAss = Type.GetType("System.Reflection.Assembly").GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.Instance).Where(method => method.Name == "GetType" && method.GetParameters().Count() == 1 && method.GetParameters()[0].ParameterType.ToString() == "System.String").First();
            fileType = Type.GetType("System.IO.File").GetMethod("ReadAllBytes", BindingFlags.Public | BindingFlags.Static);

            var director = Type.GetType("System.IO.Directory, mscorlib");
            string[] files = (string[])director.GetMethod("GetFiles", new[] { typeof(string) }).Invoke(null, new object[] { ModAPI.Metadata.MetaLocation + "\\Runtime" });
            foreach (var file in files)
            {
                AssHelper.Load(file);
            }
            Type.GetType("ZeroOne.Updater.Initializer, ZeroOne.Updater, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null").GetMethod("Init").Invoke(null, new object[] { ModAPI.Metadata.MetaLocation });

            bytes = (byte[])fileType.Invoke(null, new object[] { Path.Combine(ModAPI.Metadata.MetaLocation, "Main.dll") });
            shit = load.Invoke(null, new object[] { bytes });
            mod = (Type)getTypeAss.Invoke(shit, new object[] { "BetestHitEver.Mod" });
            mod.GetMethod("OnLoad", BindingFlags.Public | BindingFlags.Static).Invoke(null, new object[] { });


        }
        
        public static void Main()
        {
            mod.GetMethod("Main", BindingFlags.Public | BindingFlags.Static).Invoke(null, new object[] { });
        }
        public static void OnUnload()
        {
            mod.GetMethod("OnUnload", BindingFlags.Public | BindingFlags.Static).Invoke(null, new object[] { });
        }
    }
    public static class AssHelper
    {
        private static Type m_ass;
        private static MethodInfo m_getTypeAss;
        private static MethodInfo m_fileType;
        private static MethodInfo m_load;
        static AssHelper()
        {
            m_ass = Type.GetType("System.Reflection.Assembly");
            m_getTypeAss = Type.GetType("System.Reflection.Assembly").GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.Instance).Where(method => method.Name == "GetType" && method.GetParameters().Count() == 1 && method.GetParameters()[0].ParameterType.ToString() == "System.String").First();
            m_fileType = Type.GetType("System.IO.File").GetMethod("ReadAllBytes", BindingFlags.Public | BindingFlags.Static);
            m_load = m_ass.GetMethods(BindingFlags.Public | BindingFlags.Static).Where(method => method.Name == "Load").Where(method => method.GetParameters()[0].ParameterType.Name == "Byte[]").First();
        }
        public static object Load(string path)
        {
            byte[] bytes = (byte[])m_fileType.Invoke(null, new object[] { path });
            return m_load.Invoke(null, new object[] { bytes });
            
        }
    }
}
