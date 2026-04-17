// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022 
    /// <summary>
    /// This represents a message of type SEND_TO_PHYSICAL, from bar comm module to bar.    
    /// </summary>
    public class SendToPhysicalCmd : HostToBarCmd<HostToBarReply> //
    {
        public SendToPhysicalCmd() : base(MesgTypes.SEND_TO_PHYSICAL)
        {
        }

        public SendToPhysicalCmd(int gipN, int address, MesgEncoder mesg) : base(MesgTypes.SEND_TO_PHYSICAL)
        {
            myGipN = gipN;
            myPluginAddress = address;
            myData = mesg;
        }

        public SendToPhysicalCmd(int barAddress, int gipN, int address, MesgEncoder mesg) : base(MesgTypes.SEND_TO_PHYSICAL, barAddress)
        {
            myGipN = gipN;
            myPluginAddress = address;
            myData = mesg;
        }

        private int myGipN;
        private int myPluginAddress;
        private new const int DATA_SIZE = 2;

        public int getGipN()
        {
            return (int)myGipN;
        }

        public int getPiAddress()
        {
            return (int)myPluginAddress;
        }

        public override sbyte[] encode()
        {
            sbyte[] data = (myData == null ? new sbyte[0] : ((MesgEncoder)myData).encode());
            sbyte[] res = new sbyte[DATA_SIZE + (data == null ? 0 : data.Length)];

            res[0] = (sbyte)myGipN;
            res[1] = (sbyte)myPluginAddress;

            if (data != null && data.Length > 0)
            {
                Array.Copy(data, 0, res, DATA_SIZE, data.Length);
            }

            return base.encode(res);
        }

        /// <summary>
        /// Attempt to decode the given message to a BSToBarCommCmd. </summary>
        /// <param name="buffer"> the array of sbytes containing the message. </param>
        /// <param name="offset"> the index where the message starts. </param> </returns>
        /// <returns> the result of the decoding (<seealso cref= mesg.MesgResults). </seealso>
        /// <exception cref="UndecodableFlexibarMesgException">  </exception>
        
        //ORIGINAL LINE: public int decode(sbyte[] buffer, int offset) throws UndecodableFlexibarMesgException
        public override int decode(sbyte[] buffer, int offset)
        {
            int res = base.decode(buffer, offset);

            if (MesgResults.isOK(res))
            {
                // The message must include gipN,pluginAddr followed by a SmallCmd.
                if (myDataOffset + DATA_SIZE <= buffer.Length)
                {
                    myGipN = buffer[myDataOffset++];
                    myPluginAddress = buffer[myDataOffset++];

                    if (myDataOffset < buffer.Length)
                    {
                        myData = SmallCmd<SmallReply>.decodeMesg(buffer, myDataOffset);
                    }
                    else
                    {
                        //throw new MesgTooSmallException();
                    }
                }
                else
                {
                    //throw new MesgTooSmallException();
                }
            }

            return res;
        }

        public override string ToString()
        {
            return MesgTypes.mesgTypeName(getType()) + "[" + "barAddress=" + base.BarAddress + " gipN=" + myGipN + " pluginAddress=" + myPluginAddress + (myData == null ? "" : (" " + myData.ToString())) + "]";
        }

        public override string traceString()
        {
            return MesgTypes.mesgTypeName(getType()) + "[" + "barAddress=" + base.BarAddress + " gipN=" + myGipN + " pluginAddress=" + myPluginAddress + Mesg.traceString(myData) + "]";
        }
    } // end class SendToPhysicalCmd


}