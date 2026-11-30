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

        /// <summary>
        /// Serialise the athlete data (season).
        /// </summary>
        /// <param name="fileName">Name of the file to serialise to</param>
        /// <param name="athleteDetailsRoot">The athlete data season root object.</param>
        /// <param name="logger">The program logger</param>
        public static void AthleteDataSeason(
            string fileName,
            AtlSeaRoot athleteSeasonRoot,
            IJHcLogger logger)
        {
            try
            {
                XmlFileIo.WriteXml(
                     athleteSeasonRoot,
                     fileName);

                logger.WriteLog(
                    $"Writen the Athletes Data Season file: {fileName}");
            }
            catch (XmlException ex)
            {
                logger.WriteLog(
                    $"Error writing the Athletes Data Season file: {ex.XmlMessage}");
            }
        }

        /// <summary>
        /// Serialise the club data. 
        /// </summary>
        /// <param name="fileName">Name of the file to serialise to</param>
        /// <param name="clubDetailsRoot">The club data root object.</param>
        /// <param name="logger">The program logger</param>
        public static void ClubData(
            string fileName,
            ClubDetailsRoot clubDetailsRoot,
            IJHcLogger logger)
        {
            try
            {
                XmlFileIo.WriteXml(
                     clubDetailsRoot,
                     fileName);

                logger.WriteLog(
                    $"Writen the Club Data file: {fileName}");
            }
            catch (XmlException ex)
            {
                logger.WriteLog(
                    $"Error writing the Club Data file: {ex.XmlMessage}");
            }
        }

        /// <summary>
        /// Serialise the club (season) data.
        /// </summary>
        /// <param name="fileName">Name of the file to serialise to</param>
        /// <param name="clubSeasonRoot">The club season data root object.</param>
        /// <param name="logger">The program logger</param>
        public static void ClubSeasonData(
            string fileName,
            CbSeaRoot clubSeasonRoot,
            IJHcLogger logger)
        {
            try
            {
                XmlFileIo.WriteXml(
                     clubSeasonRoot,
                     fileName);

                logger.WriteLog(
                    $"Writen the Club Season Data file: {fileName}");
            }
            catch (XmlException ex)
            {
                logger.WriteLog(
                    $"Error writing the Club Season Data file: {ex.XmlMessage}");
            }
        }

        /// <summary>
        /// Serialise the events data.
        /// </summary>
        /// <param name="fileName">Name of the file to serialise to</param>
        /// <param name="eventDetailsRoot">The event data root object.</param>
        /// <param name="logger">The program logger</param>
        public static void EventsData(
            string fileName,
            EventDetailsRoot eventDetailsRoot,
            IJHcLogger logger)
        {
            try
            {
                XmlFileIo.WriteXml(
                     eventDetailsRoot,
                     fileName);

                logger.WriteLog(
                    $"Writen the Events Data file: {fileName}");
            }
            catch (XmlException ex)
            {
                logger.WriteLog(
                    $"Error writing the Events Data file: {ex.XmlMessage}");
            }
        }

        /// <summary>
        /// Serialise the results table.
        /// </summary>
        /// <param name="fileName">Name of the file to serialise to</param>
        /// <param name="athleteDetailsRoot">The results table root object.</param>
        /// <param name="logger">The program logger</param>
        public static void ResultsTable(
            string fileName,
            ResultsTableRoot resultsTableRoot,
            IJHcLogger logger)
        {
            try
            {
                XmlFileIo.WriteXml(
                     resultsTableRoot,
                     fileName);

                logger.WriteLog(
                    $"Writen the Results Table file: {fileName}");
            }
            catch (XmlException ex)
            {
                logger.WriteLog(
                    $"Error writing the Results Table file: {ex.XmlMessage}");
            }
        }

        /// <summary>
        /// Serialise the summary data.
        /// </summary>
        /// <param name="fileName">Name of the file to serialise to</param>
        /// <param name="athleteDetailsRoot">The summary data root object.</param>
        /// <param name="logger">The program logger</param>
        public static void AthleteData(
            string fileName,
            SummaryDataRoot summaryDataRoot,
            IJHcLogger logger)
        {
            try
            {
                XmlFileIo.WriteXml(
                     summaryDataRoot,
                     fileName);

                logger.WriteLog(
                    $"Writen the Summary Data file: {fileName}");
            }
            catch (XmlException ex)
            {
                logger.WriteLog(
                    $"Error writing the Summary Data file: {ex.XmlMessage}");
            }
        }

        /// <summary>
        /// Serialise the summary data.
        /// </summary>
        /// <param name="fileName">Name of the file to serialise to</param>
        /// <param name="athleteDetailsRoot">The summary data root object.</param>
        /// <param name="logger">The program logger</param>
        /// <param name="jobName">
        /// The name of the job, this will be included in any log output.
        /// </param>
        public static void Run<T>(
            string fileName,
            T dataRoot,
            IJHcLogger logger,
            string jobName)
        {
            try
            {
                XmlFileIo.WriteXml(
                     dataRoot,
                     fileName);

                logger.WriteLog(
                    $"Writen the {jobName} file: {fileName}");
            }
            catch (XmlException ex)
            {
                logger.WriteLog(
                    $"Error writing the {jobName} file: {ex.XmlMessage}");
            }
        }
    }
}
