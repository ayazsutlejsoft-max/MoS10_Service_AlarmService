using FlexiBarStub4.flexibar.util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Reflection.Emit;
using PropertyOrFieldInfoPackage;

namespace FlexiBarStub4.flexibar.bartools.util
{
    /// RD - 31/07/2022 -           
    /// <summary>                
    /// </summary>
    public class MakeObject
	{
        private static object typeName;

        private MakeObject()
		{
		}

		/// <summary>
		/// Create an instance of the given class, then set its fields using
		/// the params. </summary>
		/// <param name="clazz"> the target class; assumed to have a no-argument constructor. </param>
		/// <param name="params"> array of Strings, each of which has the form "fieldName=value".
		/// Field names are first tried with "my" and "our" prefixes
		/// (for non-static and static fields respectively) and if those are not found, as-is. </param>
		/// <returns> the created and filled-in object. </returns>
		/// <exception cref="Error"> if anything bad happens, including a field not being found. </exception>
		public static object make(Type clazz, params string[] @params)
		{
			object res = null;
			try
			{
				res = System.Activator.CreateInstance(clazz);
				foreach (string s in @params)
				{
					setField(res, s);
				}
			}
			catch (Exception e)
			{
			//	throw new Exception(e);
			}
			return res;
		}

		/// <summary>
		/// Create an instance of the given class, then set its fields using
		/// the params. </summary>
		/// <param name="clazz"> the target class; assumed to have a no-argument constructor. </param>
		/// <param name="params"> array of MakeParam, each of which specifies a field name and an Object.
		/// Field names are first tried with "my" and "our" prefixes
		/// (for non-static and static fields respectively) and if those are not found, as-is. </param>
		/// <returns> the created and filled-in object. </returns>
		/// <exception cref="Error"> if anything bad happens, including a field not being found. </exception>
		public static object make(Type clazz, params MakeParam[] @params)
		{
			object res = null;
			try
			{
				res = System.Activator.CreateInstance(clazz);
				foreach (MakeParam mp in @params)
				{
					setField(res, mp);
				}
			}
			catch (Exception e)
			{
			//	throw new Exception(e);
			}
			return res;
		}

		/// <summary>
		/// Set one field in the given object. </summary>
		/// <param name="obj"> the target object </param>
		/// <param name="fieldSpec"> the "fieldName=value" to set. </param>
		/// <exception cref="Exception"> </exception>
		
		//ORIGINAL LINE: private static void setField(Object obj, String fieldSpec) throws Exception
		private static void setField(object obj, string fieldSpec)
		{
			string[] a = fieldSpec.Split('=');
			
			if (a.Length != 2)
			{
				throw new Exception("Invalid fieldSpec: " + fieldSpec);
			}
			System.Reflection.FieldInfo field = findField(obj.GetType(), a[0]);
		
			//field.Accessible = true;

			if (typeName.Equals("java.lang.String"))
			{
				field.SetValue(obj, a[1]);
			}
			else
			{
				if (field.FieldType == typeof(Int32))
				{
					if (a[1].StartsWith("0x", StringComparison.Ordinal))
					{
						field.SetValue(obj, (int)Convert.ToInt64(a[1].Substring(2), 16));
					}
					else
					{
						field.SetValue(obj, Convert.ToInt32(a[1]));
					}
				}
				else
				{
					//if (typeName.Equals("sbyte"))
					if (field.FieldType == typeof(sbyte))
					{
						if (a[1].StartsWith("0x", StringComparison.Ordinal))
						{
							field.SetValue(obj, (sbyte)Convert.ToInt64(a[1].Substring(2), 16));
						}
						else
						{
							field.SetValue(obj, Convert.ToSByte(a[1]));
						}
					}
					else
					{
						//if (typeName.Equals("boolean"))
						if (field.FieldType == typeof(bool))
						{
							field.SetValue(obj, Convert.ToBoolean(a[1]));
						}
						else
						{
							throw new Exception("MakeObject.setField(Object,String): Add code for type " + typeName + "!!!!!!!");
						}
					}
				}
			}
		}

		/// <summary>
		/// Set one field in the given object. </summary>
		/// <param name="obj"> the target object </param>
		/// <param name="makeParam"> the name,value for the field. </param>
		/// <exception cref="Exception"> </exception>
		
		//ORIGINAL LINE: private static void setField(Object obj, MakeParam makeParam) throws Exception
		private static void setField(object obj, MakeParam makeParam)
		{
			System.Reflection.FieldInfo field = findField(obj.GetType(), makeParam.name);

			string typeName = field.FieldType.Name;
			//field.Accessible = true;

			field.SetValue(obj, makeParam.val);
		}

		
		//ORIGINAL LINE: private static Field findField(Class clazz, String name) throws Exception
		private static System.Reflection.FieldInfo findField(Type clazz, string name)
		{
			System.Reflection.FieldInfo field = null;
			try
			{
				field = getField(clazz, myField(name));
				if (field == null)
				{
					field = getField(clazz, ourField(name));
				}

				if (field == null)
				{
					field = getField(clazz, name);
				}
			}
			catch (Exception ex)
			{
			}
			if (field == null)
			{
				try
				{
					field = getField(clazz, ourField(name));
				}
				catch (Exception ex)
				{
				}
			}
			if (field == null)
			{
				field = getField(clazz, name);
			}
			if (field == null)
			{
				throw new Exception("Can't find field " + name);
			}
			//		System.out.println("Found field: " + field.toString() + ", type=" + field.getType().getName());		
			return field;
		}

		private static string myField(string name)
		{
			if (name.StartsWith("my", StringComparison.Ordinal))
			{
				return name;
			}
			return "my" + name.Substring(0, 1).ToUpper() + name.Substring(1);
		}

		private static string ourField(string name)
		{
			if (name.StartsWith("our", StringComparison.Ordinal))
			{
				return name;
			}
			return "our" + name.Substring(0, 1).ToUpper() + name.Substring(1);
		}

		
		//ORIGINAL LINE: public static Field getField(Class clazz, String name) throws Exception
		public static System.Reflection.FieldInfo getField(Type clazz, string name)
		{
			System.Reflection.FieldInfo res = null;
			bool blnloop = false;
			try
			{

				////res = clazz.GetField.getDeclaredField(name);	
				////
				////
				//MemberInfo[] MbrFieldInfo;
				//PropertyInfo[] pi= clazz.GetProperties();
				////MbrFieldInfo = clazz.GetNestedTypes();
				////MbrFieldInfo = clazz.GetProperties();
				////const BindingFlags bindingFlags = BindingFlags.Public | BindingFlags.Instance;
				////MemberInfo[] members = clazz.GetFields(bindingFlags).Cast<MemberInfo>()
				////	.Concat(clazz.GetProperties(bindingFlags)).ToArray();
				////foreach (var prop in name.Select(s => clazz.GetType().GetProperty(s)))
				////	clazz = prop.GetValue(clazz, null);
				FieldInfo[] myFieldInfo;
				// Get the type and fields of FieldInfoClass.
				myFieldInfo = clazz.GetFields(BindingFlags.NonPublic | BindingFlags.Instance
					| BindingFlags.Public);

				//MbrFieldInfo = (MemberInfo[])((System.Reflection.TypeInfo)((System.Type)((System.Type)((System.Type)clazz).BaseType).BaseType).BaseType).DeclaredMembers;

				//while (blnloop == false)
				//{
				//	if (checkfldinfo(MbrFieldInfo, name) == null)
				//	{
				//		MbrFieldInfo = (MemberInfo[])((System.Reflection.TypeInfo)((System.Type)((System.Type)((System.Type)clazz).BaseType))).DeclaredMembers;
				//	}
				//	if (MbrFieldInfo != null)
				//		blnloop = true;
				//}
				//MbrFieldInfo = ((MemberInfo[])((TypeInfo)clazz).DeclaredMembers);
				//myFieldInfo = clazz.GetFields(((System.Reflection.MemberInfo[])((System.Reflection.TypeInfo)clazz).DeclaredMembers));

				foreach (FieldInfo fld in myFieldInfo)
                {
					if (name == fld.Name.ToString())
					{
						res = fld;
						break;
					}

				}
				//foreach (MemberInfo field in MbrFieldInfo)
				//{
				//	if (name == field.Name.ToString())
				//	{
				//		res = ((FieldInfo)field);
				//		break;
				//	}

				//}


				//var var1 = clazz.GetType().GetProperty(name);
				//res = clazz.GetField(name);
				if (res == null)
					res = getField(clazz.BaseType, name); 

			}
			catch (Exception ex)
			{
				if (clazz != typeof(object))
				{
					res = getField(clazz.BaseType, name);
				}
			}
			return res;
		}
		private static FieldInfo checkfldinfo(MemberInfo[] MbrFieldInfo,string name)
        {
			FieldInfo res = null;

			foreach (MemberInfo field in MbrFieldInfo)
			{
				if (name == field.Name.ToString())
				{
					res = ((FieldInfo)field);
					break;
				}

			}
			return res;
		}

		//---------------------- test -------------------------
		//public static void Main(string[] args)
		//{
		//	PowerSettableParams p = (PowerSettableParams)make(typeof(PowerSettableParams), "version=1", "mySize=4", "batteryThreshold=29", "shutdownDelay=0x0a");
		//	//console.WriteLine(p.ToString());

		//	GetEventsReply ger = (GetEventsReply)make(typeof(GetEventsReply), new MakeParam[]
		//	{
		//		new MakeParam("directConnected",true),
		//		new MakeParam("misconfigured",false),
		//		new MakeParam("result",MesgResults.OK),
		//		new MakeParam("size", 0x022),
		//		new MakeParam("barAddress",0x0123),
		//		new MakeParam("moreFollows",1),
		//		new MakeParam("barTime",0x00110884),
		//		new MakeParam("nEvents", 2),
		//		new MakeParam("events", Arrays.asList(new BarEvent[] {(ShelfEvent) make(typeof(ShelfEvent), "eventSize=12","eventId=41","eventTime=746433","gipN=3","gipAddress=2","subCode=9","sensorN=5"), (ShelfEvent) make(typeof(ShelfEvent), "eventSize=12","eventId=42","eventTime=746638","gipN=3","gipAddress=2","subCode=8","sensorN=5")}))
		//	});
		//}
	}
}
