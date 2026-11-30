namespace jHcLib.XML
{
    using jHcLib.Interfaces;
    using jHcLib.XML.AthleteData;
    using jHcLib.XML.AthleteDataSeason;
    using jHcLib.XML.ClubData;
    using jHcLib.XML.ClubSeasonData;
    using jHcLib.XML.EventsData;
    using jHcLib.XML.ResultsTable;
    using jHcLib.XML.SummaryData;
    using NynaeveLib.XML;

    /// <summary>
    /// Management class which is used to deserialise the XML classes. 
    /// </summary>
    public static class Deserialise
    {
        /// <summary>
        /// Serialise the summary data.
        /// </summary>
        /// <param name="fileName">Name of the file to deserialise.</param>
        /// <param name="logger">The program logger</param>
        /// <param name="jobName">
        /// The name of the job, this will be included in any log output.
        /// </param>
        public static T Run<T>(
            string fileName,
            IJHcLogger logger,
            string jobName)
        {
            try
            {
                T deserialisedData =
                    XmlFileIo.ReadXml<T>(
                        fileName);

                logger.WriteLog(
                    $"Read the {jobName} file: {fileName}");

                return deserialisedData;
            }
            catch (XmlException ex)
            {
                logger.WriteLog(
                    $"Error reading the {jobName} file: {ex.XmlMessage}");
                return default;
            }
        }
    }
}
