namespace jHcLib.XML
{
    using jHcLib.Interfaces;
    using jHcLib.XML.AthleteData;
    using NynaeveLib.XML;

    /// <summary>
    /// Management class which is used to serialise the XML classes. 
    /// </summary>
    public static class Serialise
    {
        /// <summary>
        /// Serialise the athlete data 
        /// </summary>
        /// <param name="fileName">Name of the file to serialise to</param>
        /// <param name="athleteDetailsRoot">The athlete data root object.</param>
        /// <param name="logger">The program logger</param>
        public static void AthleteData(
            string fileName,
            AthleteDetailsRoot athleteDetailsRoot,
            IJHcLogger logger)
        {
            try
            {
                XmlFileIo.WriteXml(
                     athleteDetailsRoot,
                     fileName);

                logger.WriteLog(
                    $"Writen the Athletes Data file: {fileName}");
            }
            catch (XmlException ex)
            {
                logger.WriteLog(
                    $"Error writing the Athletes Data file: {ex.XmlMessage}");
            }
        }
    }
}
