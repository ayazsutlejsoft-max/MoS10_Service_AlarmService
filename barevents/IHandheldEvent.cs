/// 
namespace FlexiBarStub4.flexibar.barevents
{
    /// RD - 31/07/2022 -           
    /// <summary>
    /// Describes handheld-generated events    
    /// </summary>
    public interface IHandheldEvent
	{
        /**
	 * @return the event time in unixtime format
	 */
        int getEventTime();

        /**
         * Get the event time in millisecs, like in {@link System#currentTimeMillis()}
         * @return the event time in millisecs
         */
        long getTimestamp();

        /**
         * @return the user ID
         */
        int getUserID();
    }

}