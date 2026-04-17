using FlexiBarStub4.flexibar.mesgs;
using FlexiBarStub4.flexibar.pluginparams;
using System;

namespace FlexiBarStub4.flexibar.pluginparams
{
    /// RD - 12/08/2022      

    /// <summary>
    /// Wrapper for Fixed and Settable params.
    /// </summary>
    public class Params : MesgCodec
	{
		public Params()
		{

		}

		public Params(FixedParams fixedParams, SettableParams settableParams)
		{
			myFixedParams = fixedParams;
			mySettableParams = settableParams;
		}

		private FixedParams myFixedParams;
		private SettableParams mySettableParams;

		public virtual FixedParams FixedParams
		{
			get
			{
				return myFixedParams;
			}
			set
			{
				myFixedParams = value;
			}
		}


		public virtual SettableParams SettableParams
		{
			get
			{
				return mySettableParams;
			}
			set
			{
				mySettableParams = value;
			}
		}


		/// <summary>
		/// Return the encoding of the header defined by the object where this method is,
		/// followed by the encoding of the object's data (another MesgEncoder).
		/// </summary>
		public virtual sbyte[] encode()
		{
			sbyte[] res = null;

			if (myFixedParams != null && mySettableParams != null)
			{
				sbyte[] @fixed = myFixedParams.encode();
				sbyte[] settable = mySettableParams.encode();
				res = new sbyte[@fixed.Length + settable.Length - 2];
				Array.Copy(@fixed, 0, res, 0, @fixed.Length);
				Array.Copy(settable, 2, res, @fixed.Length, settable.Length - 2);
			}
			else
			{
				res = new sbyte[0];
			}

			return res;
		}

		public virtual sbyte[] encode(sbyte[] tail)
		{
			return tail;
		}

		public virtual int decode(sbyte[] buffer, int offset)
		{
			return MesgResults.OK;
		}

		/// <summary>
		/// Try to decode a byte array as a subclass of SettableParams. </summary>
		/// <param name="buffer"> the byte array containing the data to be decoded. </param>
		/// <param name="offset"> the starting index in buffer[]. </param>
		/// <returns> the resulting Params </returns>
		/// <exception cref="UndecodableFlexibarMesgException">  </exception>

		public static Params decodeMesg(sbyte[] buffer, int offset)
		{
			FixedParams fp = FixedParams.decodeMesg(buffer, offset);

			// Don't want to modify the original buffer!
			// Make a new buffer, containing the (type,version) + settableParams.
			int sz = buffer.Length - (offset + fp.Size) + 2;
			sbyte[] newBuffer = new sbyte[sz];
			Array.Copy(buffer, offset + fp.Size, newBuffer, 2, sz - 2);
			newBuffer[0] = buffer[offset]; // The plugin type
			newBuffer[1] = buffer[offset + 1]; // The plugin version

			SettableParams sp = SettableParams.decodeMesg(newBuffer, 0);
			return new Params(fp, sp);
		}

		public virtual bool isSame(Params other)
		{
			return myFixedParams.isSame(other.FixedParams) && mySettableParams.isSame(other.SettableParams);
		}
	} // end class Params


}