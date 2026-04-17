// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{

    /// RD - 07/08/2022  
    /// <summary>	
    /// </summary>
    public class GetPluginAddressesReply : SmallReply
	{
		public GetPluginAddressesReply() : base(MesgTypes.GET_PLUGIN_ADDRESSES)
		{
		}

		public GetPluginAddressesReply(int[] pluginAddresses) : this()
		{
			myPluginAddresses = pluginAddresses;
		}

		public GetPluginAddressesReply(int result, int size, int[] pluginAddresses) : this(pluginAddresses)
		{
			myResult = result;
			mySize = size;
		}

		private int[] myPluginAddresses;

		public virtual int[] PluginAddresses
		{
			get
			{
				return myPluginAddresses;
			}
			set
			{
				myPluginAddresses = value;
			}
		}


		public override sbyte[] encode()
		{
			sbyte[] res = new sbyte[myPluginAddresses.Length];
			for (int i = 0; i < myPluginAddresses.Length; i++)
			{
				res[i] = (sbyte) myPluginAddresses[i];
			}
			return base.encode(res);
		}


//ORIGINAL LINE: public int decode(byte[] buffer, int offset) throws UndecodableFlexibarMesgException
		public override int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);

			if (MesgResults.isOK(res))
			{
				myPluginAddresses = new int[mySize];
				for (int i = 0; i < mySize; i++)
				{
					myPluginAddresses[i] = Utils.byteToInt(buffer[myDataOffset++]);
				}
			}

			return res;
		}

		public override string ToString()
		{
			string res = base.ToString() + " addresses=";

			if (myPluginAddresses != null && myPluginAddresses.Length > 0)
			{
				for (int i = 0; i < myPluginAddresses.Length; i++)
				{
					res += (i == 0 ? "" : ",") + myPluginAddresses[i];
				}
			}
			else
			{
				res += "none";
			}

			return res;
		}

		public override bool isSame(Mesg other)
		{
			return base.isSame(other) && ((myPluginAddresses == null && ((GetPluginAddressesReply)other).PluginAddresses == null) || Array.Equals(myPluginAddresses,((GetPluginAddressesReply)other).PluginAddresses));
		}
	} // end class GetPluginAddressesReply

}