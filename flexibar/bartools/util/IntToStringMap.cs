using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlexiBarStub4.flexibar.bartools.util
{
    /// RD - 31/07/2022 -           
    /// <summary>
    /// Mapping between integer values and strings.
    /// </summary>
    public class IntToStringMap
	{
		public IntToStringMap()
		{
		}

		private IDictionary<int, string> map = new Dictionary<int, string>();
		private IDictionary<string, int> inverseMap = new Dictionary<string, int>();
		private const string unknown = "???";

		
		//ORIGINAL LINE: public void add(int val, String str) throws DuplicateValueError
		public virtual void add(int val, string str)
		{
			int key = Convert.ToInt32(val);

			//if (!string.ReferenceEquals(map[key], null))
			//{
			//	throw new DuplicateValueError("IntToStringMap: duplicate value (" + val + ")");
			//}

			map[key] = str;
			inverseMap[str] = key;
		}

		public virtual void add(sbyte val, string str)
		{
			add((int)val, str);
		}

		public virtual string getString(int val)
		{
			string res = (string)map[val];
			if (string.ReferenceEquals(res, null))
			{
				res = unknown;
			}
			return res;
		}

		public virtual string getString(sbyte val)
		{
			return getString((int)val);
		}

		public virtual int getValue(string key)
		{
			return (int)inverseMap[key];
		}

		public virtual bool isValid(int val)
		{
			return !string.ReferenceEquals(map[val], null);
		}

		public virtual bool isValid(sbyte val)
		{
			return isValid((int)val);
		}

		public virtual string[] listInAlphabeticOrder()
		{
			string[] av = new string[map.Count];
			int i = 0;
			foreach (string s in map.Values)
			{
				av[i++] = s;
			}
			Array.Sort(av);
			return av;
		}

		public virtual int[] listInNumericOrder()
		{
			int[] iv = new int[map.Count];
			int i = 0;
			foreach (int ii in map.Keys)
			{
				iv[i++] = ii;
			}
			Array.Sort(iv);
			return iv;
		}
	} // end class IntToStringMap


}